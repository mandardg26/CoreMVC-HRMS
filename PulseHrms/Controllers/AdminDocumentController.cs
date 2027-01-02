using Microsoft.AspNetCore.Mvc;
using PulseHrms.Services.Interface;
using PulseHrms.Models;

namespace PulseHrms.Controllers
{
    public class AdminDocumentController : Controller
    {
        IAdminDocument sr;
        IAdminDocName ds;


        IWebHostEnvironment env;

        public AdminDocumentController(IAdminDocument service,IAdminDocName docService,IWebHostEnvironment environment)
        {
            sr = service;
            ds = docService;
            env = environment;
        }
        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            ViewBag.Emails = sr.GetEmployeeEmails();
            ViewBag.DocNames = ds.GetAdminDocNames();
            
            return View();
        }

        [HttpPost]
        public IActionResult UploadAdminDocument(string Email, List<string>DocNames, List<IFormFile> Files)
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if(!sr.GetEmployeeEmails().Contains(Email) || Files == null ||DocNames == null || Files.Count == 0 ||Files.Count != DocNames.Count)
            {
                return BadRequest("Invalid document details");
            }

            var ValidNames = ds.GetAdminDocNames();
            for(int i = 0; i < Files.Count; i++)
            {
                if (!ValidNames.Any(d => d.DocName == DocNames[i]) ||
                    Files[i].Length == 0 ||
                   Files[i].Length > 5 * 1024 * 1024 ||
                    Path.GetExtension(Files[i].FileName).ToLower() != ".pdf")
                {
                    return BadRequest("Select a valid PDF and document name");
                }

                using (var reader = new BinaryReader(Files[i].OpenReadStream()))
                {
                    if(System.Text.Encoding.ASCII.GetString(reader.ReadBytes(5)) != "%PDF-")
                    {

                        return BadRequest("Invalid PDF file.");
                    }
                }
            }

            string folder = Path.Combine(env.ContentRootPath, "App_Data", "AdminDocuments");
            Directory.CreateDirectory(folder);

            for(int i = 0; i < Files.Count; i++)
            {
                string fileName = Guid.NewGuid().ToString() + ".pdf";
                string path = Path.Combine(folder, fileName);

                using(FileStream stream = new FileStream(path, FileMode.CreateNew))
                {
                    Files[i].CopyTo(stream);
                }

                AdminDocument d = new AdminDocument()
                {
                    Email = Email,
                    DocName = DocNames[i],
                    DocFile = "App_Data/AdminDocuments/" + fileName,
                };

                bool result = sr.UploadAdminDocument(d);
                if (!result)
                {
                    System.IO.File.Delete(path);
                    return BadRequest("Document could not be saved");
                }

                
            }
            TempData["Success"] = "Document added successfully";
            return RedirectToAction("AdminDocumentList");
        }


        public IActionResult AdminDocumentList()
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            List<AdminDocument> list = sr.GetAdminDocuments();
            return View(list);
        }

        public IActionResult ViewAdminDocument(int id)
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            var d = sr.GetAdminDocumentById(id);
            if(d == null)
            {
                return NotFound("Document not found");
            }

            string fileName = Path.GetFileName(d.DocFile);
            if(!Guid.TryParse(Path.GetFileNameWithoutExtension(fileName),out _) || Path.GetExtension(fileName).ToLower() != ".pdf")
            {
                return BadRequest("Invalid file name");
            }

            string path = Path.Combine(env.ContentRootPath, "App_Data", "AdminDocuments", fileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound("File not Found");
            }

            return PhysicalFile(path, "application/pdf");
        }

        public IActionResult DownloadAdminDocument(int id)
        {
            if(HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            var d = sr.GetAdminDocumentById(id);
            if(d == null)
            {
                return NotFound("Document not found");
            }

            string fileName = Path.GetFileName(d.DocFile);

            if(!Guid.TryParse(Path.GetFileNameWithoutExtension(fileName),out _) || Path.GetExtension(fileName).ToLower() != ".pdf")
            {
                return BadRequest("Invalid file name");
            }

            string path = Path.Combine(env.ContentRootPath, "App_Data", "AdminDocuments", fileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound("File not found");
            }

            return PhysicalFile(path, "application/pdf", fileName);
        }

        [HttpPost]
        public IActionResult DeleteAdminDocument(int id)
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            var d = sr.GetAdminDocumentById(id);

            if(d == null)
            {
                return NotFound("Document not found");
            }

            string fileName = Path.GetFileName(d.DocFile);

            if (!Guid.TryParse(Path.GetFileNameWithoutExtension(fileName), out _) ||
                Path.GetExtension(fileName).ToLower() != ".pdf")
            {
                return BadRequest("Invalid file Name");
            }

            string path = Path.Combine(env.ContentRootPath, "App_Data", "AdminDocuments", fileName);
            bool result = sr.DeleteAdminDocument(id);

            if (!result)
            {
                return BadRequest("Document could not be deleted");
            }
            try
            {
                if(System.IO.File.Exists(path) && !sr.GetAdminDocuments().Any(x=>string.Equals(Path.GetFileName(x.DocFile),fileName,StringComparison.OrdinalIgnoreCase)))
                {
                    System.IO.File.Delete(path);
                }
                TempData["Success"] = "Document deleted successfully";
            }

            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                TempData["Error"] = "Record deleted, but PDF could not be removed";
            }
            return RedirectToAction("AdminDocumentList");
        }
        
    }
}
