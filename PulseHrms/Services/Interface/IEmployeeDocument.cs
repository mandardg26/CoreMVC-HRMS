using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface IEmployeeDocument
    {
        void UploadEmployeeDocument(EmployeeDocument d);

        List<EmployeeDocument> GetEmployeeDocuments(int UserId);

        EmployeeDocument GetEmployeeDocumentById(int id, int userId);


        void DeleteEmployeeDocument(int id, int userId);
    }
}
