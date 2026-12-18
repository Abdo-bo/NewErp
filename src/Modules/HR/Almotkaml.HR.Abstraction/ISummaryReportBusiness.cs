using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface ISummaryReportBusiness

    {
        SummaryReportModel Prepare();
        bool View(SummaryReportModel model);
        void Refresh(SummaryReportModel model);
    }
}