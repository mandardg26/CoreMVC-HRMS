using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface IEmployeeTicketService
    {
        List<EmployeeTicketModel> FetchMine(int userId);
        List<TicketHistoryModel> History(int userId);
        List<TicketAttachmentModel> Attachments(int userId);
        void Raise(TicketModel t, int userId, string fileName, string filePath);
        void ChangeStatus(int ticketId, int userId, string command);
        void Resolve(int ticketId, int userId, string solution, string notes);
    }
}
