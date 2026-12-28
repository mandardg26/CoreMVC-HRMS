using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Models;
using PulseHrms.Services.Interface;

namespace PulseHrms.Controllers
{
    public class TrainingTypeController : Controller
    {
        private readonly ITrainingTypeService types;

        public TrainingTypeController(ITrainingTypeService types)
        {
            this.types = types;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                context.Result = RedirectToAction("AuthLogin", "Auth");
            }
        }

        public IActionResult TrainingType()
        {
            var list = types.FetchAll();
            return View("~/Views/Training/TrainingType.cshtml", list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveType(TrainingTypeModel t)
        {
            if (string.IsNullOrWhiteSpace(t.TrainingTypeName))
            {
                TempData["Message"] = "Please enter the training type.";
            }
            else if (!types.Save(t))
            {
                TempData["Message"] = "This training type already exists.";
            }

            return RedirectToAction("TrainingType");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteType(int id)
        {
            if (types.Delete(id))
            {
                TempData["Message"] = "Deleted successfully.";
            }
            else
            {
                TempData["Message"] = "This type is used by a training.";
            }

            return RedirectToAction("TrainingType");
        }
    }
}

