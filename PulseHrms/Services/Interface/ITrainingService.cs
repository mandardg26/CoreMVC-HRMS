using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface ITrainingService
    {
        List<TrainingModel> FetchAll();
        bool Save(TrainingModel t, string user);
        bool Delete(int id);
        List<LookupItem> Lookup(string proc);
    }
}
