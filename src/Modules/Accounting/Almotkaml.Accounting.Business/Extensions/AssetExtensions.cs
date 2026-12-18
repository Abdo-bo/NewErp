using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class AssetExtensions
    {
        public static IEnumerable<AssetGridGroup> ToGridGroup(this IEnumerable<AssetGroup> assetGroups)
            => assetGroups.Select(a => new AssetGridGroup()
            {
                AssetGroupName = a.Name,
                FieldColumns = a.AssetGroupFields.ToFieldColumns(),
                Grid = a.Assets.ToGrid(),
                AssetsTitle = a.AssetsTitle,
            });

        public static IEnumerable<AssetGridRow> ToGrid(this IEnumerable<Asset> assets)
            => assets.Select(a => new AssetGridRow()
            {
                AssetId = a.AssetId,
                Cost = a.Cost,
                GroupName = a.AssetGroup?.Name,
                UseDate = a.UseDate.FormatToString(),
                IsActive = !a.IsSuspended,
                ShortDescription = a.ShortDescription,
                Number = a.Number,
                FieldValues = a.AssetFields.ToFieldValues()
            });

        public static IEnumerable<AssetGroupFieldColumn> ToFieldColumns(
            this IEnumerable<AssetGroupField> assetGroupFields)
            => assetGroupFields.Select(f => new AssetGroupFieldColumn()
            {
                Name = f.Name,
                AssetGroupFieldId = f.AssetGroupFieldId
            });

        public static IList<AssetFieldValue> ToFieldValues(this IEnumerable<AssetField> assetFields)
            => assetFields.Select(f => new AssetFieldValue()
            {
                Value = f.Value,
                AssetGroupFieldId = f.AssetGroupFieldId,
                AssetId = f.AssetId
            }).ToList();
    }
}