using System.Data.SqlClient;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pulse360.Models;
using PulseHrms.Services;

namespace PulseHrms.Controllers
{
    public class ProjectNController : Controller
    {
        private readonly ProjectService _projectService;
        private readonly IWebHostEnvironment _env;

        public ProjectNController(ProjectService projectService, IWebHostEnvironment env)
        {
            _projectService = projectService;
            _env = env;
        }

        public IActionResult Index()
        {
            return RedirectToAction("ProjectList");
        }

        // ============================================================
        // PROJECT LIST
        // ============================================================
        [HttpGet]
        public IActionResult ProjectList(string? search = null, string? priority = null, string? status = null)
        {
            try
            {
                var projects = _projectService.GetAllProjects(search, priority, status);
                var membersByProject = _projectService.GetAllProjectMemberPictures();

                var model = new List<dynamic>();
                foreach (var p in projects)
                {
                    model.Add(new
                    {
                        p.ProjectId,
                        p.ProjectName,
                        p.ClientName,
                        p.Description,
                        p.StartDate,
                        p.EndDate,
                        p.Priority,
                        p.Status,
                        p.ManagerName,
                        Members = membersByProject.ContainsKey(p.ProjectId)
                            ? membersByProject[p.ProjectId]
                            : new List<string>()
                    });
                }

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not load projects: " + ex.Message;
                return View(new List<dynamic>());
            }
        }

        // ============================================================
        // PROJECT GRID
        // ============================================================
        [HttpGet]
        public IActionResult ProjectGrid(string? status = null, string? sort = null)
        {
            try
            {
                string sortBy = "ProjectId";
                string sortOrder = "ASC";

                if (string.Equals(sort, "recent", StringComparison.OrdinalIgnoreCase))
                {
                    sortBy = "ProjectId";
                    sortOrder = "DESC";
                }
                else if (string.Equals(sort, "asc", StringComparison.OrdinalIgnoreCase))
                {
                    sortBy = "ProjectName";
                    sortOrder = "ASC";
                }
                else if (string.Equals(sort, "desc", StringComparison.OrdinalIgnoreCase))
                {
                    sortBy = "ProjectName";
                    sortOrder = "DESC";
                }

                var projects = _projectService.GetAllProjects(status: status, sortBy: sortBy, sortOrder: sortOrder);
                var membersByProject = _projectService.GetAllProjectMemberPictures();

                var model = new List<dynamic>();
                foreach (var p in projects)
                {
                    var counts = _projectService.GetTaskBoardCounts(p.ProjectId);

                    if (string.Equals(sort, "week", StringComparison.OrdinalIgnoreCase) &&
                        p.StartDate < DateTime.Today.AddDays(-7))
                    {
                        continue;
                    }
                    if (string.Equals(sort, "month", StringComparison.OrdinalIgnoreCase) &&
                        p.StartDate < DateTime.Today.AddDays(-30))
                    {
                        continue;
                    }

                    model.Add(new
                    {
                        p.ProjectId,
                        p.ProjectName,
                        p.Description,
                        p.ManagerName,
                        p.EndDate,
                        p.Status,
                        p.Priority,
                        counts.TotalTasks,
                        counts.CompletedTasks,
                        Members = membersByProject.ContainsKey(p.ProjectId)
                            ? membersByProject[p.ProjectId]
                            : new List<string>()
                    });
                }

                ViewBag.SelectedStatus = status;
                ViewBag.SelectedSort = sort;

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not load projects: " + ex.Message;
                return View(new List<dynamic>());
            }
        }

