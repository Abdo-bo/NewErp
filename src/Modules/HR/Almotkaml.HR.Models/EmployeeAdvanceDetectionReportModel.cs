using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class EmployeeAdvanceDetectionReportModel
    {
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Month))]
        public int MonthWithEmployee { get; set; }
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1950, 2250, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Year))]
        public int YearWithEmployee { get; set; }
        public IEnumerable<EmployeeAdvanceDetectionReportGridRow> Grid { get; set; } =
            new HashSet<EmployeeAdvanceDetectionReportGridRow>();
        public int EmployeeId { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.NameAdvanse))]
        public int AdvanseNameID { get; set; }
        public IEnumerable<AdvanseNameListItem> AdvanseNameList { get; set; } = new HashSet<AdvanseNameListItem>();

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
    public class EmployeeAdvanceDetectionReportGridRow
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string JobNumber { get; set; }
        public string Date { get; set; }
        public decimal Value { get; set; }
        public decimal Rest { get; set; }
        public decimal InstallmentValue { get; set; }
        public string DeductionDate { get; set; }
        public int CostCenterId { get; set; }
        public string CostCenterName { get; set; }
        public string PremiumumName { get; set; }
    }
}
