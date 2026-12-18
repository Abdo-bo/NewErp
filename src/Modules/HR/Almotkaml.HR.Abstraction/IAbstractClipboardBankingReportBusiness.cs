using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IAbstractClipboardBankingReportBusiness
    {
        AbstractClipboardBankingReportModel Prepare();
        bool View(AbstractClipboardBankingReportModel model);
        void Refresh(AbstractClipboardBankingReportModel model);
    }
}