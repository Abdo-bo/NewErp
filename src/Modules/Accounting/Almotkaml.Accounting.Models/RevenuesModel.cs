using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class RevenuesModel : IValidatable
    {
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
        public bool IsClosed { get; private set; }
        public int RevenueId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.RecordNumber))]
        public int? RecordNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Note { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.RevenuesType))]
        public RevenuesType RevenuesType { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Statement))]
        public string Statement { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
           , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int BankAccountId { get; set; }

        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
           , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CreditAccount))]
        public int CreditAccountManualId => CreditManualForm.AccountingManualId;
        public AccountingManualForm CreditManualForm { get; set; } = new AccountingManualForm();

        public IEnumerable<AccountingManualListItem> CreditAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int CostCenterId
        {
            get { return CostCenterList.Count == 1 ? CostCenterList.First().CostCenterId : _costCenterId; }
            set { _costCenterId = value; }
        }
        private int _costCenterId;
        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }

        public IEnumerable<RevenueGridRow> RevenuesGrid { get; set; } = new HashSet<RevenueGridRow>();

        public void Validate(ModelState modelState)
        {
            if(Value == 0)
                modelState.AddError(m => Value, ValidationMessages.BondNotZero);
        }

    }

    public class RevenueGridRow
    {
        public int RevenueId { get; set; }
        public RevenuesType RevenuesType { get; set; }
        public string Date { get; set; }
        public int BankAccountId { get; set; }
        public string BankAccount { get; set; }
        public decimal Value { get; set; }
        public string Note { get; set; }
        public string Statement { get; set; }
        public bool IsClosed { get;  set; }
        public int? RecordNumber { get; set; }
        public int CreditAccountId { get; set; }
        public string CreditAccount { get; set; }
        public int CostCenterId { get; set; }
        public string CostCenter { get; set; }


    }
}