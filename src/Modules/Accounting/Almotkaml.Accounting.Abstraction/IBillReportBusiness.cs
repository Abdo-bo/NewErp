using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IBillReportBusiness
    {
        BillReportModel Prepare();
        bool View(BillReportModel model);
        BillReportModel Report(BillReportModel model);
    }
}