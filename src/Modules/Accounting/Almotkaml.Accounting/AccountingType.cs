using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum AccountingType
    {
        [Display(Name = nameof(Phrases.Debt),
            ResourceType = typeof(Phrases))]
        Debt = 1,

        [Display(Name = nameof(Phrases.Credit),
            ResourceType = typeof(Phrases))]
        Credit = 2
    }
}