using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IEmployeeCardReportBusiness
    {
        EmployeeCardReportModel Prepare();
        void Refresh(EmployeeCardReportModel model);
        bool View(EmployeeCardReportModel model);
    }
}