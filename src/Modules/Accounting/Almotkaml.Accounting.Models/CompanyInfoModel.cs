using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class CompanyInfoModel
    {
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.ShortName))]
        public string ShortName { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.LongName))]
        public string LongName { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.DivisionInGovernment))]
        public string DivisionInGovernment { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.EnglishName))]
        public string EnglishName { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Phone))]
        public string Phone { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Mobile))]
        public string Mobile { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Email))]
        public string Email { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Address))]
        public string Address { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Website))]
        public string Website { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Logo))]
        public string LogoPath { get; set; }

        public bool CanSubmit { get; set; }
    }
}