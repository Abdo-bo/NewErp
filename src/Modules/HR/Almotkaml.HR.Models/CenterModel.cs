using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class CenterModel
    {
        public IEnumerable<CenterGridRow> CenterGrid { get; set; } = new HashSet<CenterGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public int CenterId { get; set; }

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Center))]
        public string Name { get; set; }
            
        public IEnumerable<CostCenterListItem> CostCenterList { get; set; } = new HashSet<CostCenterListItem>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int? CostCenterId { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();

    }
    public class CenterGridRow
    {
        public int CenterId { get; set; }
        public string Name { get; set; }
        public string CostCenterName { get; set; }
        public string EmployeeName { get; set; }
        public int? EmployeeId { get; set; }
    }
    public class CenterListItem
    {
        public int CenterId { get; set; }
        public string Name { get; set; }
    }
    public class CostCenterListItem
    {
        public int CostCenterId { get; set; }
        public string Name { get; set; }
    }


}