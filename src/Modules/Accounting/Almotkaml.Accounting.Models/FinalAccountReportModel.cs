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
    public class FinalAccountReportModel : IValidatable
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

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int BaseAccountId { get; set; }
        public string BaseAccount { get; set; }
        public IEnumerable<AccountingManualListItem> BaseAccounts { get; set; } = new HashSet<AccountingManualListItem>();

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
           , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int BankAccountId { get; set; }
        public string BankAccount { get; set; }
        public decimal BankAccountFirstDebt { get; set; }
        public decimal BankAccountFirstCredit { get; set; }
        public decimal DebtResult => Result > 0 ? Result : 0;
        public decimal CreditResult => Result < 0 ? Math.Abs(Result) : 0;
        private decimal Result => FinalAccountGrid?.Sum(f=>f.DebtBalance) + BankAccountFirstDebt - (FinalAccountGrid?.Sum(f => f.CridtBalance) + BankAccountFirstCredit) ?? 0;

        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();

        public IEnumerable<FinalAccountGridRow> FinalAccountGrid { get; set; }= new HashSet<FinalAccountGridRow>();

        public void Validate(ModelState modelState)
        {

        }

    }

    public class FinalAccountGridRow
    {
        public int LevelId { get; set; }
        public int BankAccountId { get; set; }
        public string BankAccount { get; set; }
        public int BaseAccountId { get; set; }
        public string BaseAccount { get; set; }
        public int AccountId { get; set; }
        public string Number { get; set; }
        public string AccountName { get; set; }
        public decimal DebtBalance { get; set; }
        public decimal CridtBalance { get; set; }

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