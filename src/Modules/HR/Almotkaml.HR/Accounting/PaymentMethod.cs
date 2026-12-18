using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum PaymentMethod
    {
        [Display(Name = nameof(Title.Cash),
            ResourceType = typeof(Title))]
        Cash = 1,

        [Display(Name = nameof(Title.Bond),
            ResourceType = typeof(Title))]
        Bond = 2,
    }
    public enum CustodyType
    {        
        Close = 1,        
        Recover = 2,
    }
}