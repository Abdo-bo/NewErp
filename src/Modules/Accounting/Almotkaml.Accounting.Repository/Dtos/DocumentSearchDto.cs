using System;

namespace Almotkaml.Accounting.Repository.Dtos
{
    public class DocumentSearchDto
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public DocumentType Type { get; set; }
        public EntryState State { get; set; }
        public int AccountId { get; set; }
    }
}