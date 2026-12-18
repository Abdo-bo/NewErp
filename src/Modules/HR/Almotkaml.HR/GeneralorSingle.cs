using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum GeneralorSingle
    {
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Single))]
        Single = 1,
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.General))]
        General = 2
    }
}