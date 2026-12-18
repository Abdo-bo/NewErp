using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IEarnsAndLossesReport
    {
        EarnsAndLossesReportModel Prepare();
        bool View(EarnsAndLossesReportModel model);
        bool ViewGov(EarnsAndLossesReportModel model);
    }
}