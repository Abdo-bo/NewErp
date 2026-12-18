using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class AccountingLevel
    {
        public static AccountingLevel New(string name, short digits)
        {
            Check.NotEmpty(name, nameof(name));
            Check.MoreThanZero(digits, nameof(digits));

            var accountingLevel = new AccountingLevel()
            {
                Name = name,
                Digits = digits
            };

            return accountingLevel;
        }

        private AccountingLevel()
        {
        }
        // ReSharper disable once UnusedAutoPropertyAccessor.Local
        public short AccountingLevelId { get; private set; }
        public string Name { get; private set; }
        public short Digits { get; private set; }
        public ICollection<AccountingManual> AccountingManuals { get; } = new HashSet<AccountingManual>();

        public void Modify(string name, short digits)
        {
            Check.NotEmpty(name, nameof(name));
            Check.MoreThanZero(digits, nameof(digits));

            Name = name;
            Digits = digits;
        }
    }
}