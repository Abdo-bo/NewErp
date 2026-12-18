using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum DepartmentStatus
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Unknown))]
        Unknown = 0,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Department1))]
        Department = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Office))]
        Office = 2,
    

    }
}