using Almotkaml.Accounting.Domain.EntryDetailFactory;
using System;


namespace Almotkaml.Accounting.Domain
{
    public class EntryDetail
    {
        internal EntryDetail() { }

        public static IEntryHolder New() => new EntryDetailBuilder();

        public long EntryDetailId { get; private set; }
        public decimal Debt { get; internal set; }
        public decimal Credit { get; internal set; }
        public string DocumentNumber { get; internal set; }
        public string Notes { get; internal set; }
        public int AccountingManualId { get; internal set; }
        public AccountingManual AccountingManual { get; internal set; }
        public long? BondNumber { get; internal set; }// ÑÞã ÇáÕß
        public long EntryId { get; internal set; }
        public Entry Entry { get; internal set; }
        public string CostCenterName { get; internal set; }
        public int? CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }
        public string GetCostCenterName() => CostCenterId != null ? CostCenter?.Name : CostCenterName;
        public EntryDetailModifier Modify()
        {
            if (Entry?.IsDeported ?? false)
                throw new Exception("cannot modify deported entry");

            return new EntryDetailModifier(this);
        }

        public AccountStatement GetStatement()
        {
            return new AccountStatement()
            {
                Value = Debt > 0 ? Debt : Credit,
                TotalDebt = Debt > 0 ? Debt : 0,
                TotalCredit = Credit > 0 ? Math.Abs(Credit) : 0,
                AccountingManualName = AccountingManual?.Name,
                AccountingManualNumber = AccountingManual?.Number,
                Number = Entry?.Number ?? 0,
                BondNumber = BondNumber?.ToString(),
                CostCenterName = CostCenter?.Name,
                Date = Entry?.Date ?? default(DateTime),
                Description = Entry?.Statement,
                DocumentNumber = Entry?.Number.ToString(),
                Notes = Notes,
                ExchangeRate = 1,
               // RelatedAccountName = Entry?.CreditAccount?.Name,
                //RelatedAccountNumber = Entry?.CreditAccount?.Number
            };
        }
    }
}