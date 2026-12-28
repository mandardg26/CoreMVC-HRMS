using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface IEventService
    {
        List<EventItem> FetchEvents();
        List<EventTypeItem> FetchEventTypes();
        bool AddEvent(string title, DateTime eventDate, int eventTypeId);
        List<EventListRow> FetchEventList();
        void DeleteEvent(int id);
    }
}
