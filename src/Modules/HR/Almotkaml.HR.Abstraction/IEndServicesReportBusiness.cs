using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IEndServicesReportBusiness
    {
       void   Refresh(EndServicesReportModel model);
        EndServicesReportModel Index(EndServicesReportModel model);
        EndServicesReportModel Prepare();
        bool View(EndServicesReportModel model);
        bool View2(EndServicesReportModel model);
        bool View3(EndServicesReportModel model);
    }
}