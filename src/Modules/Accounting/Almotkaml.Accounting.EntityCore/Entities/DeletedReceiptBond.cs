using System;

namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedReceiptBond : Deletable
    {
        public long DeletedReceiptBondId { get; private set; }
        public long ReceiptBondId { get; set; }
        public string BondNumber { get; set; }
        public DateTime Date { get; set; }
        public long? EntryId { get; set; }
        public bool IsClosed { get; set; }
        public bool IsReconciled { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public int FromAccountingManualId { get; set; }
    }
}