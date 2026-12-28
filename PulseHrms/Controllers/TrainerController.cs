using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Models;
using PulseHrms.Services.Interface;

namespace PulseHrms.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainers;
        private readonly IWebHostEnvironment env;

        public TrainerController(ITrainerService trainers, IWebHostEnvironment env)
        {
            this.trainers = trainers;
            this.env = env;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                context.Result = RedirectToAction("AuthLogin", "Auth");
            }
        }

        public IActionResult Trainers()
        {
            var list = trainers.FetchAll();
            return View("~/Views/Training/Trainers.cshtml", list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveTrainer(TrainerModel t, IFormFile? photo)
        {
            if (string.IsNullOrWhiteSpace(t.FirstName) || string.IsNullOrWhiteSpace(t.Email))
            {
                TempData["Message"] = "First name and email are required.";
                return RedirectToAction("Trainers");
            }

            t.ProfilePicture = "";

            if (photo != null)
            {
                string ext = Path.GetExtension(photo.FileName).ToLower();

                if ((ext != ".jpg" && ext != ".jpeg" && ext != ".png") || photo.Length > 2 * 1024 * 1024)
                {
                    TempData["Message"] = "Choose a JPG or PNG photo up to 2 MB.";
                    return RedirectToAction("Trainers");
                }

                t.ProfilePicture = SavePhoto(photo, ext);
            }

            bool saved;

            if (t.TrainerId == 0)
            {
                saved = trainers.Save(t);
            }
            else
            {
                saved = trainers.Update(t);
            }

            if (!saved)
            {
                TempData["Message"] = "A trainer with this email already exists.";
            }

            return RedirectToAction("Trainers");
        }

        private string SavePhoto(IFormFile photo, string ext)
        {
            string folder = Path.Combine(env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + ext;

            using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
            {
                photo.CopyTo(stream);
            }

            return "/uploads/" + fileName;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteTrainer(int id)
        {
            if (trainers.Delete(id))
            {
                TempData["Message"] = "Deleted successfully.";
            }
            else
            {
                TempData["Message"] = "This trainer is used by a training.";
            }

            return RedirectToAction("Trainers");
        }
    }
}

