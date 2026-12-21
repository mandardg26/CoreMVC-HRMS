using Microsoft.AspNetCore.Mvc;

namespace PulseHrms.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult ManagerDash()
        {
            return View();
        }
    }
}
