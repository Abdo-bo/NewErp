using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IIncomeStatementReport
    {
        IncomeStatementModel Prepare();
        bool View(IncomeStatementModel model);
    }
}