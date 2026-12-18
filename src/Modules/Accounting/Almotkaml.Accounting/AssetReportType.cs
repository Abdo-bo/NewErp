using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum AssetReportType
    {
        [Display(ResourceType = typeof(Phrases), Name = nameof(Phrases.All))]
        All = 0,

        [Display(ResourceType = typeof(Phrases), Name = nameof(Phrases.New))]
        New = 1,

        [Display(ResourceType = typeof(Phrases), Name = nameof(Phrases.Suspended))]
        Suspended = 2,
    }
}