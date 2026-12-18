using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class AssetGroupExtensions
    {
        public static IEnumerable<AssetGroupListItem> ToList(this IEnumerable<AssetGroup> assetGroups)
            => assetGroups.Select(a => new AssetGroupListItem()
            {
                Name = a.Name,
                AssetGroupId = a.AssetGroupId,
            });

        public static IEnumerable<AssetGroupGridRow> ToGrid(this IEnumerable<AssetGroup> assetGroups)
            => assetGroups.Select(a => new AssetGroupGridRow()
            {
                Name = a.Name,
                AssetGroupId = a.AssetGroupId,
                DepreciationRate = a.DepreciationRate,
                DebtAccountName = a.DebtAccount?.Name,
                CreditAccountName = a.CreditAccount?.Name
            });

        public static IEnumerable<AssetGroupFieldGridRow> ToGrid(this IEnumerable<AssetGroupField> assetGroupFields)
            => assetGroupFields.Select(a => new AssetGroupFieldGridRow()
            {
                Name = a.Name,
                Type = a.Type,
                AssetGroupFieldId = a.AssetGroupFieldId
            });
    }
}