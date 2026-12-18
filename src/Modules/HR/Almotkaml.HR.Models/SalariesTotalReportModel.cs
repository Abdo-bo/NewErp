using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class SalariesTotalReportModel
    {
        public IEnumerable<SalariesTotalReportGridRow> Grid { get; set; } = new HashSet<SalariesTotalReportGridRow>();

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Month))]
        public int Month { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1950, 2250, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Year ))]
        public int Year { get; set; }
    }
    public class SalariesTotalReportGridRow
    {
        public decimal BasicSalaries { get; set; }
        public decimal SocialSecurityFund { get; set; }
        public decimal CompanyShareSocialSecurity { get; set; }
        public decimal SolidarityFund { get; set; }
        public decimal JihadTax { get; set; }
        public decimal MawadaFund { get; set; }
        public decimal SalariesTotal { get; set; }
        public decimal SalariesNet { get; set; }
        public decimal DeducationTotal { get; set; }
        public int SalariesNumber { get; set; }
        public decimal SafeShareSocialSecurity { get; set; }
        public decimal ContributionInSecurity { get; set; }
        public decimal StampTax { get; set; }
    }

}