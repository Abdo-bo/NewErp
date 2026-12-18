using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class EmployeeCardReportModel
    {
        public IEnumerable<EmployeeCardReportGridRow> EmployeeCardReportGrid { get; set; } = new HashSet<EmployeeCardReportGridRow>();

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Position))]
        public int? PositionId { get; set; }
        public IEnumerable<PositionListItem> PositionList { get; set; } = new HashSet<PositionListItem>();
        public IEnumerable<NationalityListItem> NationalityList { get; set; } = new HashSet<NationalityListItem>();

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Nationality))]
        public int? NationalityId { get; set; }
        public string ExpireCardDate { get; set; }

    }
    public class EmployeeCardReportGridRow
    {
        public string FullName { get; set; }
        public string NationalityName { get; set; }
        public string IdentificationCardNumber { get; set; }
        public string JobNumber { get; set; }
        public string Position { get; set; }
        public string ExpireCardDate { get; set; }
    }


}