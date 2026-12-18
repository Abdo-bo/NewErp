using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static Almotkaml.Accounting.Models.GovernmentBillFormModel;

namespace Almotkaml.Accounting.Models
{
    public class GovernmentBillIndexModel
    {
        public IEnumerable<GovernmentBillGridRow> BillGrid { get; set; } = new HashSet<GovernmentBillGridRow>();
        public IEnumerable<GovernmentBillGridRow> SalariesBillGrid { get; set; } = new HashSet<GovernmentBillGridRow>();
        public ApprovementType approvementType { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
        public bool CanApproval { get; set; }

        public ApprovementType AdminApproval { get; set; }         // اعتماد الادارة
        public ApprovementType ReferencesApproval { get; set; }    // اعتماد المراجع
        public ApprovementType TreasuryApproval { get; set; }      // اعتماد الخزينة


    }

    public class GovernmentBillGridRow
    {
        public long BillId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string CreditAccountingManualName { get; set; }
        public string DebtAccountingManualName { get; set; }
        public string BondNumber { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string Receiver { get; set; }
        public string BillNumberAsString { get; set; }
        // add by ali alherbade 6-7-2019
        public ApprovementType AdminApproval { get; set; }         // اعتماد الادارة
        public ApprovementType ReferencesApproval { get; set; }    // اعتماد المراجع
        public ApprovementType TreasuryApproval { get; set; }      // اعتماد الخزينة
        public string ApprovalString { get; set; }
        public string RejectedReason { get; set; }                      // سبب الرفض
        //
    }
    public class GovernmentBillDetailForm
    {

        public int GovernmentBillDetailId { get; set; }

        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int? GrandManualId { get; set; }

        public IEnumerable<AccountingManualListItem> AccountingManualList { get; set; } = new HashSet<AccountingManualListItem>();
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int DebtAccountingManualId => DebtManualForm.AccountingManualId;
        public AccountingManualForm DebtManualForm { get; set; } = new AccountingManualForm();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int? AuthorizationId { get; set; }
        public string Authorizations => string.Join("- ", AuthorizationList.Select(s => s.AuthorizationNumber));
        public IEnumerable<AuthorizationListItem> AuthorizationList { get; set; } = new HashSet<AuthorizationListItem>();

        public decimal TotalAuthorizedAmount { get; set; }
        public decimal TotalAuthorizationsToDate { get; set; }
        public decimal BalanceAfter => TotalAuthorizedAmount - TotalAuthorizationsToDate;

        public decimal AuthorizationsRecordPaper { get; set; }

        public decimal Value { get; set; }
        public string Statement { get; set; }

        public IEnumerable<GovernmentBillDetailFormGridRow> DetailsGrid { get; set; } = new HashSet<GovernmentBillDetailFormGridRow>();
    }

