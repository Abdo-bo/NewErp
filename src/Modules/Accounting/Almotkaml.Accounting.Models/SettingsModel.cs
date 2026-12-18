using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class SettingsModel
    {
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Revenues))]
        public int Revenues { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Treasuries))]
        public int Treasuries { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.PastYearsEarnsAndLosses))]
        public int PastYearsEarnsAndLosses { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Expenses))]
        public int Expenses { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Assets))]
        public int Assets { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Liabilities))]
        public int Liabilities { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EarnsAndLosses))]
        public int EarnsAndLosses { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CustodiesAccount))]
        public int Custodies { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Banks))]
        public int Banks { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.GovernmentShapeBill))]
        public bool GovernmentShapeBill { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.SingleAnalyticalLevel))]
        public bool SingleAnalyticalLevel { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BillTaxRate))]
        public decimal BillTaxRate { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.TaxAccount))]
        public int TaxAccount { get; set; }

        // add by ali alherbade 09-07-2019 ضريبة الدمغة
        [Display(ResourceType = typeof(Title), Name = nameof(Title.StampTax))]
        public decimal StampTax { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.StampTaxAccount))]
        public int StampTaxAccount { get; set; }

        private Dictionary<int, string> _accountingManual;
        private Dictionary<int, string> AccountingManual
        {
            get
            {
                if (_accountingManual?.Any() ?? false)
                    return _accountingManual;

                _accountingManual = AccountingManualGrid
                    .ToDictionary(a => a.AccountingManualId, a => a.ToString());

                return _accountingManual;
            }
        }

        public string BanksName
            => AccountingManual.ContainsKey(Banks) ? AccountingManual[Banks] : "";
        public string EarnsAndLossesName
            => AccountingManual.ContainsKey(EarnsAndLosses) ? AccountingManual[EarnsAndLosses] : "";
        public string ExpensesName
            => AccountingManual.ContainsKey(Expenses) ? AccountingManual[Expenses] : "";
        public string PastYearsEarnsAndLossesName
            => AccountingManual.ContainsKey(PastYearsEarnsAndLosses) ? AccountingManual[PastYearsEarnsAndLosses] : "";
        public string TreasuriesName
            => AccountingManual.ContainsKey(Treasuries) ? AccountingManual[Treasuries] : "";
        public string RevenuesName
            => AccountingManual.ContainsKey(Revenues) ? AccountingManual[Revenues] : "";
        public string AssetsName
           => AccountingManual.ContainsKey(Assets) ? AccountingManual[Assets] : "";
        public string LiabilitiesName
           => AccountingManual.ContainsKey(Liabilities) ? AccountingManual[Liabilities] : "";

        public string CustodiesName
            => AccountingManual.ContainsKey(Custodies) ? AccountingManual[Custodies] : "";

        public string TaxName
            => AccountingManual.ContainsKey(TaxAccount) ? AccountingManual[TaxAccount] : "";

        public string StampTaxName
            => AccountingManual.ContainsKey(StampTaxAccount) ? AccountingManual[StampTaxAccount] : "";

        public IEnumerable<AccountingManualGridRow> AccountingManualGrid { get; set; }
            = new HashSet<AccountingManualGridRow>();

        private short _maxDigitis;

        private short MaxDigits
        {
            get
            {
                if (_maxDigitis > 0)
                    return _maxDigitis;

                _maxDigitis = (short)AccountingManualGrid.Max(g => g.Number.Length);

                return _maxDigitis;
            }
        }

        public bool IsAnalytical(string number) => number != null && number.Length == MaxDigits;

        public bool CanSubmit { get; set; }
    }
}