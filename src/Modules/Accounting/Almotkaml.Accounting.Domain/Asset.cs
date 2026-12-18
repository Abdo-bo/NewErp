using Almotkaml.Accounting.Domain.AssetFactory;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class Asset
    {
        public static INumberHolder New() => new AssetBuilder();

        internal Asset()
        {

        }
        public int AssetId { get; private set; }
        public string ShortDescription { get; internal set; }
        public int Number { get; internal set; }
        public DateTime UseDate { get; internal set; }
        public DateTime? PurchaseDate { get; internal set; }
        public decimal Cost { get; internal set; }
        public decimal? PastTotalDepreciationValue { get; internal set; }
        public decimal ActualCost => PastTotalDepreciationValue ?? Cost;
        public decimal YearlyDepreciationValue => ActualCost / 100 * AssetGroup.DepreciationRate;
        public int CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }
        public int AssetGroupId { get; internal set; }
        public AssetGroup AssetGroup { get; internal set; }
        public bool IsSuspended { get; private set; }
        public string SuspentionNote { get; private set; }
        public DateTime? SuspensionDate { get; private set; }
        public ICollection<AssetField> AssetFields { get; } = new HashSet<AssetField>();

        public Depreciation GetDepreciation(int year) => new Depreciation(this, year);

        public AssetModifier ModifyAll() => new AssetModifier(this);

        public void Modify(string name, DateTime? purchaseDate)
        {
            Check.NotEmpty(name, nameof(name));
            if (purchaseDate != null)
                Check.IsValidDate(purchaseDate.Value, nameof(purchaseDate));

            ShortDescription = name;
            PurchaseDate = purchaseDate;
        }

        public void Suspend(string note, DateTime date)
        {
            if (IsSuspended)
                return;

            IsSuspended = true;
            SuspentionNote = note;
            SuspensionDate = date;
        }

        public void Activate()
        {
            if (!IsSuspended)
                return;

            IsSuspended = false;
            SuspentionNote = null;
            SuspensionDate = null;
        }

        public class Depreciation
        {
            internal Depreciation(Asset asset, int year)
            {
                if (year < 1000 || year > 3000)
                    throw new ArgumentOutOfRangeException(nameof(year));

                Asset = asset;
                Year = year;
                FirstValue = GetValue();
            }

            private decimal GetValue()
            {
                if (Asset.UseDate.Year > Year)
                    return 0;

                // if use day is 2017-6-14 , then it will be as 2017-5-31 (round);
                var useDateMonth = Asset.UseDate.Day < 15 ? 1 : 0;

                // total months between both dates .
                var months = 12 - Asset.UseDate.Month + useDateMonth;

                var monthlyResult = Asset.ActualCost / 100 * Asset.AssetGroup.DepreciationRate / 12;
                return monthlyResult * months;
            }

            public Asset Asset { get; }
            public int Year { get; }
            private decimal FirstValue { get; }
            public decimal Value => YearRange > 0 ? Asset.YearlyDepreciationValue : FirstValue;
            private int YearRange => Year - Asset.UseDate.Year;
            public decimal TotalValue => YearRange * Asset.YearlyDepreciationValue + FirstValue;
            public decimal TotalRemaining => Asset.AssetGroup.DepreciationRate > 0
                ? Asset.ActualCost - TotalValue 
                : 0;
        }
    }
}