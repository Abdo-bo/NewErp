using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum DocumentType
    {
        [Display(Name = nameof(Phrases.AllOptions),
            ResourceType = typeof(Phrases))]
        All = 0,

        [Display(Name = nameof(Phrases.Cash),
            ResourceType = typeof(Phrases))]
        Cash = 1,

        [Display(Name = nameof(Phrases.Bond),
            ResourceType = typeof(Phrases))]
        Bond = 2,
    }
}