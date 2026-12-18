using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Models
{
    public class PromotionSettingModel
    {
        public IEnumerable<PromotionSettingGridRow> Grid { get; set; }= new HashSet<PromotionSettingGridRow>();
            
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public int PromotionSettingId { get; set; }

        //[RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء ادخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.FromDegree))]
        public int FromDegree { get; set; }

        //[RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء ادخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ToDegree))]
        public int ToDegree { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.YearsCount))]
        public int? YearsCount { get; set; }
    }
    public class PromotionSettingGridRow
    {
        public int PromotionSettingId { get; set; }
        public int FromDegree { get; set; }
        public int ToDegree { get; set; }
        public int YearsCount { get; set; }
        //public bool CanEditAndDelete { get; set; }
    }
    public class PromotionSettingListItem
    {
        public int PromotionSettingId { get; set; }
        public int FromDegree { get; set; }
        public int ToDegree { get; set; }
        public int YearsCount { get; set; }
    }


}
