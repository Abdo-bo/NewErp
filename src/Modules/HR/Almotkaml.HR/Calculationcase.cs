using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR
{
    public enum Calculationcase
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.GroupingWithTotals))]
        GroupingWithTotals = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.singleSalary))]
        singleSalary = 2,
     [Display(ResourceType = typeof(Title), Name = nameof(Title.Extraordinarysalary))]
        Extraordinarysalary = 3

     
    }
}