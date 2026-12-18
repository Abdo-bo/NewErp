using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class AssetReportModel
    {
        public bool CanCreateEntry { get; set; }
        public IEnumerable<AssetReportGridGroup> Grid { get; set; } = new HashSet<AssetReportGridGroup>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.AssetGroup))]
        public int? AssetGroupId { get; set; }
        public IEnumerable<AssetGroupListItem> AssetGroupList { get; set; } = new HashSet<AssetGroupListItem>();

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0, 3, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AssetReportType))]
        public AssetReportType ReportType { get; set; }

        public long DepreciationEntryId { get; set; }

        public int Year { get; set; }
        public string Date() => new DateTime(Year, 12, 31).FormatToString();
    }

    public class AssetReportGridGroup
    {
        public string AssetGroupName { get; set; }
        public string AssetsTitle { get; set; }
        public IEnumerable<AssetReportGridRow> Grid { get; set; } = new HashSet<AssetReportGridRow>();
        public IEnumerable<AssetGroupFieldColumn> FieldColumns { get; set; } = new HashSet<AssetGroupFieldColumn>();
    }


    public class AssetReportGridRow
    {
        public int AssetId { get; set; }
        public int Number { get; set; }
        public string ShortDescription { get; set; }
        public string PurchaseDate { get; set; }
        public decimal Cost { get; set; }
        public decimal PastTotalDepreciationValue { get; set; }
        public string UseDate { get; set; }
        public int DepreciationRate { get; set; }
        public decimal DepreciationValue { get; set; }
        public decimal TotalDepreciationValue { get; set; }
        public decimal TotalRemaining { get; set; }
        public bool IsActive { get; set; }
        public IList<AssetFieldValue> FieldValues { get; set; } = new List<AssetFieldValue>();
    }

    public class AssetGroupFieldColumn
    {
        public int AssetGroupFieldId { get; set; }
        public string Name { get; set; }
    }

    public class AssetFieldValue
    {
        public int AssetGroupFieldId { get; set; }
        public int AssetId { get; set; }
        public string Value { get; set; }
    }
}