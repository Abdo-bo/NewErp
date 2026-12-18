using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class BalanceSheetModel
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

        public IEnumerable<BalanceSheetGridRow> BalanceSheetGrid { get; set; }
            = new HashSet<BalanceSheetGridRow>();

        public void Validate(ModelState modelState)
        {
            if (AccountingLevelCheckList.All(l => l.IsSelected == false))
                modelState.AddError(m => this.AccountingLevelCheckList, ValidationMessages.NoItemSelected);
        }

    }

    public class BalanceSheetGridRow
    {
        public int LevelId { get; set; }
        public string AssetsNumber { get; set; }
        public string LiabilitiesNumber { get; set; }
        public string AssetsName { get; set; }
        public string LiabilitiesName { get; set; }

        private decimal _debtBalanceLiabilities;

        public decimal DebtBalanceLiabilities
        {
            get { return _debtBalanceLiabilities; }
            set
            {
                if (value >= 0)
                    _debtBalanceLiabilities = value;
                else
                    _creditBalanceLiabilities = Math.Abs(value);
            }
        }

        private decimal _creditBalanceLiabilities;
        public decimal CreditBalanceLiabilities
        {
            get { return _creditBalanceLiabilities; }
            set
            {
                if (value >= 0)
                    _creditBalanceLiabilities = value;
                else
                    _debtBalanceLiabilities = Math.Abs(value);
            }
        }
        private decimal _debtBalanceAssets;

        public decimal DebtBalanceAssets
        {
            get { return _debtBalanceAssets; }
            set
            {
                if (value >= 0)
                    _debtBalanceAssets = value;
                else
                    _creditBalanceAssets = Math.Abs(value);
            }
        }

        private decimal _creditBalanceAssets;
        public decimal CreditBalanceAssets
        {
            get { return _creditBalanceAssets; }
            set
            {
                if (value >= 0)
                    _creditBalanceAssets = value;
                else
                    _debtBalanceAssets = Math.Abs(value);
            }
        }

        public decimal AssetsResult => ResultAssets > 0 ? ResultAssets : Math.Abs(ResultAssets);
        public decimal LiabilitiesResult => ResultLiabilities < 0 ? Math.Abs(ResultLiabilities) : ResultLiabilities;
        private decimal ResultLiabilities => DebtBalanceLiabilities - CreditBalanceLiabilities;
        private decimal ResultAssets => DebtBalanceAssets - CreditBalanceAssets;

    }

}