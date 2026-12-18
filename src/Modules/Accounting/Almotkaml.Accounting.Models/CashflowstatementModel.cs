using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class CashflowstatementModel
    {
        public int CashflowstatementId { get; set; }
        //[Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),Name = nameof(SharedTitles.FromDate))]
        public string DateFrom { get; set; }

        //[Date]
        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.ToDate))]
        public string DateTo { get; set; }


        public int NumberOfColumns { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.UserTitle))]
        public string Titles { get; set; }

        private readonly IEnumerable<int> _columns = new HashSet<int>() { 4, 5, 6, 7, 8, 9, 10 };
        public IEnumerable<int> Columns => _columns;


        //public string Level { get; set; }
        //public bool AfterClose { get; set; }
        public IList<AccountingLevelCheckListItem> AccountingLevelCheckList { get; set; }
            = new List<AccountingLevelCheckListItem>();

        public IEnumerable<CashflowstatementGridRow> CashflowstatementGrid { get; set; }
            = new HashSet<CashflowstatementGridRow>();

        public void Validate(ModelState modelState)
        {
            if (AccountingLevelCheckList.All(l => l.IsSelected == false))
                modelState.AddError(m => this.AccountingLevelCheckList, ValidationMessages.NoItemSelected);
        }
        public IList<CashflowstatementDetailGridRow> DetailGrid { get; set; } = new List<CashflowstatementDetailGridRow>();
        public IList<CashflowstatementDetail> DetailGridRow { get; set; } = new List<CashflowstatementDetail>();
        public CashflowstatementReportModel CashflowstatementReportModel { get; set; } = new CashflowstatementReportModel();

        public IEnumerable<CashflowstatementDetail> GetBudgetDetails
           => DetailGrid.Select(d => new CashflowstatementDetail()
           {
               CashflowstatementDetailId = d.CashflowstatementDetailId,
               Field1 = string.IsNullOrWhiteSpace(d.Rule1) ? d.Field1 : d.Rule1,
               Field2 = string.IsNullOrWhiteSpace(d.Rule2) ? d.Field2 : d.Rule2,
               Field3 = string.IsNullOrWhiteSpace(d.Rule3) ? d.Field3 : d.Rule3,
               Field4 = string.IsNullOrWhiteSpace(d.Rule4) ? d.Field4 : d.Rule4,
               Field5 = string.IsNullOrWhiteSpace(d.Rule5) ? d.Field5 : d.Rule5,
               Field6 = string.IsNullOrWhiteSpace(d.Rule6) ? d.Field6 : d.Rule6,
               Field7 = string.IsNullOrWhiteSpace(d.Rule7) ? d.Field7 : d.Rule7,
               Field8 = string.IsNullOrWhiteSpace(d.Rule8) ? d.Field8 : d.Rule8,
               Field9 = string.IsNullOrWhiteSpace(d.Rule9) ? d.Field9 : d.Rule9,
               Field10 = string.IsNullOrWhiteSpace(d.Rule10) ? d.Field10 : d.Rule10,
               IsRule1 = !string.IsNullOrWhiteSpace(d.Rule1),
               IsRule2 = !string.IsNullOrWhiteSpace(d.Rule2),
               IsRule3 = !string.IsNullOrWhiteSpace(d.Rule3),
               IsRule4 = !string.IsNullOrWhiteSpace(d.Rule4),
               IsRule5 = !string.IsNullOrWhiteSpace(d.Rule5),
               IsRule6 = !string.IsNullOrWhiteSpace(d.Rule6),
               IsRule7 = !string.IsNullOrWhiteSpace(d.Rule7),
               IsRule8 = !string.IsNullOrWhiteSpace(d.Rule8),
               IsRule9 = !string.IsNullOrWhiteSpace(d.Rule9),
               IsRule10 = !string.IsNullOrWhiteSpace(d.Rule10),
               CostCenterId = d.CostCenterId,
               //CostCenterId2 = d.CostCenterId2,
               //CostCenterId3 = d.CostCenterId3,
               //CostCenterId4 = d.CostCenterId4,
               //CostCenterId5 = d.CostCenterId5,
               //CostCenterId6 = d.CostCenterId6,
               //CostCenterId7 = d.CostCenterId7,
               //CostCenterId8 = d.CostCenterId8,
               //CostCenterId9 = d.CostCenterId9,
               //CostCenterId10 = d.CostCenterId10,
           });

        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();
        public int? CostCenterId { get; set; }
        public bool CanSubmit { get; set; }

    }
    public class CashflowstatementDetails
    {
        public int CashflowstatementDetailId { get; private set; }
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Field5 { get; set; }
        public string Field6 { get; set; }
        public string Field7 { get; set; }
        public string Field8 { get; set; }
        public string Field9 { get; set; }
        public string Field10 { get; set; }
        public bool Rule1 { get; set; }
        public bool Rule2 { get; set; }
        public bool Rule3 { get; set; }
        public bool Rule4 { get; set; }
        public bool Rule5 { get; set; }
        public bool Rule6 { get; set; }
        public bool Rule7 { get; set; }
        public bool Rule8 { get; set; }
        public bool Rule9 { get; set; }
        public bool Rule10 { get; set; }
        public int? CostCenterId { get; set; }
        //public CostCenter CostCenter1 { get; set; }
        //public int? CostCenterId2 { get; set; }
        //public CostCenter CostCenter2 { get; set; }
        //public int? CostCenterId3 { get; set; }
        //public CostCenter CostCenter3 { get; set; }
        //public int? CostCenterId4 { get; set; }
        //public CostCenter CostCenter4 { get; set; }
        //public int? CostCenterId5 { get; set; }
        //public CostCenter CostCenter5 { get; set; }
        //public int? CostCenterId6 { get; set; }
        //public CostCenter CostCenter6 { get; set; }
        //public int? CostCenterId7 { get; set; }
        //public CostCenter CostCenter7 { get; set; }
        //public int? CostCenterId8 { get; set; }
        //public CostCenter CostCenter8 { get; set; }
        //public int? CostCenterId9 { get; set; }
        //public CostCenter CostCenter9 { get; set; }
        //public int? CostCenterId10 { get; set; }
        //public CostCenter CostCenter10 { get; set; }
        public int CashflowstatementId { get; internal set; }
        public CashflowstatementModel Cashflowstatement { get; internal set; }
    }
    public class CashflowstatementDetail
    {
        public int CashflowstatementDetailId { get;  set; }
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Field5 { get; set; }
        public string Field6 { get; set; }
        public string Field7 { get; set; }
        public string Field8 { get; set; }
        public string Field9 { get; set; }
        public string Field10 { get; set; }
        public bool IsRule1 { get; set; }
        public bool IsRule2 { get; set; }
        public bool IsRule3 { get; set; }
        public bool IsRule4 { get; set; }
        public bool IsRule5 { get; set; }
        public bool IsRule6 { get; set; }
        public bool IsRule7 { get; set; }
        public bool IsRule8 { get; set; }
        public bool IsRule9 { get; set; }
        public bool IsRule10 { get; set; }
        public int? CostCenterId { get; set; }
        //public CostCenter CostCenter1 { get; set; }
        //public int? CostCenterId2 { get; set; }
        //public CostCenter CostCenter2 { get; set; }
        //public int? CostCenterId3 { get; set; }
        //public CostCenter CostCenter3 { get; set; }
        //public int? CostCenterId4 { get; set; }
        //public CostCenter CostCenter4 { get; set; }
        //public int? CostCenterId5 { get; set; }
        //public CostCenter CostCenter5 { get; set; }
        //public int? CostCenterId6 { get; set; }
        //public CostCenter CostCenter6 { get; set; }
        //public int? CostCenterId7 { get; set; }
        //public CostCenter CostCenter7 { get; set; }
        //public int? CostCenterId8 { get; set; }
        //public CostCenter CostCenter8 { get; set; }
        //public int? CostCenterId9 { get; set; }
        //public CostCenter CostCenter9 { get; set; }
        //public int? CostCenterId10 { get; set; }
        //public CostCenter CostCenter10 { get; set; }
        //public int EstimatedBudgetId { get; internal set; }
        //public EstimatedBudget EstimatedBudget { get; internal set; }
    }
    public class CashflowstatementGridRow
    {
        public int CashflowstatementId { get; set; }
        public int LevelId { get; set; }
        public string ExpenseNumber { get; set; }
        public string RevenueNumber { get; set; }
        public string ExpenseName { get; set; }
        public string RevenueName { get; set; }

        private decimal _debtBalanceRevenues;

        public decimal DebtBalanceRevenues
        {
            get { return _debtBalanceRevenues; }
            set
            {
                if (value >= 0)
                    _debtBalanceRevenues = value;
                else
                    _creditBalanceRevenues = Math.Abs(value);
            }
        }

        private decimal _creditBalanceRevenues;
        public decimal CreditBalanceRevenues
        {
            get { return _creditBalanceRevenues; }
            set
            {
                if (value >= 0)
                    _creditBalanceRevenues = value;
                else
                    _debtBalanceRevenues = Math.Abs(value);
            }
        }
        private decimal _debtBalanceExpense;

        public decimal DebtBalanceExpense
        {
            get { return _debtBalanceExpense; }
            set
            {
                if (value >= 0)
                    _debtBalanceExpense = value;
                else
                    _creditBalanceExpense = Math.Abs(value);
            }
        }

        private decimal _creditBalanceExpense;
        public decimal CreditBalanceExpense
        {
            get { return _creditBalanceExpense; }
            set
            {
                if (value >= 0)
                    _creditBalanceExpense = value;
                else
                    _debtBalanceExpense = Math.Abs(value);
            }
        }

        public decimal ExpenseResult => ResultExpense > 0 ? ResultExpense : Math.Abs(ResultExpense);
        public decimal RevenuesResult => ResultRevenues < 0 ? Math.Abs(ResultRevenues) : ResultRevenues;
        private decimal ResultRevenues => DebtBalanceRevenues - CreditBalanceRevenues;
        private decimal ResultExpense => DebtBalanceExpense - CreditBalanceExpense;

    }
    public class CashflowstatementDetailGridRow
    {
        public int CashflowstatementDetailId { get; set; }
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Field5 { get; set; }
        public string Field6 { get; set; }
        public string Field7 { get; set; }
        public string Field8 { get; set; }
        public string Field9 { get; set; }
        public string Field10 { get; set; }
        public string Rule1 { get; set; }
        public string Rule2 { get; set; }
        public string Rule3 { get; set; }
        public string Rule4 { get; set; }
        public string Rule5 { get; set; }
        public string Rule6 { get; set; }
        public string Rule7 { get; set; }
        public string Rule8 { get; set; }
        public string Rule9 { get; set; }
        public string Rule10 { get; set; }
        public int? CostCenterId { get; set; }
        public int? CostCenterId2 { get; set; }
        public int? CostCenterId3 { get; set; }
        public int? CostCenterId4 { get; set; }
        public int? CostCenterId5 { get; set; }
        public int? CostCenterId6 { get; set; }
        public int? CostCenterId7 { get; set; }
        public int? CostCenterId8 { get; set; }
        public int? CostCenterId9 { get; set; }
        public int? CostCenterId10 { get; set; }
    }
}