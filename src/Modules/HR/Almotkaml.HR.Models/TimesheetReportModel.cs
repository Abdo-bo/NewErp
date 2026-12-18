using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class TimesheetReportModel
    {
        public IEnumerable<TimesheetReportGridRow> Grid { get; set; } = new HashSet<TimesheetReportGridRow>();
        public IEnumerable<DepartmentListItem> DepartmentList { get; set; } = new HashSet<DepartmentListItem>();
        public IEnumerable<CenterListItem> CenterList { get; set; } = new HashSet<CenterListItem>();
        public IEnumerable<UnitListItem> UnitList { get; set; } = new HashSet<UnitListItem>();
        public IEnumerable<DivisionListItem> DivisionList { get; set; } = new HashSet<DivisionListItem>();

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

        [Display(ResourceType = typeof(Title),         Name = nameof(Title.Department))]
        public int? DepartmentId { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int? CenterId { get; set; }
        
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Unit))]
        public int? UnitId { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Division))]
        public int? DivisionId { get; set; }

    }

    public class TimesheetReportGridRow
    {
      
        public string JobNumber { get; set; }
        public string Name { get; set; }
        public decimal? TotalSalary { get; set; }      
        public int CostCenterId { get; set; }
        public string CostCenterName { get; set; }   
        public string FinancialNumber { get; set; }//الرقم المالي
        public string NationalNumber { get; set; }
        public decimal AbsenceValue { get; set; }
        public decimal SanctionValue { get; set; }
        public decimal SickVacationValue { get; set; }
    }
}