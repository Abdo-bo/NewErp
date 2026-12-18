using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.Attributes;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Models
{
    public class DelegationIndexModel
    {
        public IEnumerable<DelegationGridRow> DelegationGrid { get; set; } = new HashSet<DelegationGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

    }

    public class DelegationGridRow
    {
        public int DelegationId { get; set; }
        public string Name { get; set; }
        public string JobNumber { get; set; } // الرقم الوظيفي 
        public JobTypeTransfer JobTypeTransfer { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string SideName { get; set; }
        public string BasicSalary { get; set; }
        public string DegreeNow { get; set; }
        public string Bouns { get; set; }
    }

    public class DelegationFormModel
    {
        public int DelegationId { get; set; }

        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public string Name { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.JobNumber))]
        public string JobNumber { get; set; } // الرقم الوظيفي 


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 3, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.JobType))]
        public JobTypeTransfer JobTypeTransfer { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
       ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateFrom))]
        public string DateFrom { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
       ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateTo))]
        public string DateTo { get; set; }

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
       ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SideName))]
        public string SideName { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.QualificationType))]
        public int? QualificationTypeId { get; set; }
        public IEnumerable<QualificationTypeListItem> QualificationTypeList { get; set; } = new HashSet<QualificationTypeListItem>();

        [RegularExpression(@"^[0-9 -]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DelegationNumber))]
        public string DelegationNumber { get; set; }

        [Date]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionDate))]
        public string DecisionDate { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BasicSalary))]
        public decimal BasicSalary { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DegreeNow))]
        public int? DegreeNow { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
        ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bouns))]
        public int? Bouns { get; set; }
        public bool CanSubmit { get; set; }
    }
}
