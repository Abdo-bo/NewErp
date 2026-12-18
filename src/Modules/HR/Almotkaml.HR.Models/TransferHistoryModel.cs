using Almotkaml.Attributes;
using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class TransferHistoryModel
    {
        public IEnumerable<TransferHistoryGridRow> TransferHistoryGrid { get; set; } = new HashSet<TransferHistoryGridRow>();

        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        public int TransferHistoryId { get; set; }

        public int? EmployeeId { get; set; }

        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Center))]
        public string CenterName { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Department))]
        public string DepartmentName { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Division))]
        public string DivisionName { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Unit))]
        public string UnitName { get; set; }


        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.TransferDate))]
        public string Date { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public string EmployeeName { get; set; }
        public bool CanSubmit { get; set; }

        public IEnumerable<DepartmentListItem> DepartmentList { get; set; } = new HashSet<DepartmentListItem>();

        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Department))]
        public int? DepartmentId { get; set; }

        public IEnumerable<DivisionListItem> DivisionList { get; set; } = new HashSet<DivisionListItem>();

        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Division))]
        public int? DivisionId { get; set; }

        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Center))]
        public int? CenterId { get; set; }

        public IEnumerable<CenterListItem> CenterList { get; set; } = new HashSet<CenterListItem>();

        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Position))]
        public int? PositionId { get; set; }

        public IEnumerable<PositionListItem> PositionList { get; set; } = new HashSet<PositionListItem>();

        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Unit))]
        public int? UnitId { get; set; }

        public IEnumerable<UnitListItem> UnitList { get; set; } = new HashSet<UnitListItem>();

    }

    public class TransferHistoryGridRow
    {
        public int TransferHistoryId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int CenterId { get; set; }
        public string CenterName { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public string Date { get; set; }
        public int PositionId { get; set; }
        public string PositionName { get; set; }

    }



}