    public class GovernmentBillFormModel : IValidatable
    {
        public long BillId { get; set; }
        public bool Confirm { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public bool CanClose { get; set; }
        public bool CanSubmit { get; set; }
        public bool CanEdit { get; set; }
        public bool CanApproval { get; set; }
        public long newBondNumber { get; set; }
        /// <summary>
        /// add by ali alherbade 3-7-2019
        /// </summary>
        /// 
        public string RejectedReason { get; set; }                      // سبب الرفض
        public bool GovernmentBill_AdminApproval { get; set; }         // اعتماد الادارة صلاحية 
        public bool GovernmentBill_ReferencesApproval { get; set; }    // صلاحية اعتماد المراجع
        public bool GovernmentBill_TreasuryApproval { get; set; }      // اعتماد الخزينة صلاحية
        public string Note { get; set; }
        public ApprovementType AdminApproval { get; set; }         // اعتماد الادارة
        public ApprovementType ReferencesApproval { get; set; }    // اعتماد المراجع
        public ApprovementType TreasuryApproval { get; set; }      // اعتماد الخزينة
        //15-07-2019
        public string BillNumberAsString { get; set; }
        public string FundBookAsString { get; set; }
        ///
        public GovernmentBillDetailForm DetailForm { get; set; } = new GovernmentBillDetailForm();

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, 2, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.PaymentType))]
        public PaymentMethod PaymentMethod { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.RecordNumber))]
        public int RecordNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.FundBook))]
        public int FundBook { get; set; }
        //add by ali aherbade 19-05-2019
        public string GetNumber() => Date.ToDateTime().Month + "-" + FundBook;
        public string FundBooks { get; set; }
        public decimal Exchangee_Rate { get; set; }

        public bool CanChangeBondSequence { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BeginSequence))]
        public long? BondBeginSequence { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.EndSequence))]
        public long? BondEndSequence { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BillNumber))]
        public long Number { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }


        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        // ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Date]
        [Display(ResourceType = typeof(SharedTitles),
         Name = nameof(SharedTitles.BoundDate))]
        public string BondDate { get; set; }
        //public DateTime? BondDate { get; set; }

        public bool IncludeTax { get; set; }
        public bool IncludeStampTax { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int GrandManualId { get; set; }
        public IEnumerable<AccountingManualListItem> AccountingManualList { get; set; } = new HashSet<AccountingManualListItem>();


        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int DebtAccountingManualId => DebtManualForm.AccountingManualId;
        public AccountingManualForm DebtManualForm { get; set; } = new AccountingManualForm();


        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public long? BondNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BillReceiver))]
        public string Receiver { get; set; }

        public string Division { get; set; }
        public string Branch { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int? AuthorizationId { get; set; }
        public string Authorizations => string.Join("- ", AuthorizationList.Select(s => s.AuthorizationNumber));
        public IEnumerable<AuthorizationListItem> AuthorizationList { get; set; } = new HashSet<AuthorizationListItem>();

        public decimal TotalAuthorizedAmount { get; set; }
        public decimal TotalAuthorizationsToDate { get; set; }
        public decimal BalanceAfter => TotalAuthorizedAmount - TotalAuthorizationsToDate;
        public decimal? TotalExtraValue => (ExtraValue ?? 0) + (TaxStamp ?? 0);// add by ali alherbade 18-07-2019 مجموع الضرائب

        public decimal TotalValue => Value - (TotalExtraValue ?? 0); // edit by ali alherbade 7-7-2019 تم تغير + الي ناقص

        public decimal AuthorizationsRecordPaper { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BillDetails))]
        public string Statement => "--";

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal? ExtraValue { get; set; }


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
           ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BankOrTreasury))]
        public int CreditAccountId => CreditForm.AccountingManualId;
        public AccountingManualForm CreditForm { get; set; } = new AccountingManualForm();

        public string TaxAccount { get; set; }
        //add by ali alherbade 12-07-2019 ضريبة الدمغة
        /// <summary>
        /// ضريبة الدمغة
        /// </summary>
        public decimal? TaxStamp { get; set; }
        public string TaxStampAccount { get; set; }
        //

        public IEnumerable<EntryDetailGridRow> EntryGrid { get; set; } = new HashSet<EntryDetailGridRow>();

        public ICollection<long> ImageIds { get; set; } = new HashSet<long>();
        public IList<byte[]> SavedImages { get; set; } = new List<byte[]>();

        public bool BondSequenceAreValid(ModelState modelState)
        {
            if (BondEndSequence > BondBeginSequence && BondBeginSequence > 0)
                return true;

            modelState.AddError(m => this.BondBeginSequence, ValidationMessages.BondNumberShouldBeUpdated);
            return false;
        }
        public class GovernmentBillDetailFormGridRow
        {
            public int GovernmentBillDetailId { get; set; }
            public string GrandAccountName { get; set; }
            public string GrandAccountNumber { get; set; }
            public string DebtAccountName { get; set; }
            public string DebtAccountNumber { get; set; }
            public decimal Value { get; set; }
            public string Statement { get; set; }
            public int? AuthorizationId { get; set; }

            // public long GovernmentBillId { get; set; }
            //  [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
            public int? GrandManualId { get; set; }
            public decimal TotalAuthorizedAmount { get; set; }
            public decimal TotalAuthorizationsToDate { get; set; }
            public decimal BalanceAfter => TotalAuthorizedAmount - TotalAuthorizationsToDate;


            public decimal AuthorizationsRecordPaper { get; set; }


        }
        public void Validate(ModelState modelState)
        {
            //if (Value == 0)
            //    modelState.AddError(m => this.Value, SharedMessages.InvalidNumber);

            if (PaymentMethod == PaymentMethod.Cash)
                return;

            if (BondNumber == null || BondNumber <= 0)
                modelState.AddError(m => this.BondNumber, string.Format(SharedMessages.IsRequired, Title.BondNumber));

            if (BondBeginSequence == null || BondBeginSequence <= 0)
                modelState.AddError(m => this.BondBeginSequence, ValidationMessages.BondSequenceIsRequired);

            if (BondEndSequence == null || BondEndSequence <= 0)
                modelState.AddError(m => this.BondEndSequence, ValidationMessages.BondSequenceIsRequired);
        }
    }
}