using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class SalariesSubundedReportModel
    {
        public IEnumerable<SalariesSubundedReportGridRow> Grid { get; set; } = new HashSet<SalariesSubundedReportGridRow>();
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

    public class SalariesSubundedReportGridRow
    {
        public string TafKeet { get; set; }
        public string IsclodseMessage { get; set; }
        public string DateSubsended { get; set; }
        public string dateSalary { get; set; }
        public bool Isubsended { get; set; }
        public bool SubsendedStatus { get; set; }
        public string SubsendedNote { get; set; }
        public string MonthDate { get; set; }
        public decimal SalaryTotal { get; set; }
        public string DateSalary { get; set; }
        public int BankBranchId { get; set; }
        public int BankId { get; set; }
        public string JobNumber { get; set; }
        public string EmployeeID { get; set; }
        public decimal FinalSalary { get; set; }
        public decimal BasicSalary { get; set; }      
        public decimal NetSalary { get; set; }     
        public string SecurityNumber { get; set; }
        public string FinancialNumber { get; set; }    
        public string BondNumber { get; set; }
        public string EmployeeName { get; set; }  
        public string BankName { get; set; }
        public decimal FinalySalary { get; set; }
        public string BankBranchName { get; set; }
        public string NationalNumber { get; set; }  
        public string CenterName { get; set; }
        
    }
}