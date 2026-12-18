using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class DeportedEntrySearchModel
    {

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.FromDate))]
        public string DateFrom { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.ToDate))]
        public string DateTo { get; set; }


        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Number))]
        public string Number { get; set; }

        public EntryNumberResult GetNumber() => new EntryNumberResult(Number);
        
       
        public IEnumerable<EntryReportGridRow> Grid { get; set; } = new HashSet<EntryReportGridRow>();
        // ali alherbade 6/5/2019
        public bool CanReDeport { get; set; }
        
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int? BankAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        public IList<EntryReportGridRow> EntryReportGridList { get; set; } = new List<EntryReportGridRow>();
        //
    }
}
