using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Services.Interface;

namespace PulseHrms.Controllers
{
    public class TicketCategoryController : Controller
    {
        private readonly ITicketService tickets;

        public TicketCategoryController(ITicketService tickets)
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddCategory(string? categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                TempData["Message"] = "Please enter category name.";
            }
            else if (tickets.AddCategory(categoryName.Trim()))
            {
                TempData["Message"] = "Category created successfully.";
            }
            else
            {
                TempData["Message"] = "This category already exists.";
            }

            return RedirectToAction("Index", "Ticket");
        }
    }
}

