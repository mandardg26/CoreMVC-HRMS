using Microsoft.AspNetCore.Mvc;
using PulseHrms.Models;
using PulseHrms.Services;
using System.Xml.Linq;

namespace PulseHrms.Controllers
{
    public class AuthController : Controller
    {
        Service sr;
        public IActionResult Index() {

            return View();
        
        }

        public AuthController(Service service)
        {
            sr = service;
        }

        [HttpGet]
        public IActionResult AuthLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AuthLogin(UserModel u) {

            var usdata = sr.UsLogin(u);


            if (usdata!=null)
             {
                if (usdata.RoleName.Equals("Admin"))
                {
                    HttpContext.Session.SetString("Admin", usdata.Email);
                    HttpContext.Session.SetString("UserId", usdata.UserId.ToString());

                    return RedirectToAction("Dashboard", "Admin");
                }
                else if (usdata.RoleName.Equals("Employee"))
                {
                    HttpContext.Session.SetString("Usession", usdata.Email);
                    HttpContext.Session.SetString("UserId", usdata.UserId.ToString());

                    return RedirectToAction("EmployeeDash", "Employee");
                }
                else if (usdata.RoleName.Equals("Manager"))
                {
                    HttpContext.Session.SetString("Manager", usdata.Email);
                    HttpContext.Session.SetString("UserId", usdata.UserId.ToString());

                    return RedirectToAction("ManagerDash", "Manager");
                }



            }

            ViewBag.Error = "Invalid Email or Password";
            return View(u);


        }
        [HttpPost]
        public IActionResult Logout() { 
        
        HttpContext.Session.Clear();

            return RedirectToAction("AuthLogin", "Auth");
        
        
        }


    }
}
