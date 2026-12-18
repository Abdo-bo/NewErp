using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class AssetGroupRepository : Repository<AssetGroup>, IAssetGroupRepository
    {
        private AccountingDbContext Context { get; }

        internal AssetGroupRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public AssetGroups GetBy(int year)
        {
            var assets = Context.Assets
                .Where(a => a.UseDate.Year <= year)
                .Include(a => a.AssetGroup)
                .ThenInclude(a => a.AssetGroupFields)
                .Include(a => a.AssetFields)
                .ToList();

            return new AssetGroups(Context.AssetGroups);
        }

        public AssetGroups GetBy(int year, int assetGroupId)
        {
            var assets = Context.Assets
                .Where(a => a.UseDate.Year <= year && a.AssetGroupId == assetGroupId)
                .Include(a => a.AssetGroup)
                .ThenInclude(a => a.AssetGroupFields)
                .Include(a => a.AssetFields)
                .ToList();

            return new AssetGroups(Context.AssetGroups.Where(a => a.AssetGroupId == assetGroupId));
        }

        public AssetGroups GetBy(int year, AssetReportType reportType)
        {
            switch (reportType)
            {
                case AssetReportType.Suspended:
                    // ReSharper disable once NotAccessedVariable
                    var assets = Context.Assets
                        .Where(a => a.UseDate.Year <= year && a.IsSuspended)
                        .Include(a => a.AssetGroup)
                        .ThenInclude(a => a.AssetGroupFields)
                        .Include(a => a.AssetFields)
                        .ToList();
                    break;
                case AssetReportType.All:
                    assets = Context.Assets
                        .Include(a => a.AssetGroup)
                        .ThenInclude(a => a.AssetGroupFields)
                        .Include(a => a.AssetFields)
                        .ToList();
                    break;
                case AssetReportType.New:
                    assets = Context.Assets
                        .Where(a => a.UseDate.Year <= year && !a.IsSuspended)
                        .Include(a => a.AssetGroup)
                        .ThenInclude(a => a.AssetGroupFields)
                        .Include(a => a.AssetFields)
                        .ToList();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(reportType), reportType, null);
            }

            return new AssetGroups(Context.AssetGroups);
        }

        public AssetGroups GetBy(int year, AssetReportType reportType, int assetGroupId)
        {
            var assets = Context.Assets
                .Where(a => a.UseDate.Year <= year && 
                       a.AssetGroupId == assetGroupId)
                .Include(a => a.AssetGroup)
                .ThenInclude(a => a.AssetGroupFields)
                .Include(a => a.AssetFields)
                .ToList();

            return new AssetGroups(Context.AssetGroups.Where(a => a.AssetGroupId == assetGroupId));
        }

        public IEnumerable<AssetGroup> GetGroupsWithManual() => Context.AssetGroups.Include(a => a.DebtAccount).Include(a => a.CreditAccount);

        public AssetGroup GetWithFields(int assetGroupId) => Context.AssetGroups.Include(a => a.AssetGroupFields).FirstOrDefault(a => a.AssetGroupId == assetGroupId);

        public bool NameIsExisted(string name) => Context.AssetGroups.Any(a => a.Name == name);

        public bool NameIsExisted(string name, int idToExcept) => Context.AssetGroups.Any(a => a.Name == name && a.AssetGroupId != idToExcept);
    }
}