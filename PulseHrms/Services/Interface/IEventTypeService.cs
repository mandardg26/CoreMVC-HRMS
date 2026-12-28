using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface IEventTypeService
    {
        List<EventTypeRow> GetAll();
        bool Add(string name, string color);
        bool Delete(int id);
    }
}
