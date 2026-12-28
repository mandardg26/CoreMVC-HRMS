using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Services.Interface;
using System.Text;

namespace PulseHrms.Controllers
{
    public class UserTicketDetailsController : Controller
    {
        private readonly IEmployeeTicketService service;
        private readonly ITicketService ticketService;

        public UserTicketDetailsController(IEmployeeTicketService service, ITicketService ticketService)
        {
            this.service = service;
            this.ticketService = ticketService;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Usession") == null && HttpContext.Session.GetString("Manager") == null)
            {
                context.Result = RedirectToAction("AuthLogin", "Auth");
            }
        }

        private int UserId()
        {
            return int.Parse(HttpContext.Session.GetString("UserId")!);
        }

        public IActionResult Details(int id = 0)
        {
            var tickets = service.FetchMine(UserId());

            if (id > 0)
            {
                tickets = tickets.FindAll(x => x.TicketId == id);
            }

            ViewBag.UserId = UserId();
            ViewBag.History = service.History(UserId());
            ViewBag.Attachments = service.Attachments(UserId());
            return View(tickets);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Change(int ticketId, string command)
        {
            service.ChangeStatus(ticketId, UserId(), command);
            return RedirectToAction("Details", new { id = ticketId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Comment(int ticketId, string? message)
        {
            bool myTicket = service.FetchMine(UserId()).Exists(x => x.TicketId == ticketId);

            if (myTicket && !string.IsNullOrWhiteSpace(message))
            {
                ticketService.AddReply(ticketId, message.Trim(), UserId());
            }

            return RedirectToAction("Details", new { id = ticketId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Resolve(int ticketId, string? solution, string? notes)
        {
            if (!string.IsNullOrWhiteSpace(solution))
            {
                service.Resolve(ticketId, UserId(), solution.Trim(), (notes ?? "").Trim());
            }

            return RedirectToAction("Details", new { id = ticketId });
        }

        public IActionResult ExportExcel()
        {
            string csv = "\uFEFFTicket No,Subject,Description,Priority,Status,Raised By,Assigned To,Created,Assigned,Started,Resolved,Closed\n";

            foreach (var t in service.FetchMine(UserId()))
            {
                csv += $"TKT-{t.TicketId},{Cell(t.Subject)},{Cell(t.TicketDescription)},{Cell(t.Priority)},"
                     + $"{Cell(t.Status)},{Cell(t.AssignedByName)},{Cell(t.AssignedToName)},{t.CreatedAt},"
                     + $"{t.AssignedDate},{t.StartedDate},{t.ResolvedDate},{t.ClosedDate}\n";
            }

            return File(Encoding.UTF8.GetBytes(csv), "text/csv", "MyTickets.csv");
        }

        private string Cell(string? text)
        {
            return "\"" + (text ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
