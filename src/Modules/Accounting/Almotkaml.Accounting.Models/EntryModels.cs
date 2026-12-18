using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Accounting.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class EntryIndexModel : IValidatable
    {
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanReopen { get; set; }
        public bool CanDeport { get; set; }

        public IList<EntryGridRow> EntryGrid { get; set; } = new List<EntryGridRow>();

        public void Validate(ModelState modelState)
        {
            if (EntryGrid.Any(r => r.IsSelected))
                return;

            modelState.AddError(ValidationMessages.NoItemSelected);
        }
    }

    public class EntryGridRow
    {
        public long EntryId { get; set; }
        public string Date { get; set; }
        public int Number { get; set; }
        public long? BondNumber { get; set; }
        public decimal Debt { get; set; }
        public string DebtLyd() => Debt.ToLyd();
        public decimal Credit { get; set; }
        public string CreditLyd() => Credit.ToLyd();
        public string GetNumber() => Date.ToDateTime().Month + "-" + Number;
        public string Statement { get; set; }
        public bool IsDeported { get; set; }
        public bool IsSelected { get; set; }
    }

    public class EntryFormModel : IValidatable
    {
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Statement))]
        public string Statement { get; set; }
        public long EntryId { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }

        public int Number { get; set; }
        public string GetNumber() => Date.ToDateTime().Month + "-" + Number;

        public bool CanSubmit { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }

        public bool ReadyForDeport => Differential() == 0;
        public bool Confirm { get; set; }

        public EntryDetailForm DetailForm { get; set; } = new EntryDetailForm();

        public string DifferentialLyd() => Differential().ToLyd();
        public decimal Differential()
        {
            var sumDebt = DetailForm.DetailGrid.Sum(d => d.Debt);
            var sumCredit = DetailForm.DetailGrid.Sum(d => d.Credit);

            var total = sumDebt - sumCredit;

            return Math.Abs(total);
        }

        public void Validate(ModelState modelState)
        {
            if (!(DetailForm.Debt > 0) || !(DetailForm.Credit > 0))
                return;

            modelState.AddError(m => this.DetailForm.Debt, ValidationMessages.CannotHaveBothDebtAndCredit);
            modelState.AddError(m => this.DetailForm.Credit, ValidationMessages.CannotHaveBothDebtAndCredit);
        }
    }

    public class EntryDetailGridRow
    {
        public long EntryDetailId { get; set; }
        public decimal Debt { get; set; }
        public string DebtLyd() => Debt.ToLyd();
        public decimal Credit { get; set; }
        public string CreditLyd() => Credit.ToLyd();
        public string DocumentNumber { get; set; }
        public string AccountingManualName { get; set; }
        public string CostCenterName { get; set; }
        public string Notes { get; set; }
        public InfoReport InfoReport { get; set; }
        public bool IsDeported { get; set; }
        public string AuthorizationNumber { get; set; }
        public decimal TotalAuthorizedAmount { get; set; }
        public decimal TotalAuthorizationsToDate { get; set; }
        public decimal BalanceAfter => TotalAuthorizedAmount - TotalAuthorizationsToDate;
    }

    public class EntryDetailForm
    {
        public IEnumerable<EntryDetailGridRow> DetailGrid { get; set; } = new HashSet<EntryDetailGridRow>();
        public long EntryDetailId { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.TrueOrZero))]
        [Display(ResourceType = typeof(Phrases),
            Name = nameof(Phrases.Debt))]
        public decimal? Debt { get; set; }
        public string DebtLyd() => Debt?.ToLydTwo();

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.TrueOrZero))]
        [Display(ResourceType = typeof(Phrases),
            Name = nameof(Phrases.Credit))]
        public decimal? Credit { get; set; }
        public string CreditLyd() => Credit?.ToLydTwo();

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DocumentNumber))]
        public string DocumentNumber { get; set; }


        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Notes))]
        public string Notes { get; set; }

        [Range(1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AccountingManualName))]
        public int AccountingManualId => ManualForm.AccountingManualId;
        public long? BondNumber { get; set; }
        public AccountingManualForm ManualForm { get; set; } = new AccountingManualForm();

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


        public EntryResultValue GetValueResult()
        {
            decimal value;
            AccountingType type;

            if (Debt.GetValueOrDefault() > 0)
            {
                value = Debt.GetValueOrDefault();
                type = AccountingType.Debt;
            }
            else
            {
                value = Credit.GetValueOrDefault();
                type = AccountingType.Credit;
            }

            return new EntryResultValue()
            {
                Value = value,
                Type = type
            };
        }
    }
    public class InfoReport
    {
        public long AccountingManualId { get; set; }
        public long SonAccountingLevelId { get; set; }
        public string SonName { get; set; }
        public string SonNumber { get; set; }
        public long FatherAccountingLevelId { get; set; }
        public int FatherId { get; set; }
        public string FatherName { get; set; }
        public string FatherNumber { get; set; }
        public long GrandFatherAccountingLevelId { get; set; }
        public string GrandFatherName { get; set; }
        public string GrandFatherNumber { get; set; }
        public EntryType Type { get; set; }
        public AccountingType FatherType { get; set; }
        public AccountingType GrandFatherType { get; set; }
    }
    public class EntryResultValue
    {
        internal EntryResultValue() { }
        public decimal Value { get; internal set; }
        public AccountingType Type { get; internal set; }
    }
}