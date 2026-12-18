using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class AssetGroupIndexModel
    {
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public IEnumerable<AssetGroupGridRow> Grid { get; set; } = new HashSet<AssetGroupGridRow>();
    }

    public class AssetGroupGridRow
    {
        public int AssetGroupId { get; set; }
        public string Name { get; set; }
        public int DepreciationRate { get; set; }
        public string DebtAccountName { get; set; }
        public string CreditAccountName { get; set; }
    }

    public class AssetGroupFormModel
    {
        public int AssetGroupId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Name))]
        public string Name { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(0, 100, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.DepreciationRateOutOfRange))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DepreciationRate))]
        public int DepreciationRate { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DebtAccount))]
        public int DebtAccountId => DebtAccount.AccountingManualId;
        public AccountingManualForm DebtAccount { get; set; } = new AccountingManualForm();

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CreditAccount))]
        public int CreditAccountId => CreditAccount.AccountingManualId;
        public AccountingManualForm CreditAccount { get; set; } = new AccountingManualForm();

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AssetsTitle))]
        public string AssetsTitle { get; set; }

        public AssetGroupFieldForm FieldForm { get; set; } = new AssetGroupFieldForm();

        public bool CanSubmit { get; set; }
    }

    public class AssetGroupFieldForm
    {
        public int AssetGroupFieldId { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Name))]
        public string Name { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(0, 10, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.FieldType))]
        public AssetFieldType Type { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Options))]
        public string Options { get; set; }
        public IEnumerable<AssetGroupFieldGridRow> Grid { get; set; } = new HashSet<AssetGroupFieldGridRow>();
    }

    public class AssetGroupFieldGridRow
    {
        public int AssetGroupFieldId { get; set; }
        public string Name { get; set; }
        public AssetFieldType Type { get; set; }
    }
    public class AssetGroupListItem
    {
        public int AssetGroupId { get; set; }
        public string Name { get; set; }
    }
}