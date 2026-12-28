using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Services.Interface;

namespace PulseHrms.Controllers
{
    public class TicketDetailsController : Controller
    {
        private readonly ITicketService tickets;

        public TicketDetailsController(ITicketService tickets)
        {
            this.tickets = tickets;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                context.Result = RedirectToAction("AuthLogin", "Auth");
            }
        }

        public IActionResult Details(int id = 0)
        {
            ViewBag.SelectedId = id;
            ViewBag.Replies = tickets.Replies(id);

            var list = tickets.FetchAll();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddReply(int ticketId, string? reply)
        {
            if (!string.IsNullOrWhiteSpace(reply))
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId")!);
                tickets.AddReply(ticketId, reply.Trim(), userId);
            }

            return RedirectToAction("Details", new { id = ticketId });
        }
    }

}

