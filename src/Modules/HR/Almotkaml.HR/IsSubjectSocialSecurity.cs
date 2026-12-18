
using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum IsSubjectSocialSecurity
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.IsSocialSecurity))]
        IsSocialSecurity = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.IsNotSocialSecurity))]
        IsNotSocialSecurity = 2
    }
}