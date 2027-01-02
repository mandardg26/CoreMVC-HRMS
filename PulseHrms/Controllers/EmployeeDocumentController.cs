using Microsoft.AspNetCore.Mvc;
using PulseHrms.Models;
using PulseHrms.Services.Interface;
using Microsoft.AspNetCore.Hosting;

namespace PulseHrms.Controllers
{
    public class EmployeeDocumentController : Controller
    {
        IEmployeeDocument sr;
        IEmployeeDocName ds;

        IAdminDocument ad;

        IWebHostEnvironment environment;

        public EmployeeDocumentController(IEmployeeDocument service, IEmployeeDocName docService, IAdminDocument adminService, IWebHostEnvironment env)
        {
            sr = service;
            ds = docService;
            environment = env;
            ad = adminService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Usession") == null ||
                HttpContext.Session.GetString("Admin") != null || 
                HttpContext.Session.GetString("Manager") != null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            ViewBag.Email = HttpContext.Session.GetString("Usession");
            ViewBag.DocNames = ds.GetEmployeeDocNames();
            return View();

        }


        [HttpPost]
        public IActionResult UploadEmployeeDocument(List<string>DocNames, List<IFormFile> Files)
        {
            if (HttpContext.Session.GetString("Usession") == null ||
                HttpContext.Session.GetString("Admin") != null ||
                HttpContext.Session.GetString("Manager") != null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int userId)
                || userId <= 0)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (Files == null || DocNames == null ||
                Files.Count == 0 || Files.Count != DocNames.Count)
            {
                return BadRequest("Invalid document details");
            }

            var ValidNames = ds.GetEmployeeDocNames();

            for (int i = 0; i < Files.Count; i++)
            {
                if (!ValidNames.Any(d => d.DocName == DocNames[i]))
                {
                    return BadRequest("Document name not found");
                }

                if (Files[i].Length == 0)
                {
                    return BadRequest("File is empty");
                }

                if (Files[i].Length > 5 * 1024 * 1024)
                {
                    return BadRequest("File size exceeds 5 MB");
                }

                if (Path.GetExtension(Files[i].FileName).ToLower() != ".pdf")
                {
                    return BadRequest("Invalid file extension");
                }

                using (var reader = new BinaryReader(Files[i].OpenReadStream()))
                {
                    if (System.Text.Encoding.ASCII.GetString(reader.ReadBytes(5)) != "%PDF-")
                    {
                        return BadRequest("Invalid PDF file");
                    }
                }
            }

            string folder = Path.Combine(environment.ContentRootPath,
            "App_Data", "EmployeeDocuments");

            int saved = 0;

            try
            {
                Directory.CreateDirectory(folder);

                for (int i = 0; i < Files.Count; i++)
                {
                    string fileName = Guid.NewGuid().ToString() + ".pdf";

                    string path = Path.Combine(folder, fileName);

                    using (FileStream stream = new FileStream(path, FileMode.CreateNew))
                    {
                        Files[i].CopyTo(stream);
                    }

                    EmployeeDocument d = new EmployeeDocument()
                    {
                        FileName = DocNames[i],
                        FilePath = "App_Data/EmployeeDocuments/" + fileName,
                        UserId = userId
                    };

                    sr.UploadEmployeeDocument(d);

                    saved++;
                }
            }
            catch (Exception ex) when (ex is IOException ||
                                       ex is UnauthorizedAccessException ||
                                       ex is System.Data.SqlClient.SqlException)
            {
                return StatusCode(500,
                    $"Upload stopped after {saved} confirmed documents. Check storage and database before retrying.");
            }

            TempData["Success"] = "Documents uploaded successfully";


            return RedirectToAction("EmployeeDocumentList");

        }


        public IActionResult EmployeeDocumentList()
        {
            if (HttpContext.Session.GetString("Usession") == null ||
                HttpContext.Session.GetString("Admin") != null ||
                HttpContext.Session.GetString("Manager") != null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int UserId) ||
                 UserId <= 0)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            List<EmployeeDocument> list = sr.GetEmployeeDocuments(UserId);

