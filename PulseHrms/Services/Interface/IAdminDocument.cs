using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface IAdminDocument
    {
        bool UploadAdminDocument(AdminDocument d);

        List<string> GetEmployeeEmails();

        List<AdminDocument> GetAdminDocuments();

        AdminDocument GetAdminDocumentById(int id);

        bool DeleteAdminDocument(int id);

        List<AdminDocument> GetReceivedDocuments(int userId);
    }
}
