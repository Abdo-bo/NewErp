using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IClipboardBankingReportBusiness
    {
        ClipboardBankingReportModel Prepare();
        ClipboardBankingReportModel AbstractClipboardBanking(ClipboardBankingReportModel model);
        bool View(ClipboardBankingReportModel model);
        void Refresh(ClipboardBankingReportModel model);
    }
}