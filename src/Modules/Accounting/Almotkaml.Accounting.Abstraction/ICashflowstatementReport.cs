using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface ICashflowstatementReport
    {
        CashflowstatementModel Prepare();
        bool View(CashflowstatementReportModel model);
        bool AddRow(CashflowstatementModel model);
        bool Save(CashflowstatementModel model);
        CashflowstatementModel Find(long id);



    }
}