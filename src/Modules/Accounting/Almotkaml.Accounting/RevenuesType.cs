using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum RevenuesType
    {
        [Display(Name = nameof(Phrases.Revenues), ResourceType = typeof(Phrases))]
        Revenue = 0,

        [Display(Name = nameof(Phrases.FinancialSupport),ResourceType = typeof(Phrases))]
        FinancialSupport = 1,
    }
}