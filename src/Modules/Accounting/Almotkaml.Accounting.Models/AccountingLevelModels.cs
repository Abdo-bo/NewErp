using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class AccountingLevelModel
    {
        public short AccountingLevelId { get; set; }

        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Digits))]
        public short Digits { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AccountingLevelName))]
        public string Name { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool Confirm { get; set; }
        public IEnumerable<AccountingLevelGridRow> Grid { get; set; } = new HashSet<AccountingLevelGridRow>();
    }

    public class AccountingLevelGridRow
    {
        public short AccountingLevelId { get; set; }
        public string Name { get; set; }
        public short Digits { get; set; }
    }

    public class AccountingLevelListItem
    {
        public short AccountingLevelId { get; set; }
        public string Name { get; set; }
    }
    public class AccountingLevelCheckListItem
    {
        public short AccountingLevelId { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
    }
}