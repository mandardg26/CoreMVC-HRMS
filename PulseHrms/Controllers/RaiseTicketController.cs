using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Models;
using PulseHrms.Services.Interface;

namespace PulseHrms.Controllers
{
    public class RaiseTicketController : Controller
    {


        private readonly IEmployeeTicketService service;
        private readonly ITicketService ticketService;
        private readonly IWebHostEnvironment env;

        public RaiseTicketController(IEmployeeTicketService service, ITicketService ticketService, IWebHostEnvironment env)
        {
            this.service = service;
            this.ticketService = ticketService;
            this.env = env;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Usession") == null && HttpContext.Session.GetString("Manager") == null)
            {
                context.Result = RedirectToAction("AuthLogin", "Auth");
            }
        }

        public IActionResult Raise()
        {
            ViewBag.Users = ticketService.Options("SP_GetUsers");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Raise(TicketModel t, IFormFile? attachment)
        {
            ViewBag.Users = ticketService.Options("SP_GetUsers");

            if (string.IsNullOrWhiteSpace(t.Subject) || string.IsNullOrWhiteSpace(t.TicketDescription) || t.AssignedTo == 0)
            {
                ViewBag.Error = "Please fill all required fields.";
                return View();
            }

            string fileName = "";
            string filePath = "";

            if (attachment != null)
            {
                string ext = Path.GetExtension(attachment.FileName).ToLower();
                string[] allowed = { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png", ".txt" };

                if (!allowed.Contains(ext) || attachment.Length > 5 * 1024 * 1024)
                {
                    ViewBag.Error = "Choose an allowed file up to 5 MB.";
                    return View();
                }

                string folder = Path.Combine(env.WebRootPath, "TicketUploads");
                Directory.CreateDirectory(folder);

                string newName = Guid.NewGuid() + ext;

                using (var stream = System.IO.File.Create(Path.Combine(folder, newName)))
                {
                    attachment.CopyTo(stream);
                }

                fileName = Path.GetFileName(attachment.FileName);
                filePath = "/TicketUploads/" + newName;
            }

            int userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            service.Raise(t, userId, fileName, filePath);

            TempData["Message"] = "Ticket submitted successfully.";
            return RedirectToAction("Index", "UserTicket");
        }
    }
}


