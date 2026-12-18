using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IAssetRepository : IRepository<Asset>, ILimitedInDemoRepository
    {
        IEnumerable<Asset> GetAssetsWithGroups();
        IEnumerable<Asset> GetAssetsWithGroups(int assetGroupId);
        IEnumerable<Asset> GetAssetsWithGroupsAndFields();
        Asset GetAssetWithFields(int assetId);
        bool AssetIsUsed(int assetId, DateTime useDate);
        int GetMaxNumber(int assetGroupId);
    }
}