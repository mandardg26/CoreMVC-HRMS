using Microsoft.AspNetCore.Mvc;
using Pulse360.Models;
using PulseHrms.Services;

namespace PulseHrms.Controllers
{
    public class TaskAssignController : Controller
    {
        private readonly ProjectService _projectService;

        public TaskAssignController(ProjectService projectService)
        {
            _projectService = projectService;
        }

        public IActionResult Index()
        {
            return RedirectToAction("TaskBoard");
        }

        // ============================================================
        // ADD / UPDATE TASK BOARD ENTRY
        // ============================================================
        [HttpGet]
        public IActionResult TaskBoard()
        {
            ViewBag.Projects = _projectService.GetProjectDropdown(status: "Active");
            return View(new TaskBoards { DueDate = DateTime.Today.AddDays(7) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TaskBoard(TaskBoards model)
        {
            ModelState.Remove("Project");
            ModelState.Remove("Task");

            if (model.ProjectId <= 0)
                ModelState.AddModelError("ProjectId", "Please select a project.");

            if (model.TaskId <= 0)
                ModelState.AddModelError("TaskId", "Please select a task.");

            if (!ModelState.IsValid)
            {
                ViewBag.Projects = _projectService.GetProjectDropdown(status: "Active");
                return View(model);
            }

            try
            {
                _projectService.InsertTaskBoard(model);
                TempData["Success"] = "Task added to board successfully!";
                return RedirectToAction("Index", "TaskBoard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to save task board entry: " + ex.Message;
                ViewBag.Projects = _projectService.GetProjectDropdown(status: "Active");
                return View(model);
            }
        }

        // ============================================================
        // AJAX: GET TASKS BY PROJECT
        // ============================================================
        [HttpGet]
        public JsonResult GetTasksByProject(int projectId)
        {
            try
            {
                var tasks = _projectService.GetTasksByProject(projectId);
                var data = tasks.Select(t => new
                {
                    taskId = t.TaskId,
                    title = t.Title
                }).ToList();

                return Json(data);
            }
            catch
            {
                return Json(new List<object>());
            }
        }
    }
}
