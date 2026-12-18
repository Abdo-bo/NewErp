using System;

namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedReceiptCash : Deletable
    {
        public long DeletedReceiptCashId { get; private set; }
        public long ReceiptCashId { get; set; }
        public DateTime Date { get; set; }
        public long? EntryId { get; set; }
        public bool IsClosed { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public int FromAccountingManualId { get; set; }
    }
}