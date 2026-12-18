using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class BankReconciliationReportModel : IValidatable
    {
        public BankReconciliationReportModel()
        {
            Statistics = new ReconciliationStatistics(this);
        }

        public string GrandAccountName { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidDate))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.FromDate))]
        public string DateFrom { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidDate))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.ToDate))]
        public string DateTo { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BondState))]
        public ReconciliationState State { get; set; } = ReconciliationState.All;

        [Display(ResourceType = typeof(Title), Name = nameof(Title.DisplayOptions))]
        public ReconciliationType Type { get; set; } = ReconciliationType.All;

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Bank))]
        public int AccountingManualId => ManualForm.AccountingManualId;
        public AccountingManualForm ManualForm { get; set; } = new AccountingManualForm();

        public IList<ReconciliationGridRow> ReconciliationGrid { get; set; } = new Collection<ReconciliationGridRow>();

        public ReconciliationStatistics Statistics { get; set; }

        public bool CanSubmit { get; set; }

        public void Validate(ModelState modelState)
        {
            if (DateFrom.ToDateTime() > DateTo.ToDateTime())
                modelState.AddError(m => this.DateFrom, SharedMessages.InvalidDateRange);
        }
        public DepositsAndExpensesWithoutNotice DepositsAndExpensesWithoutNotice { get; set; }
        public IEnumerable<DepositsAndExpensesWithoutNotice> DepositsAndExpensesWithoutNoticeGrid = new HashSet<DepositsAndExpensesWithoutNotice>();
    }

    public class ReconciliationStatistics
    {
        private readonly BankReconciliationReportModel _model;
        public ReconciliationStatistics()
        {

        }
        public ReconciliationStatistics(BankReconciliationReportModel model)
        {
            _model = model;
        }
        public decimal zero = Convert.ToDecimal(0);
        // public decimal BookBalance => _model.ReconciliationGrid.Sum(r => r.Value) ;

        ///////////////////////////////////فحص الخطاء في تسوية مصرفية 18/12/2019
        public decimal BookBalance { get; set; }
        public decimal OutstandingBonds
            => _model?.ReconciliationGrid?/*.Where(r => !r.IsReconciled)*/.Sum(r => r.Credit) ?? 0;
        public decimal OutstandingDeposits
            => _model?.ReconciliationGrid?/*.Where(r => !r.IsReconciled)*/.Sum(r => r.Debt) ?? 0;
        public decimal ExpensesWithoutNotice => DepositsAndExpensesWithoutNotice?.Expenses ??0;
        public decimal DepositsWithoutNotice  => DepositsAndExpensesWithoutNotice?.Deposits??0;
        public decimal EndBalance => _model.ManualForm.Balance ;//+ OutstandingDeposits;
             //=> AdjustedBalance + ExpensesWithoutNotice - DepositsWithoutNotice;// + OutstandingBonds - OutstandingDeposits;
        //=> BookBalance + OutstandingBonds + OutstandingDeposits - ExpensesWithoutNotice - DepositsWithoutNotice;

        public decimal AdjustedBalance
           => BookBalance - OutstandingBonds + OutstandingDeposits + ExpensesWithoutNotice - DepositsWithoutNotice;

        //public decimal EndBalance
        //    => BookBalance - OutstandingBonds + OutstandingDeposits - ExpensesWithoutNotice + DepositsWithoutNotice;

        //public decimal AdjustedBalance
        //   => BookBalance - OutstandingBonds - OutstandingDeposits + ExpensesWithoutNotice + DepositsWithoutNotice;

        public DepositsAndExpensesWithoutNotice DepositsAndExpensesWithoutNotice { get; set; }
    }

    public class ReconciliationGridRow
    {
        public long BillBondId { get; set; }
        public long BillCashDetailId { get; set; }
        public long ReceiptBondId { get; set; }
        public long ReceiptCashDetailId { get; set; }
        public long GovernmentBillCreditId { get; set; }
        public long GovernmentBillDebtId { get; set; }
        public long GovernmentCustodyId { get; set; }
        public long GovernmentCustodyDetailId { get; set; }
        public int PastSuspendedBondId { get; set; }
        public string BondNumber { get; set; }
        public string Type { get; set; }
        public decimal Credit { get; set; }
        public decimal Debt { get; set; }
        public decimal Value => Debt + Credit; // one of them should be zero
        public string Date { get; set; }
        public bool IsReconciled { get; set; }
        public long BillBondDetailId { get; set; }
        public long ReceiptBondDetailId { get; set; }
        public string Statement { get; set; }
        public string Receiver { get; set; }
        //public CanseledType canseledType { get; set; }
    }

    public enum ReconciliationType
    {
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.AllOptions))]
        All = 0,

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BillsOnly))]
        BillsOnly = 1,

        [Display(ResourceType = typeof(Title), Name = nameof(Title.ReceiptsOnly))]
        ReceiptsOnly = 2
    }

    public enum ReconciliationState
    {
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.AllOptions))]
        All = 0,

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Reconciliated))]
        Checked = 1,

        [Display(ResourceType = typeof(Title), Name = nameof(Title.NonReconciliated))]
        Unchecked = 2
    }

    public class DepositsAndExpensesWithoutNotice
    {
        public int? ExpensesWithoutNoticeId { get; set; }
        public int? AccountingManualId => ManualForm.AccountingManualId;
        public string AccountingManualName { get; set; }
        public AccountingManualForm ManualForm { get; set; } = new AccountingManualForm();
        public string Month { get;  set; }// الشهر
        public decimal? Expenses { get; set; }// مصروفات
        public decimal? Deposits { get; set; } //ايداعات
    }
}