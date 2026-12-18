using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IBalanceSheetReport
    {
        BalanceSheetModel Prepare();
        bool View(BalanceSheetModel model);
    }
}