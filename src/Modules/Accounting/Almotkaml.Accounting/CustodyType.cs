using System.ComponentModel.DataAnnotations;
using Almotkaml.Accounting.Resources;

namespace Almotkaml.Accounting
{
    public enum CustodyType
    {
        [Display(Name = nameof(Phrases.CloseCustody),
            ResourceType = typeof(Phrases))]
        Close = 1,

        [Display(Name = nameof(Phrases.RecoverCustody),
            ResourceType = typeof(Phrases))]
        Recover = 2,
    }
}