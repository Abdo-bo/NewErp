using System;

namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedBillCash : Deletable
    {
        public long DeletedBillCashId { get; private set; }
        public long BillCashId { get; set; }
        public DateTime Date { get; set; }
        public long? EntryId { get; set; }
        public bool IsClosed { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public int ToAccountingManualId { get; set; }
    }
}