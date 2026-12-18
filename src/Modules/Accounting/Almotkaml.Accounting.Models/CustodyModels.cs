using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class CustodyIndexModel
    {
        public IEnumerable<CustodyGridRow> CustodyGrid { get; set; } = new HashSet<CustodyGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
    }

    public class CustodyGridRow
    {
        public long CustodyId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string ToAccountingManualName { get; set; }
        public string Statement { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class CustodyFormModel : IValidatable
    {
        // For redirection
        public long CustodyId { get; set; }
        public bool CanClose { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public bool CanSubmit { get; set; }
        public bool Confirm { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.CustodyNumber))]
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
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CustodyToAccount))]
        public int ToAccountingManualId => ToManualForm.AccountingManualId;
        public AccountingManualForm ToManualForm { get; set; } = new AccountingManualForm();


        [Display(ResourceType = typeof(Title), Name = nameof(Title.BankOrTreasury))]
        public int? RelatedManualFormId => RelatedManualForm.AccountingManualId != 0 ? RelatedManualForm.AccountingManualId : 0;
        public AccountingManualForm RelatedManualForm { get; set; } = new AccountingManualForm();

        public CustodyDetailForm DetailForm { get; set; } = new CustodyDetailForm();

        public void Validate(ModelState modelState)
        {
            if (ToAccountingManualId == DetailForm.FromAccountingManualId)
                modelState.AddError(m => this.DetailForm.FromAccountingManualId,
                    ValidationMessages.CannotSelectTheSameAccount);
        }
    }

    public class CustodyDetailForm
    {
        public long CustodyDetailId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.FromAccount))]
        public int FromAccountingManualId => FromManualForm.AccountingManualId;

        public AccountingManualForm FromManualForm { get; set; } = new AccountingManualForm();

        public IEnumerable<CustodyDetailGridRow> CustodyDetailsGrid { get; set; } = new HashSet<CustodyDetailGridRow>();


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0.1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExchangeRate))]
        public decimal ExchangeRate { get; set; } = 1;
        public string ExchangeRateLyd() => ExchangeRate.ToLydTwo();


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Range(0.1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLydTwo();


        [Display(ResourceType = typeof(Title), Name = nameof(Title.DocumentNumber))]
        public string DocumentNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Notes { get; set; }

        [Range(1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.CostCenter))]
        public int CostCenterId
        {
            get { return CostCenterList.Count == 1 ? CostCenterList.First().CostCenterId : _costCenterId; }
            set { _costCenterId = value; }
        }
        private int _costCenterId;
        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();
        public decimal Net() => Value * ExchangeRate;
        public string NetLyd() => Net().ToLyd();

        public IEnumerable<CustodyHistoryGridRow> HistoryGrid { get; set; }
            = new HashSet<CustodyHistoryGridRow>();
    }

    public class CustodyHistoryGridRow
    {
        public long CustodyId { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
    }

    public class CustodyDetailGridRow
    {
        public long CustodyDetailId { get; set; }
        public string FromAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLyd();
        public decimal ExchangeRate { get; set; }
        public string ExchangeRateLyd() => ExchangeRate.ToLyd();
        public string CostCenterName { get; set; }
        public string Notes { get; set; }
        public string DocumentNumber { get; set; }
        public decimal Net() => Value * ExchangeRate;
        public string NetLyd() => Net().ToLyd();
        public long NetNumber() => (long)Net();
        public long FractionNumber() => Net().GetFraction();
    }
}