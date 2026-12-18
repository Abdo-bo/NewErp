using System;

namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedEntry : Deletable
    {
        public long DeletedEntryId { get; private set; }
        public long EntryId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public bool IsDeported { get; set; }
        public int Number { get; set; }
        public EntryType Type { get; set; }
    }
}