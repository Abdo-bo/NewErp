using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IAccountingLevelRepository : IRepository<AccountingLevel>
    {
        AccountingLevel GetFirstLevel();
        AccountingLevel GetSecondLevel();
        AccountingLevel GetLastLevel();
        AccountingLevel GetChildLevelFromManual(int accountingManualId);
        bool NumberIsInRange(string number, AccountingLevel level);
        bool NameOrDigitsExisted(string name, short digits);
        bool NameOrDigitsExisted(string name, short digits, short idToExcept);
    }
}