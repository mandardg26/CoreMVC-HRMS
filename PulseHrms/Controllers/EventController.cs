using Microsoft.AspNetCore.Mvc;
using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Globalization;
using System.Text.RegularExpressions;

namespace PulseHrms.Controllers
{
    public class EventController : Controller
    {
        private readonly IEventService events;
        private readonly IEventTypeService types;

        public EventController(IEventService events, IEventTypeService types)
        {
            this.events = events;
            this.types = types;
        }

        
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Admin") != null;
        }

        private bool IsUser()
        {
            return HttpContext.Session.GetString("Usession") != null
                || HttpContext.Session.GetString("Manager") != null;
        }

        private IActionResult LoginPage()
        {
            return RedirectToAction("AuthLogin", "Auth");
        }

       
        private List<T> Paged<T>(List<T> list, int page, int size)
        {
            int totalPages = (int)Math.Ceiling(list.Count / (double)size);

            if (page > totalPages) page = totalPages;
            if (page < 1) page = 1;

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;

            return list.Skip((page - 1) * size).Take(size).ToList();
        }

        public IActionResult EventAdd(int page = 1)
        {
            if (!IsAdmin()) return LoginPage();

            var list = events.FetchEvents();
            return View(Paged(list, page, 5));
        }

        public IActionResult UserEvent(int page = 1)
        {
            if (!IsUser()) return LoginPage();

            var list = events.FetchEvents();
            return View(Paged(list, page, 5));
        }

        public IActionResult EventList(int page = 1)
        {
            if (!IsAdmin()) return LoginPage();

            var list = events.FetchEventList();
            return View(Paged(list, page, 10));
        }

        public IActionResult AddMasterEvent()
        {
            if (!IsAdmin()) return LoginPage();

            var list = types.GetAll();
            return View(list);
        }

       
        [HttpGet]
        public IActionResult GetEvents()
        {
            if (!IsAdmin() && !IsUser()) return Unauthorized();

            return Json(events.FetchEvents());
        }

        [HttpGet]
        public IActionResult GetEventTypes()
        {
            if (!IsAdmin() && !IsUser()) return Unauthorized();

            return Json(events.FetchEventTypes());
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddEvent([FromBody] AddEventRequest request)
        {
            if (!IsAdmin())
            {
                return Json(new { message = "Please login as Admin." });
            }

            if (string.IsNullOrWhiteSpace(request.Title) || request.TypeId <= 0)
            {
                return Json(new { message = "Please enter valid event details." });
            }

            DateTime date;
            bool validDate = DateTime.TryParseExact(request.Date, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

            if (!validDate)
            {
                return Json(new { message = "Please select a valid event date." });
            }

            bool saved = events.AddEvent(request.Title.Trim(), date, request.TypeId);

            if (saved)
            {
                return Json(new { message = "OK" });
            }

            return Json(new { message = "Event not added." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEvent(int id)
        {
            if (!IsAdmin()) return LoginPage();

            events.DeleteEvent(id);
            return RedirectToAction("EventList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddType(string? name, string? color)
        {
            if (!IsAdmin()) return LoginPage();

            name = (name ?? "").Trim();
            color = (color ?? "").Trim();

           
            bool validColor = Regex.IsMatch(color, "^#[0-9a-fA-F]{6}$");

            if (name.Length == 0 || name.Length > 50 || !validColor)
            {
                TempData["Message"] = "Please enter a name and choose a color.";
            }
            else if (!types.Add(name, color))
            {
                TempData["Message"] = "This event type already exists.";
            }

            return RedirectToAction("AddMasterEvent");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteType(int id)
        {
            if (!IsAdmin()) return LoginPage();

            if (!types.Delete(id))
            {
                TempData["Message"] = "This type is used by one or more events, so it cannot be deleted.";
            }

            return RedirectToAction("AddMasterEvent");
        }
    }
}
