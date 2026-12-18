using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class TrialBalanceReportModel : IValidatable
    {
        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.FromDate))]
        public string DateFrom { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.ToDate))]
        public string DateTo { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Level))]
        public string Level { get; set; }
        
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int? AccountingManualId => ManualForm.AccountingManualId;
        public AccountingManualForm ManualForm { get; set; } = new AccountingManualForm();

        public bool AfterClose { get; set; }
        public ReportType ReportType { get; set; }
        public IList<AccountingLevelCheckListItem> AccountingLevelCheckList { get; set; }
            = new List<AccountingLevelCheckListItem>();

        public IEnumerable<TrialBalanceGridRow> TrialBalanceGrid { get; set; }
        = new HashSet<TrialBalanceGridRow>();
        public IEnumerable<AccountStatementReportGridRow> LedgerGrid { get; set; } =
          new HashSet<AccountStatementReportGridRow>();

        public void Validate(ModelState modelState)
        {
            if (AccountingLevelCheckList.All(l => l.IsSelected == false))
                modelState.AddError(m => this.AccountingLevelCheckList, ValidationMessages.NoItemSelected);
        }
    }

    public class TrialBalanceGridRow
    {
        public int LevelId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }

        private decimal _debtFirstDurationBalance;

        public decimal DebtFirstDurationBalance
        {
            get { return _debtFirstDurationBalance; }
            set
            {
                if (value >= 0)
                    _debtFirstDurationBalance = value;
                else
                    _creditFirstDurationBalance = Math.Abs(value);
            }
        }

        private decimal _creditFirstDurationBalance;

        public decimal CreditFirstDurationBalance
        {
            get { return _creditFirstDurationBalance; }
            set
            {
                if (value >= 0)
                    _creditFirstDurationBalance = value;
                else
                    _debtFirstDurationBalance = Math.Abs(value);
            }
        }

        private decimal _debtBalance;

        public decimal DebtBalance
        {
            get { return _debtBalance; }
            set
            {
                if (value >= 0)
                    _debtBalance = value;
                else
                    _creditBalance = Math.Abs(value);
            }
        }

        private decimal _creditBalance;
        public decimal CreditBalance
        {
            get { return _creditBalance; }
            set
            {
                if (value >= 0)
                    _creditBalance = value;
                else
                    _debtBalance = Math.Abs(value);
            }
        }

        public decimal DebtResult => Result > 0 ? Result : 0;
        public decimal CreditResult => Result < 0 ? Math.Abs(Result) : 0;
        private decimal Result => DebtBalance + DebtFirstDurationBalance - (CreditBalance + CreditFirstDurationBalance);

        public string GetDebtFirstDurationBalance()
            => DebtFirstDurationBalance == 0 ? string.Empty : DebtFirstDurationBalance.ToLyd();
        public string GetCreditFirstDurationBalance()
            => CreditFirstDurationBalance == 0 ? string.Empty : CreditFirstDurationBalance.ToLyd();
        public string GetDebtBalance()
            => DebtBalance == 0 ? string.Empty : DebtBalance.ToLyd();
        public string GetCreditBalance()
            => CreditBalance == 0 ? string.Empty : CreditBalance.ToLyd();
        public string GetDebtResult()
            => DebtResult == 0 ? string.Empty : DebtResult.ToLyd();
        public string GetCreditResult()
            => CreditResult == 0 ? string.Empty : CreditResult.ToLyd();

    }

    public enum ReportType
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ReportAll))]
        All =0,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.WithoutBalance))]
        WithoutBalance =2,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.WithBalance))]
        WithBalance =3,
    }
}