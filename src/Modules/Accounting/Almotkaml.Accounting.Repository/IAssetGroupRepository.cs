using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IAssetGroupRepository : IRepository<AssetGroup>, ICheckNameExisted
    {
        AssetGroups GetBy(int year);
        AssetGroups GetBy(int year, int assetGroupId);
        AssetGroups GetBy(int year, AssetReportType reportType);
        AssetGroups GetBy(int year, AssetReportType reportType, int assetGroupId);
        IEnumerable<AssetGroup> GetGroupsWithManual();
        AssetGroup GetWithFields(int assetGroupId);
    }
}