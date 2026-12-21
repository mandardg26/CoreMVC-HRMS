using Microsoft.AspNetCore.Mvc;

namespace PulseHrms.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
