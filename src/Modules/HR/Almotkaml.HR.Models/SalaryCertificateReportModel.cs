using Almotkaml.HR.Domain;
using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class SalaryCertificateReportModel
    {
        public IEnumerable<SalariesFormReportGridRow> Grid { get; set; } = new HashSet<SalariesFormReportGridRow>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Month))]
        public int? Month { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Year))]
        public int? Year { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        public IList<PremiumCheckListItem> PremiumCheckListItem { get; set; } = new List<PremiumCheckListItem>();
        public IList<PremiumCheckListItemReport> PremiumListReport { get; set; } = new List<PremiumCheckListItemReport>();
        public IList<PremiumAllListItem> PremiumCheckBounList { get; set; } = new List<PremiumAllListItem>();
        public IList<PremiumAllListItem> PremiumCheckDiscountList { get; set; } = new List<PremiumAllListItem>();
        public IList<PremiumAllListItem> PremiumCheckISAdvanceList { get; set; } = new List<PremiumAllListItem>();
        public IList<PremiumAllListItem> PremiumCheckSettingReport { get; set; } = new List<PremiumAllListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumCheckSalaryFormBounList { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumCheckSalaryFormDiscountList { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumCheckSalaryFormISAdvanceList { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumCheckSettingSalaryFormReport { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public decimal BonusesIsNotSubject { get; set; }
        public decimal DiscountsIsNotSubject { get; set; }

    }
    public class SalaryCertificateReportGridRow
    {
        public decimal premiumValue { get; set; }
        public decimal DiscountValue { get; set; }
        public string premiumName { get; set; }
        public string DiscountName { get; set; }

        public string EmployeeName { get; set; }
        public string NationalNumber { get; set; }
        public string Degree { get; set; }
        public int Boun { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal SocialSecurityFund { get; set; }
        public decimal SolidarityFund { get; set; }
        public decimal JihadTax { get; set; }
        public decimal MawadaFund { get; set; }
        public string AdvancePaymentName { get; set; }
        public decimal AdvancePaymentValue { get; set; }
        public decimal SalaryTotal { get; set; }
        public decimal DiscountTotal { get; set; }
        public decimal NetSalary { get; set; }
        public decimal EmployeeShare { get; set; }
        public decimal BasicSalaries { get; set; }                  
        public decimal SickVacation { get; set; }           
        public decimal CompanyShareSocialSecurity { get; set; }    
        public decimal SafeShareSocialSecurity { get; set; }       
        public decimal AccumulatedValue { get; set; }
        public decimal RewindValue { get; set; }                
        public decimal SalariesTotal { get; set; }                 
        public decimal SalariesNet { get; set; }                   
        public decimal DeducationTotal { get; set; }               
        public int SalariesNumber { get; set; }                    
        public decimal ContributionInSecurity { get; set; }        
        public decimal StampTax { get; set; }                       
        public decimal Absence { get; set; }                       
        public decimal Sanction { get; set; }                      
        public decimal OtherDiscount { get; set; }                  
        public decimal IncomeTax { get; set; }                 // ÷—Ì»… «·œŒ·
        public decimal GroupLife { get; set; }                       //«·ÕÌ«… «·Ã„«⁄Ì
        public decimal AdvancePayment { get; set; }               // «·”·›
        public decimal Clamp { get; set; }                      
        public decimal Subsistence { get; set; }                   
        public decimal Premium { get; set; }              
        public decimal TotalOtherDiscounts { get; set; }
        public decimal TotalOtherAdvance { get; set; }
        public decimal TotalOtherBonuses { get; set; }
        public decimal BonusesIsNotSubject { get; set; }
        public decimal DiscountsIsNotSubject { get; set; }
        public decimal Alimony { get; set; }                         // ‰›ﬁ… ‘—⁄Ì…
        public decimal CompanyShare { get; set; }                    //Œ’„ «·ÃÂ… „‰ «·÷„«‰
        public decimal SafeShare { get; set; }                      //Œ’„ «·Œ“«‰… „‰ «·÷„«‰
        public decimal Mwada { get; set; }                        //œ⁄„ ’‰œÊﬁ «·„Êœ…
        public decimal MwadaPaymentValue { get; set; }            //„Ã„Ê⁄ «ﬁ”«ÿ ”·› ’‰œÊﬁ «·„Êœ… «·„” —Ã⁄…
        public decimal LibyanArmyPaymentValue { get; set; }       //„Ã„Ê⁄ «ﬁ”«ÿ ”·› ’‰œÊﬁ «·ÃÌ‘ «··Ì»Ì «·„” —Ã⁄…
        public decimal ExtraWork { get; set; }        //«·⁄„· «·≈÷«›Ì
        public decimal ExtraGeneralValue { get; set; }     //«·“Ì«œ… «·⁄«„… 
        public decimal RewardValue { get; set; } //«·„ﬂ«›¬…
        public decimal ExtraValue { get; set; }
    }

}