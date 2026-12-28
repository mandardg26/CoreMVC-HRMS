using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface ITrainerService
    {
        List<TrainerModel> FetchAll();
        bool Save(TrainerModel t);
        bool Update(TrainerModel t);
        bool Delete(int id);
    }
}
