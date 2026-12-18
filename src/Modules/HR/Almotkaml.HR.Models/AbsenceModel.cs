using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Models
{
    public class AbsenceModel
    {
        public IEnumerable<AbsenceGridRow> AbsenceGrid { get; set; } = new HashSet<AbsenceGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public int AbsenceId { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 31, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.DaysInMonth))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AbsenceDays))]
        public int AbsenceDay { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 2, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.Absence))]
        public AbsenceType AbsenceType { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Date))]
        public string Date { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DeductionMonth))]
        public int? DeductionMonth { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1950, 2250, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DeductionYear))]
        public int? DeductionYear { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Note { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        public bool CanSubmit { get; set; }
        public IEnumerable<ImportAbsenceGridRow> ImportAbsenceGrid { get; set; } = new HashSet<ImportAbsenceGridRow>();
    }

    public class AbsenceGridRow
    {
        public int AbsenceId { get; set; }
        public int AbsenceDay { get; set; }

        public AbsenceType AbsenceType { get; set; }
        public string Date { get; set; }
        //public string DateTo { get; set; }
        public string Note { get; set; }
    }
    public class ImportAbsenceGridRow
    {
        public int EmployeeId { get; set; }
        public string JobNumber { get; set; }
        public string ArabicFullName { get; set; }
        public string FinancialnumberMinistry { get; set; }
        public string AbsenceDay { get; set; }
        public string DeductionMonth { get; set; }
        public string DeductionYear { get; set; }
        public string AbsenceType { get; set; }
    }

}