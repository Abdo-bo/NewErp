using Almotkaml.HR.Models.Resources;
using Almotkaml.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class CompanyInfoModel
    {
        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.ShortName))]
        public string ShortName { get; set; }

        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-/]*$", ErrorMessage = "ادخل حروف فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.LongName))]
        public string LongName { get; set; }

        [RegularExpression(@"^[a-zA-Z]+[a-zA-Z-_]*$", ErrorMessage = "الرجاء إدخال حروف إنجليزية فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.EnglishName))]
        public string EnglishName { get; set; }

        [RegularExpression(@"^[0-9 +]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [MaxLength(14, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PhoneNumber))]
        [MinLength(10, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PhoneNumber))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Phone))]
        public string Phone { get; set; }

        [RegularExpression(@"^[0-9 +]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [MaxLength(14, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.MobileNumber))]
        [MinLength(10, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.MobileNumber))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Mobile))]
        public string Mobile { get; set; }

        [RegularExpression(@"^[a-zA-Z]+[a-zA-Z-_@.]*$", ErrorMessage = "الرجاء إدخال حروف إنجليزية فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Email))]
        public string Email { get; set; }

        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Address))]
        public string Address { get; set; }

        [RegularExpression(@"^[a-zA-Z]+[a-zA-Z-_@.]*$", ErrorMessage = "الرجاء إدخال حروف إنجليزية فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Website))]
        public string Website { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Logo))]
        public string LogoPath { get; set; }

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.PayrollUnit))]
        public string PayrollUnit { get; set; }// وحدة المرتبات

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.References))]
        public string References { get; set; }// المراجع 

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.FinancialAuditor))]
        public string FinancialAuditor { get; set; }// المراقب المالي

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.FinancialAffairs))]
        public string FinancialAffairs { get; set; }// الشئون المالية

        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Department))]
        public string Department { get; set; }// القسم

        public bool CanSubmit { get; set; }
    }
}