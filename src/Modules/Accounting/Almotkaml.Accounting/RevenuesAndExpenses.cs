using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum RevenuesAndExpenses
    {
        [Display(Name = nameof(Phrases.AllOptions),
            ResourceType = typeof(Phrases))]
        Both = 0,

        [Display(Name = nameof(Phrases.Revenues),
            ResourceType = typeof(Phrases))]
        Revenues = 1,

        [Display(Name = nameof(Phrases.Expenses),
            ResourceType = typeof(Phrases))]
        Expenses = 2
    }
}