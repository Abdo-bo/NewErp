using Almotkaml.Accounting.Domain.GovernmentCustodyDetailFactory;
using System;

namespace Almotkaml.Accounting.Domain
{
    public class GovernmentCustodyDetail : IAccountable, IReconcilable
    {
        public static IGovernmentCustodyHolder New() => new GovernmentCustodyDetailBuilder();
        internal GovernmentCustodyDetail() { }
        public long GovernmentCustodyDetailId { get; private set; }
        public long GovernmentCustodyId { get; internal set; }
        public GovernmentCustody GovernmentCustody { get; internal set; }
        public int DebtAccountId { get; internal set; }
        public AccountingManual DebtAccount { get; internal set; }
        public int? AuthorizationId { get; internal set; }
        public Authorization Authorization { get; internal set; }
        public string BondNumber { get; private set; }
        public decimal Value { get; internal set; }
        decimal IReconcilable.VirtualValue => Value;
        public string Note { get; internal set; }
        public bool IsReconciled { get; internal set; }
        DateTime IReconcilable.Date => GovernmentCustody?.Date ?? DateTime.MinValue;
        public string Receiver => GovernmentCustody?.Receiver;
        public string Statement => Note ?? GovernmentCustody?.Statement;
        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;
        public void UpdateBondNumber(string bondNumber) => BondNumber = bondNumber;
        long IReconcilable.Id => GovernmentCustodyDetailId;
        BondType IReconcilable.Type => BondType.GovernmentCustodyDetail;
        //add by ali alherbade 27-07-2019
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        public GovernmentCustodyDetailModifier Modify()
        {
            if (GovernmentCustody?.IsClosed ?? false)
                throw new Exception("cannot modify closed document");

            return new GovernmentCustodyDetailModifier(this);
        }

        public AccountStatement GetStatement()
        {
            return new AccountStatement()
            {
                Value = Value,
                TotalDebt = Value > 0 ? Value : 0,
                TotalCredit = Value > 0 ? 0 : Math.Abs(Value),
                AccountingManualName = DebtAccount?.Name,
                AccountingManualNumber = DebtAccount?.Number,
                Number = GovernmentCustody?.Number ?? 0,
                AuthorizationNumber = Authorization?.Number,
                BondNumber = GovernmentCustody?.BondNumber?.ToString(),
                CostCenterName = GovernmentCustody?.CostCenter?.Name,
                Date = GovernmentCustody?.Date ?? default(DateTime),
                Description = Note,
                DocumentNumber = GovernmentCustody?.Number.ToString(),
                Notes = Note,
                ExchangeRate = 1,
                RelatedAccountName = GovernmentCustody?.CreditAccount?.Name,
                RelatedAccountNumber = GovernmentCustody?.CreditAccount?.Number
            };
        }
    }
}