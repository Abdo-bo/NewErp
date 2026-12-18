using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class RevenuesAndExpensesReportModel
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
        public bool AfterClose { get; set; }
        public IList<AccountingLevelCheckListItem> AccountingLevelCheckList { get; set; }
            = new List<AccountingLevelCheckListItem>();

        public IEnumerable<RevenuesAndExpensesGridRow> RevenuesAndExpensesGrid { get; set; }
            = new HashSet<RevenuesAndExpensesGridRow>();

        public void Validate(ModelState modelState)
        {
            if (AccountingLevelCheckList.All(l => l.IsSelected == false))
                modelState.AddError(m => this.AccountingLevelCheckList, ValidationMessages.NoItemSelected);
        }

    }

    public class RevenuesAndExpensesGridRow
    {
        public int? LevelId { get; set; }
        public int BaseAccountId { get; set; }
        public string BaseAccount { get; set; }
        public string ExpenseNumber { get; set; }
        public string RevenueNumber { get; set; }
        public int? ExpenseId { get; set; }
        public string ExpenseName { get; set; }
        public int RevenueId { get; set; }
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



}