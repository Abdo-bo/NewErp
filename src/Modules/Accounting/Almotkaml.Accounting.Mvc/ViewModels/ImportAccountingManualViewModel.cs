using Almotkaml.Accounting.Mvc.Resources;
using Almotkaml.Resources;
using System.ComponentModel.DataAnnotations;
using ModelStateDictionary = System.Web.Mvc.ModelStateDictionary;

namespace Almotkaml.Accounting.Mvc.ViewModels
{
    public class ImportAccountingManualViewModel
    {
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(ModelTitle), Name = nameof(ModelTitle.BeginRow))]
        public int? BeginRow { get; set; }

        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(ModelTitle), Name = nameof(ModelTitle.EndRow))]
        public int? EndRow { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Models.Resources.Title), Name = nameof(Models.Resources.Title.AccountingManualNumber))]
        public ExcelColumnType Number { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Models.Resources.Title), Name = nameof(Models.Resources.Title.AccountingManualName))]
        public ExcelColumnType Name { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Models.Resources.Title), Name = nameof(Models.Resources.Title.AccountingManualType))]
        public ExcelColumnType DebtOrCredit { get; set; }

        [Display(ResourceType = typeof(Models.Resources.Title), Name = nameof(Models.Resources.Title.FirstTimeBalance))]
        public ExcelColumnType Balance { get; set; }

        [Display(ResourceType = typeof(Models.Resources.Title), Name = nameof(Models.Resources.Title.OldNumber))]
        public ExcelColumnType OldNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1990, 2100, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Year))]
        public int Year { get; set; }

        public bool IsValid(ModelStateDictionary modelState)
        {
            if (Number == Name || Name == DebtOrCredit || Number == DebtOrCredit)
            {
                modelState.AddModelError("Name", ModelMessage.NoSimilarValues);
                modelState.AddModelError("DebtOrCredit", ModelMessage.NoSimilarValues);
                modelState.AddModelError("Number", ModelMessage.NoSimilarValues);
                return false;
            }

            if (BeginRow >= EndRow)
            {
                modelState.AddModelError("BeginRow", @"Out of range");
                return false;
            }

            return true;
        }
    }
}