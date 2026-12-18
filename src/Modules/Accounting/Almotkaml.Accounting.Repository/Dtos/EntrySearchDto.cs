using System;

namespace Almotkaml.Accounting.Repository.Dtos
{
    public class EntrySearchDto
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public EntryType Type { get; set; }
        public int? Number { get; set; }
        public EntryState State { get; set; }
        public int BankAccountId { get; set; }
    }
}