            return View (list);
        }

        [HttpGet]
        public IActionResult ViewEmployeeDocument(int id)
        {
            if (HttpContext.Session.GetString("Usession") == null ||
                HttpContext.Session.GetString("Admin") != null ||
                HttpContext.Session.GetString("Manager") != null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (!int.TryParse(HttpContext.Session.GetString("UserId"),
                out int userId) || userId <= 0)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            EmployeeDocument d = sr.GetEmployeeDocumentById(id, userId);

            if (d == null)
            {
                return NotFound("Document not found");
            }

            string path = Path.Combine(environment.ContentRootPath,
                "App_Data", "EmployeeDocuments",
                Path.GetFileName(d.FilePath));

            if (!System.IO.File.Exists(path))
            {
                return NotFound("Invalid file name");
            }

            return PhysicalFile(path, "application/pdf");
        }

        [HttpGet]

        public IActionResult DownloadEmployeeDocument(int id)
        {
            if (HttpContext.Session.GetString("Usession") == null ||
                HttpContext.Session.GetString("Admin") != null ||
                 HttpContext.Session.GetString("Manager") != null)
            {
                return RedirectToAction("AuthLogin", "Login");
            }

            if(!int.TryParse(HttpContext.Session.GetString("UserId"), out int userId)|| userId <= 0)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            EmployeeDocument d = sr.GetEmployeeDocumentById(id, userId);

            if(d == null)
            {
                return NotFound("Document Not found");
            }

            string path = Path.Combine(environment.ContentRootPath, "App_Data", "EmployeeDocuments", Path.GetFileName(d.FilePath));

            if (!System.IO.File.Exists(path))
            {
                return NotFound("Invalid file name");
            }

            return PhysicalFile(path, "application/pdf", d.FileName + ".pdf");
        }


        [HttpPost]
   
        public IActionResult DeleteEmployeeDocument(int id)
        {
            if (HttpContext.Session.GetString("Usession") == null ||
                HttpContext.Session.GetString("Admin") != null ||
                HttpContext.Session.GetString("Manager") != null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (!int.TryParse(HttpContext.Session.GetString("UserId"),
                out int userId) || userId <= 0)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            EmployeeDocument d = sr.GetEmployeeDocumentById(id, userId);

            if (d == null)
            {
                return NotFound();
            }

            string path = Path.Combine(environment.ContentRootPath,
                "App_Data", "EmployeeDocuments",
                Path.GetFileName(d.FilePath));

            sr.DeleteEmployeeDocument(id, userId);

            try
            {
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }
            catch (IOException)
            {
                return StatusCode(500, "Record deleted, but PDF could not be removed.");
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(500, "Record deleted, but PDF could not be removed.");
            }

            TempData["Success"] = "Document deleted successfully";

            return RedirectToAction("EmployeeDocumentList");
        }

        [HttpGet]
        public IActionResult ReceivedDocumentList()
        {
            if (HttpContext.Session.GetString("Usession") == null ||
        HttpContext.Session.GetString("Admin") != null ||
        HttpContext.Session.GetString("Manager") != null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (!int.TryParse(HttpContext.Session.GetString("UserId"),
                out int userId) || userId <= 0)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }


            List<AdminDocument> list = ad.GetReceivedDocuments(userId);

            return View(list);
        }


        [HttpGet]
        public IActionResult ViewReceivedDocument(int id)
        {
            if(HttpContext.Session.GetString("Usession") == null ||
                HttpContext.Session.GetString("Admin") != null ||
                HttpContext.Session.GetString("Manager") != null )
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if(!int.TryParse(HttpContext.Session.GetString("UserId"), out int userId) || userId <= 0)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            var d = ad.GetReceivedDocuments(userId).FirstOrDefault(x=> x.AdminDocId == id);

            if(d == null)
            {

                return NotFound("Document not found");
            }

            string fileName = Path.GetFileName(d.DocFile);

            string path = Path.Combine(environment.ContentRootPath, "App_Data", "AdminDocuments", fileName);

            if(!System.IO.File.Exists(path))
            {
                return NotFound("PDF file not found");
            }

            return PhysicalFile(path, "application/pdf");
        }

        [HttpGet]

        public IActionResult DownloadReceivedDocument(int id)
        {
            if (HttpContext.Session.GetString("Usession") == null ||
                HttpContext.Session.GetString("Admin") != null ||
                HttpContext.Session.GetString("Manager") != null)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int userId) || userId <= 0)
            {
                return RedirectToAction("AuthLogin", "Auth");
            }

            var d = ad.GetReceivedDocuments(userId).FirstOrDefault(x => x.AdminDocId == id);

            if (d == null)
            {

                return NotFound("Document not found");
            }

            string fileName = Path.GetFileName(d.DocFile);

            string path = Path.Combine(environment.ContentRootPath, "App_Data", "AdminDocuments", fileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound("PDF file not found");
            }

            return PhysicalFile(path, "application/pdf", d.DocName + ".pdf");
        }
    }
}
