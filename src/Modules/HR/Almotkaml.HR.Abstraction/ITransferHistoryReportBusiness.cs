using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface ITransferHistoryReportBusiness
    {
        TransferHistoryReportModel Prepare();
        void Refresh(TransferHistoryReportModel model);
        bool View(TransferHistoryReportModel model);
    }
}