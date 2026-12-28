using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Text;

namespace PulseHrms.Controllers
{
    public class TicketController:Controller
    {

        private readonly ITicketService service;

        public TicketController(ITicketService service)
        {
            this.service = service;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                context.Result = RedirectToAction("AuthLogin", "Auth");
            }
        }

        public IActionResult Index()
        {
            ViewBag.Categories = service.Options("SP_GetCategories");
            ViewBag.Users = service.Options("SP_GetUsers");
            var tickets = service.FetchAll();
            return View(tickets);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTicket(TicketModel t)
        {
            if (string.IsNullOrWhiteSpace(t.TicketTitle) || string.IsNullOrWhiteSpace(t.Subject)
                || string.IsNullOrWhiteSpace(t.EventCategory) || t.AssignedTo == 0)
            {
                TempData["Message"] = "Please fill all required fields.";
            }
            else
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId")!);
                service.AddTicket(t, userId);
                TempData["Message"] = "Ticket created successfully.";
            }

            return RedirectToAction("Index");
        }

        public IActionResult ExportExcel()
        {
           
            string csv = "\uFEFFTicket ID,Title,Category,Subject,Assigned By,Assigned To,Priority,Status,Description,Created Date\n";

            foreach (var t in service.FetchAll())
            {
                csv += $"{t.TicketId},{Cell(t.TicketTitle)},{Cell(t.EventCategory)},{Cell(t.Subject)},"
                     + $"{Cell(t.AssignedByName)},{Cell(t.AssignedToName)},{Cell(t.Priority)},{Cell(t.Status)},"
                     + $"{Cell(t.TicketDescription)},{t.CreatedAt:dd-MM-yyyy HH:mm}\n";
            }

            return File(Encoding.UTF8.GetBytes(csv), "text/csv", "Tickets.csv");
        }

      
        private string Cell(string? text)
        {
            return "\"" + (text ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
