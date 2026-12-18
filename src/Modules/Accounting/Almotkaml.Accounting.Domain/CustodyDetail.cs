using Almotkaml.Accounting.Domain.CustodyDetailFactory;
using System;

namespace Almotkaml.Accounting.Domain
{
    public class CustodyDetail : IAccountable
    {
        internal CustodyDetail()
        {

        }
        public static ICustodyHolder New() => new CustodyDetailBuilder();

        public CustodyDetailModifier Modify()
        {
            if (Custody?.IsClosed ?? false)
                throw new Exception("cannot modify closed document");

            return new CustodyDetailModifier(this);
        }
        public long CustodyDetailId { get; internal set; }
        public long CustodyId { get; internal set; }
        public Custody Custody { get; internal set; }
        public AccountingManual FromAccountingManual { get; internal set; }
        public int FromAccountingManualId { get; internal set; }
        public int CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }
        public decimal Value { get; internal set; }
        public decimal ExchangeRate { get; internal set; }
        public string Notes { get; internal set; }
        public string DocumentNumber { get; internal set; }
        public decimal Net() => Value * ExchangeRate;

        public AccountStatement GetStatement() => new AccountStatement()
        {
            TotalDebt = Net(),
            Number = Custody.Number,
            Date = Custody.Date,
            AccountingManualName = FromAccountingManual?.Name,
            AccountingManualNumber = FromAccountingManual?.Number,
            Description = Custody.EntryStatement,
            CostCenterName = CostCenter?.Name,
            DocumentNumber = DocumentNumber,
            Notes = Notes,
            Value = Value,
            ExchangeRate = ExchangeRate,
        };
    }
}