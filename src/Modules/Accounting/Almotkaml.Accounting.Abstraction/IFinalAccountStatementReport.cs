using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IFinalAccountStatementReport
    {
        FinalAccountReportModel Prepare();  
        bool View(FinalAccountReportModel model);

    }
}