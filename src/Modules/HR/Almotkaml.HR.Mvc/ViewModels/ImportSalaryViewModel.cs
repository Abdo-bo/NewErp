using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;
using ModelStateDictionary = System.Web.Mvc.ModelStateDictionary;

namespace Almotkaml.HR.Mvc.ViewModels
{
    public class ImportAbsenceViewModel
    {

        public IEnumerable<ImportAbsenceGridRow> IMPORTGRID { get; set; } = new HashSet<ImportAbsenceGridRow>();

        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.BeginRow))]
        public int? BeginRow { get; set; }


        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.EndRow))]
        public int? EndRow { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.JobNumber))]
        public ExcelColumnType JobNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.ArabicFullName))]
        public ExcelColumnType ArabicFullName { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.financialnumberMinistry))]
        public ExcelColumnType FinancialnumberMinistry { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AbsenceDays))]
        public ExcelColumnType AbsenceDay { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Absence))]
        public ExcelColumnType AbsenceType { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DeductionMonth))]
        public int DeductionMonth { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1990, 2100, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DeductionYear))]
        public int DeductionYear { get; set; }
        public bool IsValid(ModelStateDictionary modelState)
        {
            if (BeginRow >= EndRow)
            {
                modelState.AddModelError("BeginRow", @"Out of range");
                return false;
            }
            return true;
        }

    }
    public class ImportAbsenceGridRow
    {
        public string JobNumber { get; set; }
        public string FinancialnumberMinistry { get; set; }
        public string ArabicFullName { get; set; }
        public string AbsenceDay { get; set; }
        public string DeductionMonth { get; set; }
        public string DeductionYear { get; set; }
        public string AbsenceType { get; set; }
    }
    public class ImportAbsenceGridRow1
    {
        public string JobNumber { get; set; }
        public string FinancialnumberMinistry { get; set; }
        public string ArabicFullName { get; set; }
        public string AbsenceDay { get; set; }
        public string DeductionMonth { get; set; }
        public string DeductionYear { get; set; }
    }
}