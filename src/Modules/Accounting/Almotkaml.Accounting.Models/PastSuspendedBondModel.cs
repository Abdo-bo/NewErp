using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;

namespace Almotkaml.Accounting.Models
{
    public class PastSuspendedBondModel : IValidatable
    {
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool Confirm { get; set; }
        public bool CanImport { get; set; }


        public IEnumerable<PastSuspendedBondGridRow> Grid { get; set; } = new HashSet<PastSuspendedBondGridRow>();

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int BankAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();

        public int PastSuspendedBondId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public string BondNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Note { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }

        public void Validate(ModelState modelState)
        {
            if(Value == 0)
                modelState.AddError(m => Value, ValidationMessages.BondNotZero);
        }
    }

    public class PastSuspendedBondGridRow
    {
        public int PastSuspendedBondId { get; set; }
        public string Date { get; set; }
        public string BankAccount { get; set; }
        public string BondNumber { get; set; }
        public decimal Value { get; set; }
        public string Note { get; set; }
    }
}