using Microsoft.AspNetCore.Mvc;

namespace PulseHrms.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult EmployeeDash()
        {
            return View();
        }
    }
}
