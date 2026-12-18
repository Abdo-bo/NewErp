using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class AssetIndexModel
    {
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public int? AssetGroupId { get; set; }
        public IEnumerable<AssetGroupListItem> AssetGroupList { get; set; } = new HashSet<AssetGroupListItem>();
        public IEnumerable<AssetGridGroup> GridGroups { get; set; } = new HashSet<AssetGridGroup>();
    }

    public class AssetGridGroup
    {
        public string AssetGroupName { get; set; }
        public string AssetsTitle { get; set; }
        public IEnumerable<AssetGridRow> Grid { get; set; } = new HashSet<AssetGridRow>();
        public IEnumerable<AssetGroupFieldColumn> FieldColumns { get; set; }
    }

    public class AssetGridRow
    {
        public int AssetId { get; set; }
        public int Number { get; set; }
        public string GroupName { get; set; }
        public string ShortDescription { get; set; }
        public string UseDate { get; set; }
        public decimal Cost { get; set; }
        public bool IsActive { get; set; }
        public IList<AssetFieldValue> FieldValues { get; set; } = new List<AssetFieldValue>();
    }
    public class AssetFormModel : IValidatable
    {
        public bool CanSubmit { get; set; }
        public int Number { get; set; }
        public string AssetsTitle { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Field))]
        public string ShortDescription { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.UseDate))]
        public string UseDate { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.PurchaseDate))]
        public string PurchaseDate { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Cost))]
        public decimal Cost { get; set; }

        [Range(1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.PastTotalDepreciationValue))]
        public decimal? PastTotalDepreciationValue { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int CostCenterId
        {
            get { return CostCenterList.Count == 1 ? CostCenterList.First().CostCenterId : _costCenterId; }
            set { _costCenterId = value; }
        }
        private int _costCenterId;
        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();


        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AssetGroup))]
        public int AssetGroupId { get; set; }
        public IEnumerable<AssetGroupListItem> AssetGroupList { get; set; } = new HashSet<AssetGroupListItem>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.IsSuspended))]
        public bool IsSuspended { get; set; }


        private string _suspentionNote;
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SuspentionNote))]
        public string SuspentionNote
        {
            get { return IsSuspended ? _suspentionNote : null; }
            set { _suspentionNote = value; }
        }


        private string _suspensionDate;

        [Display(ResourceType = typeof(Title), Name = nameof(Title.SuspensionDate))]
        public string SuspensionDate
        {
            get { return IsSuspended ? _suspensionDate : null; }
            set { _suspensionDate = value; }
        }

        public IList<AssetFieldForm> AssetFieldForms { get; set; } = new List<AssetFieldForm>();

        public void Validate(ModelState modelState)
        {
            if (!IsSuspended)
                return;

            if (SuspensionDate?.ToNullableDateTime() == null)
                modelState.AddError(m => this.SuspensionDate, ValidationMessages.SuspensionDateIsInvalid);

            if (string.IsNullOrWhiteSpace(SuspentionNote))
                modelState.AddError(m => this.SuspentionNote, ValidationMessages.SuspensionNoteIsInvalid);
        }
    }

    public class AssetFieldForm
    {
        public int AssetGroupFieldId { get; set; }
        public string Name { get; set; }
        public AssetFieldType Type { get; set; }
        public string Value { get; set; }
        public string Options { get; set; }
        public IEnumerable<AssetFieldOption> OptionsToList() => Options.Split(',').Select(o => new AssetFieldOption()
        {
            Option = o
        });
    }

    public class AssetFieldOption
    {
        public string Option { get; set; }
    }
}