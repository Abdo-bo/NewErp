using System;

namespace Almotkaml.Accounting.Domain.AccountingManualFactory
{
    public class AccountingManualModifier
    {
        internal AccountingManualModifier(AccountingManual accountingManual)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            AccountingManual = accountingManual;
        }

        private AccountingManual AccountingManual { get; }

        public AccountingManualModifier Name(string name)
        {
            Check.NotEmpty(name, nameof(name));
            AccountingManual.Name = name;

            return this;
        }

        public AccountingManualModifier Number(string number)
        {
            Check.NotEmpty(number, nameof(number));

            long num;
            if (!long.TryParse(number, out num))
                throw new ArgumentException("number must be convertable to long", nameof(number));

            AccountingManual.Number = number;
            return this;
        }

        public AccountingManualModifier Level(AccountingLevel level)
        {
            Check.NotNull(level, nameof(level));
            AccountingManual.Level = level;
            AccountingManual.AccountingLevelId = level.AccountingLevelId;

            return this;
        }
        public AccountingManualModifier Level(short levelId)
        {
            Check.MoreThanZero(levelId, nameof(levelId));
            AccountingManual.AccountingLevelId = levelId;

            return this;
        }

        public AccountingManualModifier Parent(int? parentId)
        {
            if (parentId.GetValueOrDefault() == 0)
            {
                AccountingManual.Parent = null;
                AccountingManual.ParentId = null;
                return this;
            }

            if (AccountingManual.ParentId != parentId)
            {
                AccountingManual.Parent = null;
                AccountingManual.ParentId = parentId;
            }

            return this;
        }

        public AccountingManualModifier Parent(AccountingManual parent)
        {
            if (parent == null)
            {
                AccountingManual.Parent = null;
                AccountingManual.ParentId = null;
                return this;
            }

            AccountingManual.Parent = parent;
            AccountingManual.ParentId = parent.AccountingManualId;

            return this;
        }

        public AccountingManualModifier Balance(decimal balance)
        {
            Check.ZeroOrMore(balance, nameof(balance));
            AccountingManual.Balance = balance;
            return this;
        }

        public AccountingManualModifier OldNumber(string oldNumber)
        {
            long num;
            if (!string.IsNullOrWhiteSpace(oldNumber) && !long.TryParse(oldNumber, out num))
                throw new ArgumentException("number must be convertable to long", nameof(oldNumber));

            AccountingManual.OldNumber = oldNumber;
            return this;
        }

        public AccountingManualModifier Year(int year, Permission permission)
        {
            if (!permission.AccountingManual_EditYear)
                return this;

            Check.MoreThanZero(year, nameof(year));
            if (year.ToString().Length != 4)
                throw new ArgumentOutOfRangeException(nameof(year));

            AccountingManual.Year = year;

            return this;
        }

        public AccountingManualModifier DebtOrCredit(AccountingType debtOrCredit)
        {
            AccountingManual.DebtOrCredit = debtOrCredit;
            return this;
        }

        public AccountingManual Confirm()
        {
            return AccountingManual;
        }
    }
}