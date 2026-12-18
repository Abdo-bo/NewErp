using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum PaymentType
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.PayOfCheck))]
        Check = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.PayOfCash))]
        Cash = 2
    }
}