using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum PromotionStatus
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Unknown))]
        Unknown = 0,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Promotion))]
        Promotion = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Settlement1))]
        Settlement = 2,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExtraordinaryPromotion))]
        ExtraordinaryPromotion = 3,


    }
}