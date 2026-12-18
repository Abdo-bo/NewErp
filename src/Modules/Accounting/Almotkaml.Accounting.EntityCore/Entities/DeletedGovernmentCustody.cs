using System;

namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedGovernmentCustody : Deletable
    {
        public long DeletedGovernmentCustodyId { get; private set; }
        public long GovernmentCustodyId { get; set; }
        public long? BondNumber { get; set; }
        public int CostCenterId { get; set; }
        public int? CreditAccountId { get; set; }
        public int CustodyAccountId { get; set; }
        public DateTime Date { get; set; }
        public long? EntryId { get; set; }
        public int? FundBook { get; set; }
        public bool IsClosed { get; set; }
        public bool IsReconciled { get; set; }
        public long Number { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public string Receiver { get; set; }
        public int RecordNumber { get; set; }
        public string Statement { get; set; }
        public CustodyType Type { get; set; }
    }
}