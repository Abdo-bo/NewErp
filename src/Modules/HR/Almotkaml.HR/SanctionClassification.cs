using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum SanctionClassification
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AdministrativeSanction))]
        AdministrativeSanction = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.FinancialSanction))]
        FinancialSanction = 2,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AttentionSanction))]
        AttentionSanction = 3,
    }
}