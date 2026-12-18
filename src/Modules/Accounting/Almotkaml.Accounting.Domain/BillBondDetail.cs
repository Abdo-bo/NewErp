using Almotkaml.Accounting.Domain.BillBondDetailFactory;
using System;

namespace Almotkaml.Accounting.Domain
{
    public class BillBondDetail : IAccountable, IReconcilable
    {
        internal BillBondDetail()
        {

        }
        public static IBillBondHolder New() => new BillBondDetailBuilder();

        public BillBondDetailModifier Modify()
        {
            if (BillBond?.IsClosed ?? false)
                throw new Exception("cannot modify closed document");

            return new BillBondDetailModifier(this);
        }
        public long BillBondDetailId { get; internal set; }
        public long BillBondId { get; internal set; }
        public BillBond BillBond { get; internal set; }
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
        DateTime IReconcilable.Date => BillBond?.Date ?? DateTime.MinValue;
        public string Receiver => BillBond?.Receiver;
        public string Statement => Notes ?? BillBond?.Statement;
        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;
        long IReconcilable.Id => BillBondDetailId;
        BondType IReconcilable.Type => BondType.BillBondDetail;

        public void UpdateBondNumber(string bondNumber) => BondNumber = bondNumber;
        //add by ali alherbade 27-07-2019
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        public AccountStatement GetStatement() => new AccountStatement()
        {
            TotalDebt = Net(),
            Number = BillBond.Number,
            Date = BillBond.Date,
            AccountingManualName = FromAccountingManual?.Name,
            AccountingManualNumber = FromAccountingManual?.Number,
            BondNumber = BillBond.BondNumber.ToString(),
            Description = BillBond.EntryStatement,
            AuthorizationNumber = AuthorizationNumber,
            CostCenterName = CostCenter?.Name,
            DocumentNumber = DocumentNumber,
            Notes = Notes,
            Value = Value,
            ExchangeRate = ExchangeRate,
        };
    }
}