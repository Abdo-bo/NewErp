using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IReceiptReportBusiness
    {
        ReceiptReportModel Prepare();
        bool View(ReceiptReportModel model);
        ReceiptReportModel Report(ReceiptReportModel model);
    }
}