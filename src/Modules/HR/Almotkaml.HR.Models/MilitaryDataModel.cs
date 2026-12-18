using Almotkaml.Resources;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Models
{
    public class MilitaryDataModel
    {
        public int EmployeeId { get; set; }

        
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 2, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AdjectiveMilitary))]
        public AdjectiveMilitary AdjectiveMilitary { get; set; }


        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.MilitaryNumber))]
        public string MilitaryNumber { get; set; }

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Subunit))]
        public string Subunit { get; set; }

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Rank))]
        public string Rank { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.GranduationDate))]
        public string GranduationDate { get; set; }

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.MotherUnit))]
        public string MotherUnit { get; set; }

        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
         ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.College))]
        public string College { get; set; }

        public bool CanSubmit { get; set; }

    }


}
