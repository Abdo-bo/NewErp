using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Models;
using System;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Assets
{
    public class AssetReportBusienss : Business, IAssetReportBusienss
    {
        internal AssetReportBusienss(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.AssetReport && permission;

        public AssetReportModel Index()
        {
            if (!HavePermission())
                return Null<AssetReportModel>(RequestState.NoPermission);

            return new AssetReportModel()
            {
                CanCreateEntry = ApplicationUser.Permissions.AssetReport_CreateEntry,
                AssetGroupList = UnitOfWork.AssetGroups.GetAll().ToList(),
                Grid = UnitOfWork.AssetGroups
                    .GetBy(ApplicationUser.Year)
                    .ToList()
                    .ToReportGridGroups(ApplicationUser.Year),
                ReportType = AssetReportType.All,
                Year = ApplicationUser.Year
            };
        }

        public bool Search(AssetReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var assetGroups = model.AssetGroupId > 0 && model.AssetGroupId != null
                ? UnitOfWork.AssetGroups.GetBy(ApplicationUser.Year, model.ReportType, model.AssetGroupId.Value)
                : UnitOfWork.AssetGroups.GetBy(ApplicationUser.Year, model.ReportType);

            model.Grid = assetGroups.ToList().ToReportGridGroups(ApplicationUser.Year);

            return model.Grid.Any() || Fail(Messages.NoResults);
        }

        public bool CreateEntry(AssetReportModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AssetReport_CreateEntry))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var endOfTheYear = new DateTime(ApplicationUser.Year, 12, 31);

            if (YearNotExistedOrClosed(ApplicationUser.Year))
                return false;

            var deprecationEntries = UnitOfWork.Entries.GetByTypeAndYear(EntryType.Depreciation, ApplicationUser.Year).ToList();

            var number = deprecationEntries.FirstOrDefault()?.Number;

            UnitOfWork.Entries.RemoveRange(deprecationEntries);

            number = number ?? UnitOfWork.Entries.GetMaxNumber(endOfTheYear);

            var depreciationEntry = UnitOfWork.AssetGroups.GetBy(endOfTheYear.Year)
                .GetDepreciationEntry(endOfTheYear.Year, number.Value);

            if (depreciationEntry == null)
                return Fail(Messages.NoValueForDepreciationEntry);

            UnitOfWork.Entries.Add(depreciationEntry);

            if (!UnitOfWork.TryComplete(n => n.AssetReport_CreateEntry))
                return Fail(UnitOfWork.Message);

            model.DepreciationEntryId = depreciationEntry.EntryId;

            return Success(Messages.DepreciationEntryCreated);
        }
    }
}