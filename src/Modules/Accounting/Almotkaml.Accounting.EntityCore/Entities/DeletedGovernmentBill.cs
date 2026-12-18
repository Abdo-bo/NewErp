using System;

namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedGovernmentBill : Deletable
    {
        public long DeletedGovernmentBillId { get; private set; }
        public int? AuthorizationId { get; set; }
        public long? BondNumber { get; set; }
        public int CostCenterId { get; set; }
        public DateTime Date { get; set; }
        public long? EntryId { get; set; }
        public int FundBook { get; set; }
        public long GovernmentBillId { get; set; }
        public bool IsClosed { get; set; }
        public long Number { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string Receiver { get; set; }
        public int RecordNumber { get; set; }
        public string Statement { get; set; }
        public int CreditAccountId { get; set; }
        public int? ExtraDebtAccountId { get; set; }
        public int DebtAccountId { get; set; }
        public decimal Value { get; set; }
        public decimal? ExtraValue { get; set; }
        public bool IsReconciled { get; set; }
    }
}