        // ============================================================
        // ADD PROJECT
        // ============================================================
        [HttpGet]
        public IActionResult ProjectUpload()
        {
            LoadProjectDropdowns();
            return View(new Projects
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProjectUpload(Projects model, List<int>? Users, IFormFile? logo, IFormFile? file)
        {
            // These properties are populated on the server or are navigation properties
            ModelState.Remove("FilePath");
            ModelState.Remove("LogoPath");
            ModelState.Remove("Tasks");
            ModelState.Remove("Users");

            if (model.EndDate < model.StartDate)
            {
                ModelState.AddModelError("EndDate", "End Date cannot be earlier than Start Date.");
            }

            if (!ModelState.IsValid)
            {
                LoadProjectDropdowns(model.PriceType);
                return View(model);
            }

            try
            {
                model.LogoPath = SaveUploadedFile(logo, "logos") ?? string.Empty;
                model.FilePath = SaveUploadedFile(file, "files") ?? string.Empty;

                _projectService.InsertProject(model, Users);
                TempData["Success"] = "Project added successfully!";
                return RedirectToAction("ProjectList");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to add project: " + ex.Message;
                LoadProjectDropdowns(model.PriceType);
                return View(model);
            }
        }

        // ============================================================
        // EDIT PROJECT
        // ============================================================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var project = _projectService.GetProjectById(id);
                if (project == null)
                {
                    TempData["Error"] = "Project not found.";
                    return RedirectToAction("ProjectList");
                }

                LoadProjectDropdowns(project.PriceType, project.Status);
                ViewBag.AssignedUserIds = _projectService.GetProjectMembers(id)
                    .Select(u => u.UserId)
                    .ToList();

                return View(project);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not load project for editing: " + ex.Message;
                return RedirectToAction("ProjectList");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Projects model, List<int>? Users, IFormFile? logo, IFormFile? file)
        {
            model.ProjectId = id > 0 ? id : model.ProjectId;

            ModelState.Remove("FilePath");
            ModelState.Remove("LogoPath");
            ModelState.Remove("Tasks");
            ModelState.Remove("Users");

            if (model.EndDate < model.StartDate)
            {
                ModelState.AddModelError("EndDate", "End Date cannot be earlier than Start Date.");
            }

            if (!ModelState.IsValid)
            {
                LoadProjectDropdowns(model.PriceType, model.Status);
                ViewBag.AssignedUserIds = Users ?? new List<int>();
                return View(model);
            }

            try
            {
                // Save new files only when uploaded; otherwise keep existing DB values
                model.LogoPath = SaveUploadedFile(logo, "logos") ?? string.Empty;
                model.FilePath = SaveUploadedFile(file, "files") ?? string.Empty;

                _projectService.UpdateProject(model, Users, replaceMembers: true);
                TempData["Success"] = "Project updated successfully!";
                return RedirectToAction("ProjectList");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to update project: " + ex.Message;
                LoadProjectDropdowns(model.PriceType, model.Status);
                ViewBag.AssignedUserIds = Users ?? new List<int>();
                return View(model);
            }
        }

        // ============================================================
        // DELETE PROJECT
        // ============================================================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                _projectService.DeleteProject(id);
                TempData["Success"] = "Project deleted successfully!";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to delete project: " + ex.Message;
            }

            return RedirectToAction("ProjectList");
        }

        // ============================================================
        // UPDATE PROJECT STATUS
        // ============================================================
        [HttpPost]
        public IActionResult UpdateStatus(int projectId, string status)
        {
            try
            {
                _projectService.UpdateProjectStatus(projectId, status);
                TempData["Success"] = "Project status updated to " + status + ".";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to update status: " + ex.Message;
            }

            return RedirectToAction("ProjectList");
        }

        // ============================================================
        // PROJECT REPORT
        // ============================================================
        [HttpGet]
        public IActionResult ProjectReport(string status = "", string priority = "")
        {
            try
            {
                var summary = _projectService.GetProjectSummary();
                var chartData = _projectService.GetProjectChart();
                var list = _projectService.GetProjectReportList(status, priority);

                int total = summary.TotalProjects;
                int activeCount = 0;
                foreach (var item in chartData)
                {
                    var propLabel = item.GetType().GetProperty("Status")?.GetValue(item)?.ToString();
                    var propCount = Convert.ToInt32(item.GetType().GetProperty("Count")?.GetValue(item) ?? 0);
                    if (string.Equals(propLabel, "Active Project", StringComparison.OrdinalIgnoreCase))
                        activeCount = propCount;
                }

                ViewBag.TotalProjects = total;
                ViewBag.CompletedProjects = summary.CompletedProjects;
                ViewBag.OverdueProjects = summary.OverdueProjects;
                ViewBag.OnHoldProjects = summary.OnholdProjects;

                ViewBag.OverduePercentage = total > 0 ? (summary.OverdueProjects * 100 / total) : 0;
                ViewBag.OnHoldPercentage = total > 0 ? (summary.OnholdProjects * 100 / total) : 0;
                ViewBag.ActivePercentage = total > 0 ? (activeCount * 100 / total) : 0;
                ViewBag.CompletedPercentage = total > 0 ? (summary.CompletedProjects * 100 / total) : 0;

                ViewBag.JsonData = JsonSerializer.Serialize(chartData);

                return View(list);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not load project report: " + ex.Message;
                ViewBag.TotalProjects = 0;
                ViewBag.CompletedProjects = 0;
                ViewBag.OverdueProjects = 0;
                ViewBag.OnHoldProjects = 0;
                ViewBag.OverduePercentage = 0;
                ViewBag.OnHoldPercentage = 0;
                ViewBag.ActivePercentage = 0;
                ViewBag.JsonData = "[]";
                return View(new List<dynamic>());
            }
        }

