using Almotkaml.Accounting.Domain.ReceiptCashDetailFactory;
using System;

namespace Almotkaml.Accounting.Domain
{
    public class ReceiptCashDetail : IReconcilable
    {
        internal ReceiptCashDetail()
        {

        }
        public static IReceiptCashHolder New() => new ReceiptCashDetailBuilder();

        public ReceiptCashDetailModifier Modify()
        {
            if (ReceiptCash?.IsClosed ?? false)
                throw new Exception("cannot modify closed document");

            return new ReceiptCashDetailModifier(this);
        }
        public long ReceiptCashDetailId { get; internal set; }
        public long ReceiptCashId { get; internal set; }
        public ReceiptCash ReceiptCash { get; internal set; }
        public AccountingManual ToAccountingManual { get; internal set; }
        public int ToAccountingManualId { get; internal set; }
        public int CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }
        public string BondNumber { get; private set; }
        public decimal Value { get; internal set; }
        decimal IReconcilable.VirtualValue => Value * -1;
        public decimal ExchangeRate { get; internal set; }
        public string AuthorizationNumber { get; internal set; }
        public string Notes { get; internal set; }
        public string DocumentNumber { get; internal set; }
        public decimal Net() => Value * ExchangeRate;
        public bool IsReconciled { get; internal set; }
        DateTime IReconcilable.Date => ReceiptCash?.Date ?? DateTime.MinValue;
        //add by ali alherbade
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        public string Receiver => ReceiptCash?.Receiver;
        public string Statement => Notes ?? ReceiptCash?.Statement;
        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;
        public void UpdateBondNumber(string bondNumber) => BondNumber = bondNumber;
        long IReconcilable.Id => ReceiptCashDetailId;
        //==============Staco start
        public string BondNumberStaco { get; internal set; }
        public string BankNameStaco { get; internal set; }
        public string AccountNumberStaco { get; internal set; }
        public string BankSupplyNumberStaco { get; internal set; }
        public string AccountNumberListStaco { get; internal set; }
        public string OtherStaco { get; internal set; }
        public string ThatAboutStaco { get; internal set; }

        //==============Staco end
        BondType IReconcilable.Type => BondType.ReceiptCashDetail;

        public AccountStatement GetStatement() => new AccountStatement()
        {
            TotalCredit = Net(),
            Number = ReceiptCash.Number,
            Date = ReceiptCash.Date,
            AccountingManualName = ToAccountingManual?.Name,
            AccountingManualNumber = ToAccountingManual?.Number.ToString(),
            Description = ReceiptCash.EntryStatement,
            AuthorizationNumber = AuthorizationNumber,
            CostCenterName = CostCenter?.Name,
            DocumentNumber = DocumentNumber,
            Notes = Notes,
            Value = Value,
            ExchangeRate = ExchangeRate,
        };
    }
}