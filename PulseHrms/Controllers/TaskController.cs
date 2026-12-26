using Microsoft.AspNetCore.Mvc;
using Pulse360.Models;
using PulseHrms.Services;

namespace PulseHrms.Controllers
{
    public class TaskController : Controller
    {
        private readonly ProjectService _projectService;
        private readonly IWebHostEnvironment _env;

        public TaskController(ProjectService projectService, IWebHostEnvironment env)
        {
            _projectService = projectService;
            _env = env;
        }

        // ============================================================
        // TASK OVERVIEW
        // ============================================================
        [HttpGet]
        public IActionResult Index(string priority = "All", DateTime? dueDate = null)
        {
            try
            {
                var summary = _projectService.GetProjectTaskSummary(priority, dueDate);
                ViewBag.SelectedPriority = priority;
                ViewBag.SelectedDueDate = dueDate?.ToString("yyyy-MM-dd");
                return View(summary);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not load task summary: " + ex.Message;
                return View(new List<dynamic>());
            }
        }

        // ============================================================
        // ADD TASK
        // ============================================================
        [HttpGet]
        public IActionResult Task()
        {
            LoadTaskDropdowns();
            return View(new Tasks { Deadline = DateTime.Today.AddDays(7) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Task(Tasks model, List<int>? AssignedUserIds, IFormFile? file)
        {
            // Navigation properties are not submitted from the form
            ModelState.Remove("Project");
            ModelState.Remove("TaskBoards");
            ModelState.Remove("Taskmember");
            ModelState.Remove("FilePath");

            if (model.ProjectId <= 0)
            {
                ModelState.AddModelError("ProjectId", "Please select a project.");
            }

            if (!ModelState.IsValid)
            {
                LoadTaskDropdowns();
                return View(model);
            }

            try
            {
                model.FilePath = SaveUploadedFile(file, "tasks");
                _projectService.InsertTask(model, AssignedUserIds);

                TempData["Success"] = "Task added successfully!";
                TempData["Smsg"] = "Task added successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to add task: " + ex.Message;
                TempData["msg"] = "Failed to add task: " + ex.Message;
                LoadTaskDropdowns();
                return View(model);
            }
        }

        // ============================================================
        // EDIT TASK
        // ============================================================
        [HttpGet]
        public IActionResult Edit(int taskId)
        {
            try
            {
                var task = _projectService.GetTaskById(taskId);
                if (task == null)
                {
                    TempData["Error"] = "Task not found.";
                    return RedirectToAction("Index", "TaskBoard");
                }

                ViewBag.AssignedUserIds = _projectService.GetTaskMemberIds(taskId);
                ViewBag.AllUsers = _projectService.GetUserDropdown();
                return View(task);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not load task for editing: " + ex.Message;
                return RedirectToAction("Index", "TaskBoard");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Tasks model, List<int>? AssignedUserIds, IFormFile? file)
        {
            ModelState.Remove("Project");
            ModelState.Remove("TaskBoards");
            ModelState.Remove("Taskmember");
            ModelState.Remove("FilePath");

            // Ensure ProjectId and Status are preserved if omitted by the form
            if (model.ProjectId <= 0 || string.IsNullOrEmpty(model.Status))
            {
                var existing = _projectService.GetTaskById(model.TaskId);
                if (existing != null)
                {
                    if (model.ProjectId <= 0)
                        model.ProjectId = existing.ProjectId;
                    if (string.IsNullOrEmpty(model.Status))
                        model.Status = existing.Status;
                    ModelState.Remove("Status");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.AssignedUserIds = AssignedUserIds ?? new List<int>();
                ViewBag.AllUsers = _projectService.GetUserDropdown();
                return View(model);
            }

            try
            {
                // Keep existing file if no new file is uploaded
                model.FilePath = SaveUploadedFile(file, "tasks");
                _projectService.UpdateTask(model, AssignedUserIds, replaceMembers: true);

                TempData["Success"] = "Task updated successfully!";
                return RedirectToAction("Index", "TaskBoard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to update task: " + ex.Message;
                ViewBag.AssignedUserIds = AssignedUserIds ?? new List<int>();
                ViewBag.AllUsers = _projectService.GetUserDropdown();
                return View(model);
            }
        }

        // ============================================================
        // DELETE TASK
        // ============================================================
        [HttpGet]
        public IActionResult Delete(int taskId)
        {
            try
            {
                _projectService.DeleteTask(taskId);
                TempData["Success"] = "Task deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to delete task: " + ex.Message;
            }

            return RedirectToAction("Index", "TaskBoard");
        }

        // ============================================================
        // AJAX: GET PROJECT MEMBERS
        // ============================================================
        [HttpGet]
        public JsonResult GetProjectMembers(int projectId)
        {
            try
            {
                var members = _projectService.GetProjectMembers(projectId);
                var data = members.Select(m => new
                {
                    userId = m.UserId,
                    fullName = m.FullName
                }).ToList();

                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, data = new List<object>() });
            }
        }

        // ============================================================
        // STATUS & PROGRESS UPDATES
        // ============================================================
        [HttpPost]
        public IActionResult UpdateStatus(int taskId, string status)
        {
            try
            {
                _projectService.UpdateTaskStatus(taskId, status);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult UpdateProgress(int taskId, decimal percentage)
        {
            try
            {
                _projectService.UpdateTaskProgress(taskId, percentage);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private void LoadTaskDropdowns()
        {
            ViewBag.Projects = _projectService.GetProjectDropdown(status: "Active");
            ViewBag.Members = _projectService.GetUserDropdown();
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

            return $"/uploads/{subFolder}/{fileName}";
        }
    }
}
