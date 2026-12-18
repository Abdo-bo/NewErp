using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface ITrialBalanceReport
    {
        TrialBalanceReportModel Prepare();
        void Refresh(TrialBalanceReportModel model);
        bool View(TrialBalanceReportModel model);
        TrialBalanceReportModel Report(TrialBalanceReportModel model);
    }
}