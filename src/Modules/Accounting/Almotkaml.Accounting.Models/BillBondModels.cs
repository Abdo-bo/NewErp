using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class BillBondIndexModel
    {
        public IEnumerable<BillBondGridRow> BillGrid { get; set; } = new HashSet<BillBondGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
    }

    public class BillBondGridRow
    {
        public long BillId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string ToAccountingManualName { get; set; }
        public string BondNumber { get; set; }
        public string Receiver { get; set; }
        public string Statement { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class BillBondFormModel : IValidatable
    {
        // For redirection
        public long BillId { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public bool CanClose { get; set; }
        public bool CanSubmit { get; set; }
        public bool Confirm { get; set; }
        public bool CanChangeBondSequence { get; set; }
        /// <summary>
        /// add by ali alherbade 3-7-2019
        /// </summary>
        /// 
        public bool BillBondAdminApproval { get; set; }         // اعتماد الادارة صلاحية
        public bool BillBondReferencesApproval { get; set; }    // صلاحية اعتماد المراجع
        public bool BillBondTreasuryApproval { get; set; }      // اعتماد الخزينة صلاحية

        ///


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BeginSequence))]
        public long BondBeginSequence { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EndSequence))]
        public long BondEndSequence { get; set; }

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
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BillBondToAccount))]
        public int ToAccountingManualId => ToManualForm.AccountingManualId;
        public AccountingManualForm ToManualForm { get; set; } = new AccountingManualForm();

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, long.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public long BondNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BillReceiver))]
        public string Receiver { get; set; }

        /// <summary>
        /// add by ali alherbade 3-7-2019
        /// </summary>
        /// 
        public bool AdminApproval { get; set; }         // اعتماد الادارة
        public bool ReferencesApproval { get; set; }    // اعتماد المراجع
        public bool TreasuryApproval { get; set; }      // اعتماد الخزينة

        ///

        public BillDetailForm DetailForm { get; set; } = new BillDetailForm();

        public bool BondSequenceAreValid(ModelState modelState)
        {
            if (BondEndSequence > BondBeginSequence && BondBeginSequence > 0)
                return true;

            modelState.AddError(m => this.BondBeginSequence, ValidationMessages.BondNumberShouldBeUpdated);
            return false;
        }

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