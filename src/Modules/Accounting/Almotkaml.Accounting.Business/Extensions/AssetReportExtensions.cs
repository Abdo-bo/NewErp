using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class AssetReportExtensions
    {
        public static IEnumerable<AssetReportGridGroup> ToReportGridGroups(this IEnumerable<AssetGroup> assetGroups, int year)
            => assetGroups.Select(a => new AssetReportGridGroup()
            {
                Grid = a.Assets.ToReportGrid(year),
                FieldColumns = a.AssetGroupFields.ToFieldColumns(),
                AssetGroupName = a.Name,
                AssetsTitle = a.AssetsTitle,
            });

        public static IEnumerable<AssetReportGridRow> ToReportGrid(this IEnumerable<Asset> assets, int year)
            =>
                assets.Select(asset => new { asset, depreciation = asset.GetDepreciation(year) })
                    .Select(t => new AssetReportGridRow()
                    {
                        AssetId = t.asset.AssetId,
                        ShortDescription = t.asset.ShortDescription,
                        PurchaseDate=t.asset.PurchaseDate.FormatToString(),
                        DepreciationRate = t.asset.AssetGroup?.DepreciationRate ?? 0,
                        Cost = t.asset.ActualCost,
                        UseDate = t.asset.UseDate.FormatToString(),
                        PastTotalDepreciationValue = t.asset.PastTotalDepreciationValue??0,
                        IsActive = !t.asset.IsSuspended,
                        DepreciationValue = t.depreciation.Value,
                        TotalDepreciationValue = t.depreciation.TotalValue,
                        TotalRemaining = t.depreciation.TotalRemaining,
                        Number = t.asset.Number,
                        FieldValues = t.asset.AssetFields.ToFieldValues(),
                    });
    }
}