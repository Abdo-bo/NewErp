using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class BillCashIndexModel
    {
        public IEnumerable<BillCashGridRow> BillGrid { get; set; } = new HashSet<BillCashGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
    }

    public class BillCashGridRow
    {
        public long BillId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string ToAccountingManualName { get; set; }
        public string Receiver { get; set; }
        public string Statement { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class BillCashFormModel : IValidatable
    {
        // For redirection
        public long BillId { get; set; }
        public bool CanClose { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public bool CanSubmit { get; set; }
        public bool Confirm { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BillNumber))]
        public long Number { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Statement))]
        public string Statement { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BillCashToAccount))]
        public int ToAccountingManualId => ToManualForm.AccountingManualId;
        public AccountingManualForm ToManualForm { get; set; } = new AccountingManualForm();


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BillReceiver))]
        public string Receiver { get; set; }

        public BillDetailForm DetailForm { get; set; } = new BillDetailForm();

        public void Validate(ModelState modelState)
        {
            if (ToAccountingManualId == DetailForm.FromAccountingManualId)
                modelState.AddError(m => this.DetailForm.FromAccountingManualId,
                    ValidationMessages.CannotSelectTheSameAccount);

            if (DetailForm.HaveAuthorizationNumber && string.IsNullOrWhiteSpace(DetailForm.AuthorizationNumber))
                modelState.AddError(m => this.DetailForm.AuthorizationNumber,
                    ValidationMessages.AuthorizationNumberShouldInserted);
        }
    }

}