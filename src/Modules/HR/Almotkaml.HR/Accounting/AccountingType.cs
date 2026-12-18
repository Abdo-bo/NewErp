using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum AccountingType
    {
        [Display(Name = nameof(Titles.Debt),
            ResourceType = typeof(Titles))]
        Debt = 1,

        [Display(Name = nameof(Titles.Credit),
            ResourceType = typeof(Titles))]
        Credit = 2
    }
}