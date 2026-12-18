using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace Almotkaml.HR.Models
{
    public class SolidarityFundReportModel
    {
        public IEnumerable<SolidarityFundReportGridRow> Grid { get; set; } = new HashSet<SolidarityFundReportGridRow>();

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Month))]
        public int Month { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1950, 2250, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Year))]
        public int Year { get; set; }
    }

    public class SolidarityFundReportGridRow
    {
        public int BankId { get; set; }
        public int BranchId { get; set; }
        public string JobNumber { get; set; }
        public string Name { get; set; }
        public decimal TotalSalary { get; set; }
        public GuaranteeType GuaranteeType { get; set; }
        public decimal EmployeeShare { get; set; }
        public decimal SolidarityFund { get; set; }
        public decimal CompanyShare { get; set; }
        public decimal ShareSum { get; set; }
        public int CostCenterId { get; set; }
        public string CostCenterName { get; set; }
        public string Date { get; set; }
        public string FinancialNumber { get; set; }//الرقم المالي

    }
}