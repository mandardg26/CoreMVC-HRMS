using Microsoft.AspNetCore.Mvc;
using PulseHrms.Services.Interface;
using PulseHrms.Models;
using System.Reflection.Metadata;

namespace PulseHrms.Controllers
{
    public class AdminDocNameController : Controller
    {
        IAdminDocName sr;

        public AdminDocNameController(IAdminDocName service)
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
        public IActionResult AddAdminDocName(AdminDocName d)
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (string.IsNullOrWhiteSpace(d.DocName))
            {
                ViewBag.Error = "Please enter document name";
                return View("Index");
            }

            bool result = sr.AddAdminDocName(d);
            if (result)
            {
                TempData["Success"] = "Document Added Successfully";
                return RedirectToAction("AdminDocNameList");
            }
            else
            {
                TempData["Error"] = "Document name already exist";
            }
            return RedirectToAction("Index");
            
        }

        public IActionResult AdminDocNameList()
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            List<AdminDocName> list = sr.GetAdminDocNames();

            return View(list);
        }



        [HttpGet]
        public IActionResult EditAdminDocName(int id)
        {

            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            AdminDocName d = sr.GetAdminDocNameById(id);
            if(d == null)
            {
                return NotFound();
            }

            
            return View(d);
        }

        [HttpPost]
        public IActionResult EditAdminDocName(AdminDocName d)
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (string.IsNullOrWhiteSpace(d.DocName))
            {
                TempData["Error"] = "Please Enter Document Name";
                return View(d);
            }
            bool result = sr.UpdateAdminDocName(d);
            if (result)
            {
                TempData["Success"] = "Document Updated Successfully";
            }
            else
            {
                TempData["Error"] = "Document could not be updated ";
            }

            return RedirectToAction("AdminDocNameList");
        }

        [HttpPost]
        public IActionResult DeleteAdminDocName(int id)
        {
            if(HttpContext.Session.GetString == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }
            bool result = sr.DeleteAdminDocName(id);
            if (result)
            {
                TempData["Success"] = "Document Deleted Successfully";
            }
            else
            {
                TempData["Error"] = "Document could not be deleted";
            }
            return RedirectToAction("AdminDocNameList");
            
        }

    }

    
        
}
