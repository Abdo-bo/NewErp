using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class AccountingLevelRepository : Repository<AccountingLevel>, IAccountingLevelRepository
    {
        private AccountingDbContext Context { get; }

        internal AccountingLevelRepository(AccountingDbContext context, UnitOfWork unitOfWork)
            : base(context)
        {
            Context = context;
        }

        public AccountingLevel GetFirstLevel() => Context.AccountingLevels.OrderBy(l => l.Digits).FirstOrDefault();
        public AccountingLevel GetSecondLevel()
        {
            var first = Context.AccountingLevels.OrderBy(l => l.Digits).First();

            return Context.AccountingLevels.OrderBy(l => l.Digits).First(l => l.Digits > first.Digits);
        }

        public AccountingLevel GetLastLevel() => Context.AccountingLevels.OrderByDescending(l => l.Digits).FirstOrDefault();

        // جلب كل حسابات الابناء
        public AccountingLevel GetChildLevelFromManual(int accountingManualId)
        {
            var level = Context.AccountingManuals
                .Include(a => a.Level)
                .FirstOrDefault(a => a.AccountingManualId == accountingManualId)?.Level;

            if (level == null)
                return null;

            return Context.AccountingLevels
                .OrderBy(l => l.Digits)
                .FirstOrDefault(l => l.Digits > level.Digits);
        }

        public bool NumberIsInRange(string number, AccountingLevel level)
        {
            if (Context.AccountingLevels
                .OrderByDescending(l => l.Digits)
                .Select(l => l.AccountingLevelId)
                .First() == level.AccountingLevelId)
                return number.Length >= level.Digits;

            return number.Length == level.Digits;
        }

        public bool NameOrDigitsExisted(string name, short digits) => Context.AccountingLevels
            .Any(l => l.Name == name || l.Digits == digits);

        public bool NameOrDigitsExisted(string name, short digits, short idToExcept) => Context.AccountingLevels
            .Any(l => (l.Name == name || l.Digits == digits) && l.AccountingLevelId != idToExcept);
    }
}