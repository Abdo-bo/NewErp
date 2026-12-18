using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class ReceiptBondIndexModel
    {
        public IEnumerable<ReceiptBondGridRow> ReceiptGrid { get; set; } = new HashSet<ReceiptBondGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
    }

    public class ReceiptBondGridRow
    {
        public long ReceiptId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string FromAccountingManualName { get; set; }
        public string BondNumber { get; set; }
        public string Receiver { get; set; }
        public string Statement { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class ReceiptBondFormModel : IValidatable
    {
        // For redirection
        public long ReceiptId { get; set; }
        public bool CanClose { get; set; }
        public bool CanSubmit { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public bool Confirm { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.ReceiptNumber))]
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
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ReceiptBondFromAccount))]
        public int FromAccountingManualId => FromManualForm.AccountingManualId;
        public AccountingManualForm FromManualForm { get; set; } = new AccountingManualForm();


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public string BondNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.ReceiptReceiver))]
        public string Receiver { get; set; }

        public ReceiptDetailForm DetailForm { get; set; } = new ReceiptDetailForm();

        public void Validate(ModelState modelState)
        {
            if (FromAccountingManualId == DetailForm.ToAccountingManualId)
                modelState.AddError(m => this.DetailForm.ToAccountingManualId,
                    ValidationMessages.CannotSelectTheSameAccount);

            if (DetailForm.HaveAuthorizationNumber && string.IsNullOrWhiteSpace(DetailForm.AuthorizationNumber))
                modelState.AddError(m => this.DetailForm.AuthorizationNumber,
                    ValidationMessages.AuthorizationNumberShouldInserted);
        }
    }
}