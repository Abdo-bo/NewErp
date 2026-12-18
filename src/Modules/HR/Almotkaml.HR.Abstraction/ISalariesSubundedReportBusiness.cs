using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface ISalariesSubundedReportBusiness
    {
         SalariesSubundedReportModel Prepare();
        void Refresh(SalariesSubundedReportModel model);
        bool View(SalariesSubundedReportModel model);
    }
}