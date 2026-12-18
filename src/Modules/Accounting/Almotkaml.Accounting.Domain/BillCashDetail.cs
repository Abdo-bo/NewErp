using Almotkaml.Accounting.Domain.BillCashDetailFactory;
using System;

namespace Almotkaml.Accounting.Domain
{
    public class BillCashDetail : IAccountable, IReconcilable
    {
        internal BillCashDetail()
        {

        }
        public static IBillCashHolder New() => new BillCashDetailBuilder();

        public BillCashDetailModifier Modify()
        {
            if (BillCash?.IsClosed ?? false)
                throw new Exception("cannot modify closed document");

            return new BillCashDetailModifier(this);
        }
        public long BillCashDetailId { get; internal set; }
        public long BillCashId { get; internal set; }
        public BillCash BillCash { get; internal set; }
        public AccountingManual FromAccountingManual { get; internal set; }
        public int FromAccountingManualId { get; internal set; }
        public int CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }
        public string BondNumber { get; private set; }
        public decimal Value { get; internal set; }
        decimal IReconcilable.VirtualValue => Value;
        public decimal ExchangeRate { get; internal set; }
        public string AuthorizationNumber { get; internal set; }
        public string Notes { get; internal set; }
        public string DocumentNumber { get; internal set; }
        public decimal Deduction { get; set; }
        public decimal Net() => Value * ExchangeRate;
        public bool IsReconciled { get; internal set; }
        DateTime IReconcilable.Date => BillCash?.Date ?? DateTime.MinValue;
        public string Receiver => BillCash?.Receiver;
        public string Statement => Notes ?? BillCash?.Statement;
        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;
        public void UpdateBondNumber(string bondNumber) => BondNumber = bondNumber;
        long IReconcilable.Id => BillCashDetailId;
        BondType IReconcilable.Type => BondType.BillCashDetail;

        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        public AccountStatement GetStatement() => new AccountStatement()
        {
            TotalDebt = Net(),
            Number = BillCash.Number,
            Date = BillCash.Date,
            AccountingManualName = FromAccountingManual?.Name,
            AccountingManualNumber = FromAccountingManual?.Number,
            Description = BillCash.EntryStatement,
            AuthorizationNumber = AuthorizationNumber,
            CostCenterName = CostCenter?.Name,
            DocumentNumber = DocumentNumber,
            Notes = Notes,
            Value = Value,
            ExchangeRate = ExchangeRate,
        };
    }
}