        // ============================================================
        // TASK REPORT
        // ============================================================
        [HttpGet]
        public IActionResult TaskReport(string status = "", string priority = "")
        {
            try
            {
                var summary = _projectService.GetTaskSummary();
                var chartData = _projectService.GetTaskChart();
                var tasks = _projectService.GetTaskReportList(status, priority);

                int total = summary.TotalTasks;
                int inProgressCount = 0;
                foreach (var item in chartData)
                {
                    var propLabel = item.GetType().GetProperty("Status")?.GetValue(item)?.ToString();
                    var propCount = Convert.ToInt32(item.GetType().GetProperty("Count")?.GetValue(item) ?? 0);
                    if (string.Equals(propLabel, "Inprogress", StringComparison.OrdinalIgnoreCase))
                        inProgressCount = propCount;
                }

                ViewBag.TotalTasks = total;
                ViewBag.Completed = summary.CompletedTasks;
                ViewBag.OnHold = summary.OnHoldTasks;
                ViewBag.Overdue = summary.OverdueTasks;
                ViewBag.InProgress = inProgressCount;

                ViewBag.CompletedPercentage = total > 0 ? (summary.CompletedTasks * 100 / total) : 0;
                ViewBag.OnHoldPercentage = total > 0 ? (summary.OnHoldTasks * 100 / total) : 0;
                ViewBag.OverduePercentage = total > 0 ? (summary.OverdueTasks * 100 / total) : 0;

                ViewBag.JsonData = JsonSerializer.Serialize(chartData);

                return View(tasks);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not load task report: " + ex.Message;
                ViewBag.TotalTasks = 0;
                ViewBag.Completed = 0;
                ViewBag.OnHold = 0;
                ViewBag.Overdue = 0;
                ViewBag.InProgress = 0;
                ViewBag.CompletedPercentage = 0;
                ViewBag.OnHoldPercentage = 0;
                ViewBag.OverduePercentage = 0;
                ViewBag.JsonData = "[]";
                return View(new List<Tasks>());
            }
        }

        // ============================================================
        // EXPORTS (CSV for Excel, no extra packages needed)
        // ============================================================
        [HttpGet]
        public IActionResult ExportToExcel()
        {
            var list = _projectService.GetProjectReportList();
            var sb = new StringBuilder();
            sb.AppendLine("Project ID,Project Name,Leader,Members,Deadline,Priority,Status");

            foreach (var p in list)
            {
                sb.AppendLine($"{p.ProjectId},\"{EscapeCsv(p.ProjectName)}\",\"{EscapeCsv(p.ManagerName)}\",{p.Members},{p.EndDate:dd/MM/yyyy},{p.Priority},{p.Status}");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "ProjectReport.csv");
        }

        [HttpGet]
        public IActionResult TaskExportToExcel()
        {
            var list = _projectService.GetTaskReportList();
            var sb = new StringBuilder();
            sb.AppendLine("Task ID,Task Name,Project Name,Due Date,Priority,Status");

            foreach (var t in list)
            {
                sb.AppendLine($"{t.TaskId},\"{EscapeCsv(t.Title)}\",\"{EscapeCsv(t.Project?.ProjectName ?? "")}\",{t.Deadline:yyyy-MM-dd},{t.Priority},{t.Status}");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "TaskReport.csv");
        }

        [HttpGet]
        public IActionResult ExportToPDF()
        {
            TempData["Info"] = "To save as PDF, use your browser's Print option (Ctrl+P -> Save as PDF).";
            return RedirectToAction("ProjectReport");
        }

        [HttpGet]
        public IActionResult TaskExportToPDF()
        {
            TempData["Info"] = "To save as PDF, use your browser's Print option (Ctrl+P -> Save as PDF).";
            return RedirectToAction("TaskReport");
        }

        // ============================================================
        // HELPERS
        // ============================================================
        private void LoadProjectDropdowns(string? selectedCurrency = null, string? selectedStatus = null)
        {
            var currencies = new List<string> { "$", "INR", "EUR", "GBP" };
            ViewBag.CurrencyList = new SelectList(currencies, selectedCurrency);

            ViewBag.StatusList = new List<SelectListItem>
            {
                new SelectListItem { Text = "Active", Value = "Active", Selected = selectedStatus == "Active" },
                new SelectListItem { Text = "Inactive", Value = "Inactive", Selected = selectedStatus == "Inactive" }
            };

            ViewBag.Users = _projectService.GetUserDropdown();
            ViewBag.Managers = _projectService.GetManagers();
        }

        private string? SaveUploadedFile(IFormFile? uploadedFile, string subFolder)
        {
            if (uploadedFile == null || uploadedFile.Length == 0)
                return null;

            string folderPath = Path.Combine(_env.WebRootPath, "uploads", subFolder);
            Directory.CreateDirectory(folderPath);

            string safeName = Path.GetFileName(uploadedFile.FileName).Replace(" ", "_");
            string fileName = $"{Guid.NewGuid():N}_{safeName}";
            string fullPath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                uploadedFile.CopyTo(stream);
            }

            return $"uploads/{subFolder}/{fileName}";
        }

        private static string EscapeCsv(string value)
        {
            return (value ?? string.Empty).Replace("\"", "\"\"");
        }
    }
}
