using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;


namespace Almotkaml.Accounting
{
    public enum DocumentsType
    {
        [Display(Name = nameof(Titles.GovernmentBills),
            ResourceType = typeof(Titles))]
        Bills = 0,

        [Display(Name = nameof(Titles.GovernmentCustodies),
            ResourceType = typeof(Titles))]
        Custodies = 1,

        [Display(Name = nameof(Titles.Entries),
            ResourceType = typeof(Titles))]
        Entries = 2,
    }
}