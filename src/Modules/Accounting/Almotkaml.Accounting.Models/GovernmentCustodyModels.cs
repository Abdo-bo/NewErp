using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class GovernmentCustodyIndexModel
    {
        public IEnumerable<GovernmentCustodyGridRow> CustodyGrid { get; set; } = new HashSet<GovernmentCustodyGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
    }

    public class GovernmentCustodyGridRow
    {
        public long CustodyId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string CustodyAccountingManualName { get; set; }
        public string BondNumber { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public CustodyType CustodyType { get; set; }
        public string Receiver { get; set; }
    }

    public class GovernmentCustodyFormModel : IValidatable
    {
        public long CustodyId { get; set; }
        public bool Confirm { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public bool CanClose { get; set; }
        public bool CanSubmit { get; set; }

        // add by ali alherbade 
        public string Note { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.PaymentType))]
        public PaymentMethod? PaymentMethod { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, 2, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CustodyType))]
        public CustodyType CustodyType { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.RecordNumber))]
        public int RecordNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.FundBook))]
        public int? FundBook { get; set; }
        public bool CanChangeBondSequence { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BeginSequence))]
        public long? BondBeginSequence { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.EndSequence))]
        public long? BondEndSequence { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.CustodyNumber))]
        public long Number { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int? GrandManualId { get; set; }
        public IEnumerable<AccountingManualListItem> AccountingManualList { get; set; } = new HashSet<AccountingManualListItem>();

        public ICollection<long> ImageIds { get; set; } = new HashSet<long>();
        public IList<byte[]> SavedImages { get; set; } = new List<byte[]>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int FakeAccountingManualId => FakeManualForm.AccountingManualId;
        public AccountingManualForm FakeManualForm { get; set; } = new AccountingManualForm();


        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CustodyToAccount))]
        public int CustodyAccountingManualId => CustodyManualForm.AccountingManualId;
        public AccountingManualForm CustodyManualForm { get; set; } = new AccountingManualForm();


        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public long? BondNumber { get; set; }
        public long? NewBondNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BillReceiver))]
        public string Receiver { get; set; }

        public string Division { get; set; }
        public string Branch { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BillDetails))]
        public string Statement { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int CostCenterId
        {
            get { return CostCenterList.Count == 1 ? CostCenterList.First().CostCenterId : _costCenterId; }
            set { _costCenterId = value; }
        }
        private int _costCenterId;
        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BankOrTreasury))]
        public int CreditAccountId => CreditForm.AccountingManualId;
        public AccountingManualForm CreditForm { get; set; } = new AccountingManualForm();


        public GovernmentCustodyDetailForm DetailForm { get; set; } = new GovernmentCustodyDetailForm();

        public bool FakeAccountIsRequired
            => (DetailForm.DetailsGrid.Any()
            && DetailForm.GovernmentCustodyDetailId == 0)
            || (DetailForm.DetailsGrid.Count() > 1
            && DetailForm.GovernmentCustodyDetailId > 1);

        public IEnumerable<EntryDetailGridRow> EntryGrid { get; set; } = new HashSet<EntryDetailGridRow>();

        public bool BondSequenceAreValid(ModelState modelState)
        {
            if (BondEndSequence > BondBeginSequence && BondBeginSequence > 0)
                return true;

            modelState.AddError(m => this.BondBeginSequence, ValidationMessages.BondNumberShouldBeUpdated);
            return false;
        }

        public void Validate(ModelState modelState)
        {
            //if (FakeAccountIsRequired && GrandManualId.GetValueOrDefault() == 0)
            //    modelState.AddError(m => this.GrandManualId
            //        , string.Format(SharedMessages.ShouldSelected, Title.Door));

            //if (FakeAccountIsRequired && FakeAccountingManualId == 0)
            //    modelState.AddError(m => this.FakeAccountingManualId
            //        , string.Format(SharedMessages.ShouldSelected, Title.Clause));

            //if (!FakeAccountIsRequired)
            //{
            //    GrandManualId = null;
            //    FakeManualForm.AccountingManualId = 0;
            //}
            if (!(DetailForm.Value == 0 )|| !(DetailForm.DebtAccountingManualId <= 0) || !(DetailForm.GrandManualId <= 0 || DetailForm.GrandManualId ==null))
            {
                if (DetailForm.GrandManualId == 0 || DetailForm.GrandManualId == null)
                    modelState.AddError(m => this.DetailForm.GrandManualId, SharedMessages.IsRequired);
                if (DetailForm.DebtAccountingManualId == 0)
                    modelState.AddError(m => this.DetailForm.DebtAccountingManualId, SharedMessages.IsRequired);
                if (DetailForm.Value == 0)
                    modelState.AddError(m => this.DetailForm.Value, SharedMessages.InvalidNumber);
            }
                if (PaymentMethod == Accounting.PaymentMethod.Bond && CreditAccountId <= 0)
                modelState.AddError(m => this.CreditAccountId,
                    string.Format(SharedMessages.ShouldSelected, Title.BankOrTreasury));

            if (CustodyType == CustodyType.Recover && PaymentMethod == null)
                PaymentMethod = Accounting.PaymentMethod.Bond;

            if (CustodyType == CustodyType.Close)
                return;

            if (PaymentMethod != null && PaymentMethod == Accounting.PaymentMethod.Cash)
                return;

            if (BondNumber == null || BondNumber <= 0)
                modelState.AddError(m => this.BondNumber, string.Format(SharedMessages.IsRequired, Title.BondNumber));

            if (BondBeginSequence == null || BondBeginSequence <= 0)
                modelState.AddError(m => this.BondBeginSequence, ValidationMessages.BondSequenceIsRequired);

            if (BondEndSequence == null || BondEndSequence <= 0)
                modelState.AddError(m => this.BondEndSequence, ValidationMessages.BondSequenceIsRequired);
        }
    }

    public class GovernmentCustodyDetailForm
    {
        public long GovernmentCustodyDetailId { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int? GrandManualId { get; set; }

        public IEnumerable<AccountingManualListItem> AccountingManualList { get; set; } = new HashSet<AccountingManualListItem>();
        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int DebtAccountingManualId => DebtManualForm.AccountingManualId;
        public AccountingManualForm DebtManualForm { get; set; } = new AccountingManualForm();


        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int? AuthorizationId { get; set; }
        public IEnumerable<AuthorizationListItem> AuthorizationList { get; set; } = new HashSet<AuthorizationListItem>();

        public decimal TotalAuthorizedAmount { get; set; }
        public decimal TotalAuthorizationsToDate { get; set; }
        public decimal BalanceAfter => TotalAuthorizedAmount - TotalAuthorizationsToDate;
        public decimal AuthorizationsRecordPaper { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Notes { get; set; }

        public IEnumerable<GovernmentCustodyDetailGridRow> DetailsGrid { get; set; } = new HashSet<GovernmentCustodyDetailGridRow>();
    }

    public class GovernmentCustodyDetailGridRow
    {
        public long GovernmentCustodyDetailId { get; set; }
        public string GrandAccountName { get; set; }
        public string GrandAccountNumber { get; set; }
        public string DebtAccountName { get; set; }
        public string DebtAccountNumber { get; set; }
        public string AuthorizationNumber { get; set; }
        public decimal Value { get; set; }
        public string Note { get; set; }
        public decimal TotalAuthorizedAmount { get; set; }
        public decimal TotalAuthorizationsToDate { get; set; }
        public decimal BalanceAfter => TotalAuthorizedAmount - TotalAuthorizationsToDate;
    }
}