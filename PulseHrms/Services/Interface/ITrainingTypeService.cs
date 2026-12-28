using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface ITrainingTypeService
    {
        List<TrainingTypeModel> FetchAll();
        bool Save(TrainingTypeModel t);
        bool Delete(int id);
    }
}
