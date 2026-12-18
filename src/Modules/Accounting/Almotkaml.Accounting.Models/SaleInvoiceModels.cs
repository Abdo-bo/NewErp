using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class SaleInvoiceIndexModel
    {
        public IEnumerable<SaleInvoiceGridRow> BillGrid { get; set; } = new HashSet<SaleInvoiceGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
    }

    public class SaleInvoiceGridRow
    {
        public long saleinvoiceId { get; set; }
        public string Date { get; set; }
        public string Note { get; set; }
        public decimal Value { get; set; }
        public int Number { get; set; }
        public bool IsClosed { get; set; }
        public string ToAccountingManualName { get; set; }
        public string FromAccountingManualName { get; set; }
        public string CostCenterNameName { get; set; }
        public decimal? Exchangee_Rate { get; set; }
        public string CostCenterName { get; set; }
        public bool CanDelete { get; set; }


    }

    public class SaleInvoiceFormModel : IValidatable
    {
        // For redirection
        public long saleinvoiceId { get; set; }
        public bool CanClose { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public bool CanSubmit { get; set; }
        public bool Confirm { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        


[Display(ResourceType = typeof(Title), Name = nameof(Title.SaleInvoiceNumber))]
        public long Number { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Note))]
        public string Note { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
           Name = nameof(Title.ExchangeRate))]
        public decimal Exchangee_Rate { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SaleInvoiceFromAccount))]
        public int FromAccountingManualId => FromManualForm.AccountingManualId;
        public AccountingManualForm FromManualForm { get; set; } = new AccountingManualForm();

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SaleInvoiceToAccount))]
        public int ToAccountingManualId  => ToManualForm.AccountingManualId;
        public AccountingManualForm ToManualForm { get; set; } = new AccountingManualForm();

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

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Value))]
        public decimal Value { get; set; }

        public IEnumerable<AccountingManualListItem> AccountingManualList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<AccountingManualListItem> AccountingManualList2 { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<SaleInvoiceGridRow> saleinvoiceData { get; set; } = new HashSet<SaleInvoiceGridRow>();
        public IEnumerable<SaleDetailsGridRow> DetailForm { get; set; } = new HashSet<SaleDetailsGridRow>();

        public void Validate(ModelState modelState)
        {
            if (ToAccountingManualId == FromAccountingManualId)
                modelState.AddError(m => FromAccountingManualId,
                    ValidationMessages.CannotSelectTheSameAccount);           
        }
    }

}