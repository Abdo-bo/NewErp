using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class UserActivityModel
    {
        [Date]
        [Required(ErrorMessage = nameof(SharedMessages.IsRequired), ErrorMessageResourceType = typeof(SharedMessages))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.FromDate))]
        public string DateFrom { get; set; }

        [Date]
        [Required(ErrorMessage = nameof(SharedMessages.IsRequired), ErrorMessageResourceType = typeof(SharedMessages))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.ToDate))]
        public string DateTo { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.UserTitle))]
        public int? UserId { get; set; }
        public IEnumerable<UserListItem> UserList { get; set; } = new HashSet<UserListItem>();
        public IEnumerable<UserActivityGridrow> GridRows { get; set; } = new HashSet<UserActivityGridrow>();
    }

    public class UserActivityGridrow
    {
        public long ActivityId { get; set; }
        public string DateTime { get; set; }
        public string UserTitle { get; set; }
        public string Type { get; set; }
    }
}
