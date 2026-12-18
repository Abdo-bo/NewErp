using Almotkaml.Resources;
using Almotkaml.HR.EntityCore.Resource;
using System.ComponentModel.DataAnnotations;
using ModelStateDictionary = System.Web.Mvc.ModelStateDictionary;
using System.Collections.Generic;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Mvc.ViewModels
{
    public class CheckExcelModel
    {

        public IEnumerable<ChckEmployeeByExcelGridRow> IMPORTGRID { get; set; } = new HashSet<ChckEmployeeByExcelGridRow>();
        public IEnumerable<ChckEmployeeByExcelGridRow1> IMPORTGRID1 { get; set; } = new HashSet<ChckEmployeeByExcelGridRow1>();
        public IEnumerable<ChckEmployeeByExcelGridRow1> IMPORTGRID2 { get; set; } = new HashSet<ChckEmployeeByExcelGridRow1>();

        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.BeginRow))]
        public int? BeginRow { get; set; }

      
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.EndRow))]
        public int? EndRow { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.JobNumber))]
        public ExcelColumnType jobNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.ArabicFullName))]
        public ExcelColumnType ArabicFullName { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.financialnumberMinistry))]
        public ExcelColumnType financialnumberMinistry { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.financialnumberMinistry))]
        public ExcelColumnType BasicSalary { get; set; }

        //[Display(ResourceType = typeof(Models.Resources.Title), Name = nameof(Shared.Resources.Title.FirstTimeBalance))]
        //public ExcelColumnType Balance { get; set; }

        //[Display(ResourceType = typeof(Models.Resources.Title), Name = nameof(Models.Resources.Title.OldNumber))]
        //public ExcelColumnType OldNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1990, 2100, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Year))]
        public int Year { get; set; }
        public bool IsValid(ModelStateDictionary modelState)
        {
            //if (Number == Name || Name == DebtOrCredit || Number == DebtOrCredit)
            //{
            //    modelState.AddModelError("Name", ModelMessage.NoSimilarValues);
            //    modelState.AddModelError("DebtOrCredit", ModelMessage.NoSimilarValues);
            //    modelState.AddModelError("Number", ModelMessage.NoSimilarValues);
            //    return false;
            //}
            if (BeginRow >= EndRow)
            {
                modelState.AddModelError("BeginRow", @"Out of range");
                return false;
            }
            return true;
        }
        public class ChckEmployeeByExcelGridRow
        {
            public string JobNumber { get; set; }
            public string  financialnumberMinistry { get; set; }
            public string ArabicFullName { get; set; }
            public string BasicSalary { get; set; }
        }
        public class ChckEmployeeByExcelGridRow1
        {
            public string JobNumber { get; set; }
            public string  financialnumberMinistry { get; set; }
            public string ArabicFullName { get; set; }
            public string BasicSalary { get; set; }
        }
    }
 
}