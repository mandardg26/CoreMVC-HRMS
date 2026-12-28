using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Text;

namespace PulseHrms.Controllers
{
    public class UserTicketController : Controller
    {



        private readonly IEmployeeTicketService service;

        public UserTicketController(IEmployeeTicketService service)
        {
            this.service = service;
        }

       
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Usession") == null && HttpContext.Session.GetString("Manager") == null)
            {
                context.Result = RedirectToAction("AuthLogin", "Auth");
            }
        }

        public IActionResult Index()
        {
            int userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var tickets = service.FetchMine(userId);
            return View(tickets);
        }
    }
}


