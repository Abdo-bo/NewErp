using System;

namespace Almotkaml.Accounting.Domain.PastSuspendedBondFactory
{
    public class PastSuspendedBondBuilder : IBankAccountHolder, IBondNumberHolder, IValueHolder, IDateHolder, INoteHolder
        , IBuild
    {
        internal PastSuspendedBondBuilder() { }

        private PastSuspendedBond PastSuspendedBond { get; } = new PastSuspendedBond();

        public IBondNumberHolder WithBankAccountId(int bankAccountId)
        {
            Check.MoreThanZero(bankAccountId, nameof(bankAccountId));
            PastSuspendedBond.BankAccountId = bankAccountId;
            return this;
        }

        public IBondNumberHolder WithBankAccount(AccountingManual bankAccount)
        {
            Check.NotNull(bankAccount, nameof(bankAccount));
            PastSuspendedBond.BankAccount = bankAccount;
            PastSuspendedBond.BankAccountId = bankAccount.AccountingManualId;
            return this;
        }

        public IValueHolder WithBondNumber(string bondNumber)
        {
            Check.NotEmpty(bondNumber, nameof(bondNumber));
            PastSuspendedBond.BondNumber = bondNumber;
            return this;
        }

        public IDateHolder WithValue(decimal value)
        {
            if(value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot be zero");

            PastSuspendedBond.Value = value;
            return this;
        }

        public INoteHolder OnDate(DateTime date)
        {
            Check.IsValidDate(date, nameof(date));
            PastSuspendedBond.Date = date;
            return this;
        }

        public IBuild WithNote(string note)
        {
            PastSuspendedBond.Note = note;
            return this;
        }

        public PastSuspendedBond Build() => PastSuspendedBond;
    }
}