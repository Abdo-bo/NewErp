using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum EntryState
    {
        [Display(Name = nameof(Phrases.AllOptions),
            ResourceType = typeof(Phrases))]
        All = 0,

        [Display(Name = nameof(Phrases.Deported),
            ResourceType = typeof(Phrases))]
        Deported = 1,

        [Display(Name = nameof(Phrases.UnDeported),
            ResourceType = typeof(Phrases))]
        UnDeported = 2,
    }
}