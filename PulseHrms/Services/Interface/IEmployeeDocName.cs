using PulseHrms.Models;

namespace PulseHrms.Services.Interface
{
    public interface IEmployeeDocName
    {
        bool AddEmployeeDocName(EmployeeDocName e);

        List<EmployeeDocName> GetEmployeeDocNames();

        EmployeeDocName GetEmployeeDocNameById(int Id);

        bool UpdateEmployeeDocName(EmployeeDocName e);

        bool DeleteEmployeeDocName(int Id);


    }
}


