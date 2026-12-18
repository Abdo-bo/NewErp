using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class AssetRepository : Repository<Asset>, IAssetRepository
    {
        private AccountingDbContext Context { get; }
        internal AssetRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<Asset> GetAssetsWithGroups() => Context.Assets
            .Include(a => a.AssetGroup)
            .Include(a => a.CostCenter)
            .OrderBy(a => a.AssetGroupId)
            .ThenBy(a => a.Number)
            .ThenBy(a => a.UseDate);

        public IEnumerable<Asset> GetAssetsWithGroups(int assetGroupId) => Context.Assets
            .Include(a => a.AssetGroup)
            .Include(a => a.CostCenter)
            .Where(a => a.AssetGroupId == assetGroupId)
            .OrderBy(a => a.AssetGroupId)
            .ThenBy(a => a.Number)
            .ThenBy(a => a.UseDate);

        public IEnumerable<Asset> GetAssetsWithGroupsAndFields() => Context.Assets
            .Include(a => a.AssetGroup)
            .Include(a => a.CostCenter)
            .Include(a => a.AssetFields)
            .ThenInclude(a => a.AssetGroupField)
            .OrderBy(a => a.AssetGroupId)
            .ThenBy(a => a.Number)
            .ThenBy(a => a.UseDate);

        public Asset GetAssetWithFields(int assetId) => Context.Assets
            .Include(a => a.AssetGroup)
            .Include(a => a.AssetFields)
            .FirstOrDefault(a => a.AssetId == assetId);

        public bool AssetIsUsed(int assetId, DateTime useDate) => Context.Entries
            .Any(e => e.Date.Year >= useDate.Year && e.Type == EntryType.Depreciation);

        public int GetMaxNumber(int assetGroupId) => Context.Assets
            .Where(a => a.AssetGroupId == assetGroupId)
            .Max(a => a.Number) + 1;
    }
}