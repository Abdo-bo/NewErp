using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Accounting.Mvc.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.ComponentModel.DataAnnotations;
using Almotkaml.Accounting.Models;
using ModelStateDictionary = System.Web.Mvc.ModelStateDictionary;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Mvc.ViewModels
{
    public class PastSuspendedBondViewModel
    {
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(ModelTitle), Name = nameof(ModelTitle.BeginRow))]
        public int BeginRow { get; set; }

        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(ModelTitle), Name = nameof(ModelTitle.EndRow))]
        public int? EndRow { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public ExcelColumnType BondNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int BankAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public ExcelColumnType Note { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public ExcelColumnType Value { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Date))]
        public ExcelColumnType Date { get; set; }


        //public bool IsValid(ModelStateDictionary modelState)
        //{
        //    if (BondNumber == BondNumber)
        //    {
        //        modelState.AddModelError("BondNumber", ModelMessage.NoSimilarValues);

        //        return false;
        //    }

        //    if (BeginRow >= EndRow)
        //    {
        //        modelState.AddModelError("BeginRow", @"Out of range");
        //        return false;
        //    }

        //    return true;
        //}
    }
}