using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface ITicketService
    {
        List<TicketModel> FetchAll();
        List<TicketOption> Options(string proc);
        List<TicketReplyModel> Replies(int ticketId);
        void AddTicket(TicketModel t, int userId);
        bool AddCategory(string name);
        void AddReply(int ticketId, string message, int userId);
    }
}
