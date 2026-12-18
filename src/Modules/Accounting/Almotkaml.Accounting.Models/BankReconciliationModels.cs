using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;

namespace Almotkaml.Accounting.Models
{
    public class BankReconciliationIndexModel
    {
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public int? BankAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> AccountingManualList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<BankReconciliationGridRow> Grid { get; set; } = new HashSet<BankReconciliationGridRow>();
    }

    public class BankReconciliationGridRow
    {
        public int BankReconciliationId { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string BankAccountName { get; set; }
    }

    public class BankReconciliationFormModel : IValidatable
    {
        public int BankReconciliationId { get; set; }

        public bool CanSave { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Bank))]
        public int BankAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> AccountingManualList { get; set; } = new HashSet<AccountingManualListItem>();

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

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.FirstTimeBalance))]
        public decimal FirstBalance { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.LastTimeBalance))]
        public decimal LastBalance { get; set; }
        public IList<BankReconciliationDetailGridRow> DetailGrid { get; set; } = new List<BankReconciliationDetailGridRow>();
        public IList<ReconciliationBankComparisonGridRow> BankComparisonGrid { get; set; } = new List<ReconciliationBankComparisonGridRow>();
        public IList<ReconciliationSystemComparisonGridRow> SystemComparisonGrid { get; set; } = new List<ReconciliationSystemComparisonGridRow>();

        public BankReconciliationReportForm ReportForm { get; set; } = new BankReconciliationReportForm();
        public void Validate(ModelState modelState)
        {
            if (!DetailGrid.Any())
                modelState.AddError(ValidationMessages.NoReconciliationRecords);

            if (DateTo.ToDateTime() < DateFrom.ToDateTime())
                modelState.AddError(m => DateTo, SharedMessages.InvalidDateRange);

            var row = DetailGrid.FirstOrDefault(r => r.Value == 0);

            if(row == null)
                return;

            if (row.BondNumber == null && DetailGrid.Count == 1)
                return;

            if (row.BondNumber == null)
                modelState.AddError(ValidationMessages.NoReconciliationRecords);

            modelState.AddError(string.Format(ValidationMessages.ValueCannotBeZero, row.BondNumber));
        }
    }

    public class BankReconciliationDetailGridRow
    {
        public int BankReconciliationDetailId { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BondNumber))]
        public long? BondNumber { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Value))]
        public decimal Value { get; set; }

        public bool IsCanceled { get; set; }
        public bool IsSelected { get; set; }
        public decimal GetBalance(decimal previousBalance) => previousBalance - Value;
    }

    public class ReconciliationBankComparisonGridRow
    {
        public int BankReconciliationDetailId { get; set; }
        public string BondNumber { get; set; }
        public decimal Value { get; set; }
        public bool IsSelected { get; set; }
    }
    public class ReconciliationSystemComparisonGridRow
    {
        public long Id { get; set; }
        public BondType Type { get; set; }
        public string BondNumber { get; set; }
        public decimal Value { get; set; }
        public bool IsSelected { get; set; }
    }

    public class BankReconciliationReportForm
    {
        public IList<BankReconciliationReportGridRow> SystemGrid { get; set; } = new List<BankReconciliationReportGridRow>();
        public IList<BankReconciliationReportGridRow> BankGrid { get; set; } = new List<BankReconciliationReportGridRow>();
        public IList<BankReconciliationReportGridRow> DepositsWithoutNotifyGrid { get; set; } = new List<BankReconciliationReportGridRow>();
        public IList<BankReconciliationReportGridRow> ExcludedBondsGrid { get; set; } = new List<BankReconciliationReportGridRow>();
        public IList<BankReconciliationReportGridRow> ExcludedDepositsGrid { get; set; } = new List<BankReconciliationReportGridRow>();
        public IList<BankReconciliationReportGridRow> ExpensesWithoutNotifyGrid { get; set; } = new List<BankReconciliationReportGridRow>();
    }

    public class BankReconciliationReportGridRow
    {
        public string BondNumber { get; set; }
        public string Receiver { get; set; }
        public decimal Value { get; set; }
        public string Date { get; set; }
        public string Statement { get; set; }
    }
}