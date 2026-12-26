using Microsoft.AspNetCore.Mvc;
using PulseHrms.Services.Interface;
using PulseHrms.Models;

namespace PulseHrms.Controllers
{
    public class EmployeeDocNameController : Controller
    {
        IEmployeeDocName sr;

        public EmployeeDocNameController(IEmployeeDocName service)
        {
            sr = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }
            return View();
        }
        [HttpPost]
        public IActionResult AddEmployeeDocName(EmployeeDocName e)
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");

            }

            if (string.IsNullOrWhiteSpace(e.DocName))
            {
                ViewBag.Error = "Please enter document name";
                return View("Index");
            }

            bool result = sr.AddEmployeeDocName(e);
            if (result)
            {
                TempData["Success"] = "Document Added Successfully";
                return RedirectToAction("EmployeeDocNameList");
            }
            else
            {
                TempData["Error"] = "Document already exist";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult EmployeeDocNameList()
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            List<EmployeeDocName> list = sr.GetEmployeeDocNames();

            return View(list);
        }


        [HttpGet]
        public IActionResult EditEmployeeDocName(int id)
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            EmployeeDocName e = sr.GetEmployeeDocNameById(id);

            if(e == null)
            {
                return NotFound();
            }


            return View (e);

        }


        [HttpPost]
        public IActionResult EditEmployeeDocName(EmployeeDocName e)
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (string.IsNullOrWhiteSpace(e.DocName))
            {
                TempData["Message"] = "Please Enter Documnet Name";
                return View(e);
            }

            bool result = sr.UpdateEmployeeDocName(e);
            if (result)
            {
                TempData["Success"] = "Document Updated Successfully";
            }
            else
            {
                TempData["Error"] = "Document could not be updated";

            }
            return RedirectToAction("EmployeeDocNameList");
        }


        public IActionResult DeleteEmployeeDocName(int id)
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin","Auth");
            }

            bool result = sr.DeleteEmployeeDocName(id);
            if (result)
            {
                TempData["Success"] = "Document Deleted Sucessfully";
            }
            else
            {
                TempData["Error"] = "Document could not be deleted";
            }
            return RedirectToAction("EmployeeDocNameList");
        }
    }
}
