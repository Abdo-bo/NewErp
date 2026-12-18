using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum ReportType
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AbsenceReport))]
        AbsenceReport = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SanctionReport))]
        SanctionReport = 2,
    }
}
