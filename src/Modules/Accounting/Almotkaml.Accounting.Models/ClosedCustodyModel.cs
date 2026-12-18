using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class ClosedCustodyModel
    {
        [Display(ResourceType = typeof(SharedTitles),
          Name = nameof(SharedTitles.FromDate))]
        public string FromDate { get; set; }

        [Display(ResourceType = typeof(SharedTitles),
         Name = nameof(SharedTitles.ToDate))]
        public string ToDate { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.State))]
        public EntryState EntryState { get; set; }
        public IEnumerable<ClosedCustodyGridRow> Grid { get; set; } = new HashSet<ClosedCustodyGridRow>();
    }

    public class ClosedCustodyGridRow
    {
        public long CustodyId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string ToAccountingManualName { get; set; }
        public bool IsDeported { get; set; }
        public string Statement { get; set; }
        public decimal TotalValue { get; set; }
        public string Receiver { get; set; }
    }

}
