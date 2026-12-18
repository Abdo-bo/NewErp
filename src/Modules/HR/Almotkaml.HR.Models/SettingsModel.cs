using Almotkaml.Resources;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;
using System.Collections.Generic;
using Almotkaml.HR.Domain;
using System.Linq;


namespace Almotkaml.HR.Models
{
    public class SettingsModel
    {

        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        public string TextboxFrom { get; set; }
        
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
     ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        public string TextboxTo { get; set; }

        public string NumberCheck { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
     ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        public int Number { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateSpent))]
        public string Date { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SickVacation))]
        public decimal SickVacation { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
       ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.sickLeave))]
        public decimal SickLeave { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExtraWork))]
        public decimal ExtraWork { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExtraWorkVacation))]
        public decimal ExtraWorkVacation { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SolidarityFund))]
        public decimal SolidarityFund { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeShareAll))]
        public decimal EmployeeShareAll { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeShareReduced))]
        public decimal EmployeeShareReduced { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeShareWithoutReduced))]
        public decimal EmployeeShareWithoutReduced { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeShareReduced35Year))]
        public decimal EmployeeShareReduced35Year { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CompanyShareAll))]
        public decimal CompanyShareAll { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SafeAll))]
        public decimal SafeShareAll { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SafeReducer))]
        public decimal SafeShareReduced { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CompanyShareReduced))]
        public decimal CompanyShareReduced { get; set; }


        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CompanyShareWithoutReduced))]
        public decimal CompanyShareWithoutReduced { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CompanyShareReduced35Year))]
        public decimal CompanyShareReduced35Year { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.JihadTax))]
        public decimal JihadTax { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExemptionTaxOne))]
        public decimal ExemptionTaxOne { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExemptionTaxTwo))]
        public decimal ExemptionTaxTwo { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.IncomeTaxOne))]
        public decimal IncomeTaxOne { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.IncomeTaxTwo))]
        public decimal IncomeTaxTwo { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.StampTax))]
        public decimal StampTax { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Subsistence))]
        public decimal Subsistence { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ChilderPermium))]
        public decimal ChilderPermium { get; set; }



        [Display(ResourceType = typeof(Title), Name = nameof(Title.Saturday))]
        public bool Saturday { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Sunday))]
        public bool Sunday { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Monday))]
        public bool Monday { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Tuesday))]
        public bool Tuesday { get; set; }   
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Wednesday))]
        public bool Wednesday { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Thursday))]
        public bool Thursday { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Friday))]
        public bool Friday { get; set; }
        public bool CanSubmit { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.VacationIncludesHolidays))]
        public bool VacationIncludesHolidays { get; set; }

        [RegularExpression(@"^[. 0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        public decimal Grouplife { get; set; }
        public bool IsSaveReport { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BackUpPath))]
        public string BackUpPath { get; set; }
        public ICollection<GeneralorSinglePremiumList> GeneralorSinglePremium { get; set; } = new HashSet<GeneralorSinglePremiumList>();
        public IList<GeneralorSingleListItems> GeneralorSinglePremiumListItem { get; set; } = new List<GeneralorSingleListItems>();
        public IList<GeneralorSinglePremiumListItem> GeneralorSinglePremiumListItemNew { get; set; } = new List<GeneralorSinglePremiumListItem>();

    }
    public class SettingsReportsModel
    {
        public bool CanSubmit { get; set; }
        public bool PremiumCheck { get; set; }
        public bool IsSaveReport { get; set; }
        public int Col { get; set; }
        public int Row { get; set; }
        public bool StaticOrDynamic { get; set; }
        public IList<PremiumCheckListItem> PremiumCheckBounList { get; set; } = new List<PremiumCheckListItem>();
        public IList<PremiumCheckListItem> PremiumCheckDiscountList { get; set; } = new List<PremiumCheckListItem>();
        public IList<PremiumCheckListItem> PremiumCheckISAdvanceList { get; set; } = new List<PremiumCheckListItem>();
        public IList<PremiumCheckListItemReport> PremiumListReport { get; set; } = new List<PremiumCheckListItemReport>();
        public PremiumAllListItem PremiumAllListItem { get; set; }
        public IList<PremiumAllListItem> PremiumReportGrid { get; set; } = new List<PremiumAllListItem>();
        public IList<SalaryFormReportListItem> SalaryFormReportList { get; set; } = new List<SalaryFormReportListItem>();
        public IList<PremiumCheckListItem> PremiumCheckBounSalaryFormList { get; set; } = new List<PremiumCheckListItem>();
        public IList<PremiumCheckListItem> PremiumCheckDiscountSalaryFormList { get; set; } = new List<PremiumCheckListItem>();
        public IList<PremiumCheckListItem> PremiumCheckISAdvanceSalaryFormList { get; set; } = new List<PremiumCheckListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumReportSalaryFormGrid { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public IList<LocationListItem> LocationList { get; set; } = new List<LocationListItem>();

        //public IList<LocationListItem> LocationList
        //{
        //    get
        //    {
        //        return GetLocationList();
        //    }
        //    set { }
        //}

        public IList<LocationListItem> GetLocationList()
        {
            var locationList = new List<LocationListItem>();
            int count = 0;
            for (var i = 1; i <= Row; i++)
            {
                for (var j = 1; j <= Col; j++)
                {
                    string item = j.ToString() + "-" + i.ToString();
                    locationList.Add(new LocationListItem() { Location = ++count, LocationXY = item, Col = Col, Row = Row });
                }
            }

            return locationList;
        }

    }
    public class SettingsAccountingModel
    {
        public bool CanSubmit { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int Banks { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int CostCenter { get; set; }
        public string CostCenterName { get; set; }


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

        public string BankName
          => AccountingManual.ContainsKey(Banks) ? AccountingManual[Banks] : "";
      
        public IList<AccountingManualListItem> AccountingManualList { get; set; } = new List<AccountingManualListItem>();
        public IEnumerable<AccountingManualGridRow> AccountingManualGrid { get; set; } = new HashSet<AccountingManualGridRow>();
        public IList<SalaryBillItems> AccountsBillList { get; set; } = new List<SalaryBillItems>();
        public IList<AccountsListItem> AccountsListItem { get; set; } = new List<AccountsListItem>(); 
        public IEnumerable<PremiumAccountsGridRow> PremiumAccountsGrid { get; set; } = new HashSet<PremiumAccountsGridRow>();
        public IList<AccountingManualListItem> NewAccountingManualList { get; set; } = new List<AccountingManualListItem>();
        public IEnumerable<CostCenterListItem> CostCenterList { get; set; } = new HashSet<CostCenterListItem>();
        public IList<AccountsSettingsListItem> AccountsSettingsList { get; set; } = new List<AccountsSettingsListItem>();
    }
    public class SettingsFormModel
    {
        public bool CanSubmit { get; set; }
        public SettingsModel SettingsModel { get; set; } = new SettingsModel();
        public SettingsReportsModel SettingsReportsModel { get; set; } = new SettingsReportsModel();
        public SettingsAccountingModel SettingsAccountingModel { get; set; } = new SettingsAccountingModel();
        public IList<PremiumAllListItem> PremiumReportGrid { get; set; } = new List<PremiumAllListItem>();
    }
    public class SalaryFormReportListItem
    {
        public bool IsSelected { get; set; }
        public int ID { get; set; }
        public string Name { get; set; }
        public int? Location { get; set; }
        public string LocationXY { get; set; }
        public SalaryFormReportList SalaryForm { get; set; }
    }

    public class LocationListItem
    {
        public int? Location { get; set; }
        public string LocationXY { get; set; }
        public int Col { get; set; }
        public int Row { get; set; }
    }
}