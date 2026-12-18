using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR
{
    public enum ClampDegree
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Unknown))]
        Unknown = 0,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Seven))]
        Seven = 7,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Nine))]
        Nine = 9,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.TenA))]
        TenA = 10,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.TenB))]
        TenB = 11,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Eleven))]
        Eleven = 12,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Twelve))]
        Twelve = 13,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ThirteenA))]
        ThirteenA = 14,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ThirteenB))]
        ThirteenB = 15,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.FourteenA))]
        FourteenA = 16,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.FourteenB))]
        FourteenB = 17,
    }
}