using Microsoft.AspNetCore.Mvc;
using PulseHrms.Services;

namespace PulseHrms.Controllers
{
    public class TaskBoardController : Controller
    {
        private readonly ProjectService _projectService;

        public TaskBoardController(ProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public IActionResult Index(string? searchQuery = null, string? priority = null, string? status = null)
        {
            try
            {
                var statuses = new List<string> { "Pending", "Inprogress", "Onhold", "Completed" };
                ViewBag.Statuses = statuses;

                var projects = _projectService.GetProjectDropdown(search: searchQuery, status: null);
                var boardData = new List<dynamic>();

                foreach (var p in projects)
                {
                    var counts = _projectService.GetTaskBoardCounts(p.ProjectId);
                    var tasks = _projectService.GetTaskBoardByProject(p.ProjectId, priority, status);

                    boardData.Add(new
                    {
                        p.ProjectId,
                        p.ProjectName,
                        counts.TotalTasks,
                        counts.PendingTasks,
                        counts.CompletedTasks,
                        Tasks = tasks
                    });
                }

                return View(boardData);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not load task board: " + ex.Message;
                ViewBag.Statuses = new List<string> { "Pending", "Inprogress", "Onhold", "Completed" };
                return View(new List<dynamic>());
            }
        }
    }
}
