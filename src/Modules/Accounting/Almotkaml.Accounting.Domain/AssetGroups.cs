using Almotkaml.Accounting.Domain.Resources;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class AssetGroups
    {
        private readonly List<AssetGroup> _assetGroups;
        public AssetGroups(IEnumerable<AssetGroup> assetGroups)
        {
            _assetGroups = assetGroups.ToList();
        }

        public List<AssetGroup> ToList() => _assetGroups;
        public Entry GetDepreciationEntry(int year, int entryNumber)
        {
            Check.MoreThanZero(entryNumber, nameof(entryNumber));

            if (year > 3000 || year < 1000)
                throw new ArgumentOutOfRangeException(nameof(year));

            var entry = new Entry()
            {
                Type = EntryType.Depreciation,
                IsDeported = false,
                Date = new DateTime(year, 12, 31),
                Statement = Phrases.DepreciationNote + " " + year,
                Number = entryNumber
            };

            foreach (var assetGroup in _assetGroups)
            {
                var assets =
                    assetGroup.Assets.Where(a => !a.IsSuspended)
                        .OrderBy(a => a.CostCenterId);

                var costCenterId = 0;
                decimal value = 0;

                foreach (var asset in assets)
                {
                    // first round
                    if (costCenterId == 0)
                    {
                        costCenterId = asset.CostCenterId;
                    }

                    // first round + others with same costCenter
                    if (costCenterId == asset.CostCenterId)
                    {
                        value += asset.GetDepreciation(year).TotalValue;
                        continue;
                    }

                    SaveChanges(year, entry, assetGroup, ref costCenterId, ref value, asset);
                }
                SaveChanges(year, entry, assetGroup, ref costCenterId, ref value);
            }

            return entry;
        }

        private static void SaveChanges(int year, Entry entry, AssetGroup assetGroup, ref int costCenterId, ref decimal value, Asset asset = null)
        {
            if (value <= 0)
                return;

            // costCenter changed , save the past results
            entry.EntryDetails.Add(new EntryDetail
            {
                AccountingManualId = assetGroup.DebtAccountId,
                AccountingManual = assetGroup.DebtAccount,
                CostCenterId = costCenterId,
                Entry = entry,
                Debt = value,
            });
            entry.EntryDetails.Add(new EntryDetail
            {
                AccountingManualId = assetGroup.CreditAccountId,
                AccountingManual = assetGroup.CreditAccount,
                CostCenterId = costCenterId,
                Entry = entry,
                Credit = value,
            });

            // lose the past results , start new one
            if (asset == null)
                return;

            costCenterId = asset.CostCenterId;
            value = asset.GetDepreciation(year).TotalValue;
        }
    }
}