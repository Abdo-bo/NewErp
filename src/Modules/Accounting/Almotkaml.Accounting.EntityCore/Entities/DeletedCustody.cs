using System;

namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedCustody : Deletable
    {
        public long DeletedCustodyId { get; private set; }
        public long CustodyId { get; set; }
        public DateTime Date { get; set; }
        public long? EntryId { get; set; }
        public bool IsClosed { get; set; }
        public long Number { get; set; }
        public int? RelatedToAccountId { get; set; }
        public int ToAccountingManualId { get; set; }
    }
}