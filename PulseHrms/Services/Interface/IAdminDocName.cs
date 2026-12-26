using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface IAdminDocName
    {
        bool AddAdminDocName(AdminDocName d);

        List<AdminDocName> GetAdminDocNames();

        AdminDocName GetAdminDocNameById(int Id);

        bool UpdateAdminDocName(AdminDocName d);

        bool DeleteAdminDocName(int Id);
    }
}
