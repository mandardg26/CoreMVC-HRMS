using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Models;
using PulseHrms.Services.Interface;

namespace PulseHrms.Controllers
{
    public class TrainingController : Controller
    {
        private readonly ITrainingService trainings;

        public TrainingController(ITrainingService trainings)
        {
            this.trainings = trainings;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                context.Result = RedirectToAction("AuthLogin", "Auth");
            }
        }

        public IActionResult TrainingList()
        {
            var list = trainings.FetchAll();
            return View(list);
        }

        public IActionResult AddTraining(int id = 0)
        {
            ViewBag.Trainers = trainings.Lookup("sp_fetchTrainerList");
            ViewBag.Types = trainings.Lookup("sp_fetchTrainingTypeList");
            ViewBag.Employees = trainings.Lookup("sp_fetchEmployeeList");

            var training = trainings.FetchAll().Find(x => x.TrainingId == id);

            if (training == null)
            {
                training = new TrainingModel();
            }

            return View(training);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTraining(TrainingModel t)
        {
            if (t.TrainerId == 0 || t.TrainingTypeId == 0 || t.UserId == 0 || t.EndDate < t.StartDate)
            {
                TempData["Message"] = "Select all dropdowns and check the dates.";
                return RedirectToAction("AddTraining", new { id = t.TrainingId });
            }

            trainings.Save(t, HttpContext.Session.GetString("Admin")!);
            return RedirectToAction("TrainingList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteTraining(int id)
        {
            trainings.Delete(id);
            return RedirectToAction("TrainingList");
        }
    }
}
