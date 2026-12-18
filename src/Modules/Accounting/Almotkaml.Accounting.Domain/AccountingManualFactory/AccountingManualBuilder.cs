using System;

namespace Almotkaml.Accounting.Domain.AccountingManualFactory
{
    public class AccountingManualBuilder : INameHolder, INumberHolder, ILevelHolder, IParentHolder,
        IDebtOrCreditHolder, IBalanceHolder, IOldNumberHolder, IYearHolder, IBuild
    {
        private AccountingManual AccountingManual { get; } = new AccountingManual();

        public INumberHolder WithName(string name)
        {
            Check.NotEmpty(name, nameof(name));
            AccountingManual.Name = name;

            return this;
        }

        public ILevelHolder WithNumber(string number)
        {
            Check.NotEmpty(number, nameof(number));

            long num;
            if (!long.TryParse(number, out num))
                throw new ArgumentException("number must be convertable to long", nameof(number));

            AccountingManual.Number = number;
            return this;
        }

        public IParentHolder OnLevelOf(AccountingLevel level)
        {
            Check.NotNull(level, nameof(level));
            AccountingManual.Level = level;
            AccountingManual.AccountingLevelId = level.AccountingLevelId;

            return this;
        }
        public IParentHolder OnLevelId(short levelId)
        {
            Check.MoreThanZero(levelId, nameof(levelId));
            AccountingManual.AccountingLevelId = levelId;

            return this;
        }


        public IBalanceHolder HaveNoParent() => this;
        public IBalanceHolder HaveAParentId(int? parentId)
        {
            if (parentId.GetValueOrDefault() == 0)
                return this;

            AccountingManual.ParentId = parentId;
            return this;
        }

        public IBalanceHolder HaveAParent(AccountingManual parent)
        {
            if (parent == null)
                return this;

            AccountingManual.Parent = parent;
            AccountingManual.ParentId = parent.AccountingManualId;

            return this;
        }

        public IOldNumberHolder WithNoBalance()
        {
            AccountingManual.Balance = 0;
            return this;
        }

        public IOldNumberHolder WithBalance(decimal balance)
        {
            Check.ZeroOrMore(balance, nameof(balance));
            AccountingManual.Balance = balance;
            return this;
        }


        public IYearHolder WithNoOldNumber()
        {
            AccountingManual.OldNumber = null;
            return this;
        }

        public IYearHolder WithOldNumber(string oldNumber)
        {
            long num;
            if (!string.IsNullOrWhiteSpace(oldNumber) && !long.TryParse(oldNumber, out num))
                throw new ArgumentException("number must be convertable to long", nameof(oldNumber));

            AccountingManual.OldNumber = oldNumber;
            return this;
        }

        public IDebtOrCreditHolder InYear(int year)
        {
            Check.MoreThanZero(year, nameof(year));
            if (year.ToString().Length != 4)
                throw new ArgumentOutOfRangeException(nameof(year));

            AccountingManual.Year = year;

            return this;
        }

        public IBuild DebtOrCredit(AccountingType debtOrCredit)
        {
            AccountingManual.DebtOrCredit = debtOrCredit;
            return this;
        }

        public AccountingManual Build() => AccountingManual;
    }
}