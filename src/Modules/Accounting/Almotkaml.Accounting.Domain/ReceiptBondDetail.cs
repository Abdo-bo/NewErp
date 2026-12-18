using Almotkaml.Accounting.Domain.ReceiptBondDetailFactory;
using System;

namespace Almotkaml.Accounting.Domain
{
    public class ReceiptBondDetail : IReconcilable
    {
        internal ReceiptBondDetail()
        {

        }
        public static IReceiptBondHolder New() => new ReceiptBondDetailBuilder();

        public ReceiptBondDetailModifier Modify()
        {
            if (ReceiptBond?.IsClosed ?? false)
                throw new Exception("cannot modify closed document");

            return new ReceiptBondDetailModifier(this);
        }
        public long ReceiptBondDetailId { get; internal set; }
        public long ReceiptBondId { get; internal set; }
        public ReceiptBond ReceiptBond { get; internal set; }
        public AccountingManual ToAccountingManual { get; internal set; }
        public int ToAccountingManualId { get; internal set; }
        public int CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }
        public string BondNumber { get; private set; }
        public decimal Value { get; internal set; }
        decimal IReconcilable.VirtualValue => Value;
        public decimal ExchangeRate { get; internal set; }
        public string AuthorizationNumber { get; internal set; }
        public string Notes { get; internal set; }
        public string DocumentNumber { get; internal set; }
        public decimal Net() => Value * ExchangeRate;
        public bool IsReconciled { get; internal set; }
        DateTime IReconcilable.Date => ReceiptBond?.Date ?? DateTime.MinValue;
        public string Receiver => ReceiptBond?.Receiver;
        public string Statement => Notes ?? ReceiptBond?.Statement;
        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;
        public void UpdateBondNumber(string bondNumber) => BondNumber = bondNumber;

        long IReconcilable.Id => ReceiptBondDetailId;
        BondType IReconcilable.Type => BondType.ReceiptBondDetail;
        //add by ali alherbade 27-07-2019
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        public AccountStatement GetStatement() => new AccountStatement()
        {
            TotalCredit = Net(),
            Number = ReceiptBond.Number,
            Date = ReceiptBond.Date,
            AccountingManualName = ToAccountingManual?.Name,
            AccountingManualNumber = ToAccountingManual?.Number.ToString(),
            BondNumber = ReceiptBond.BondNumber,
            Description = ReceiptBond.EntryStatement,
            AuthorizationNumber = AuthorizationNumber,
            CostCenterName = CostCenter?.Name,
            DocumentNumber = DocumentNumber,
            Notes = Notes,
            Value = Value,
            ExchangeRate = ExchangeRate,
        };
    }
}