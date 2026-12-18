using System;

namespace Almotkaml.Accounting.Domain.AssetFactory
{
    public class AssetModifier
    {
        internal AssetModifier(Asset asset)
        {
            Asset = asset;
        }
        private Asset Asset { get; }

        public AssetModifier ShortDescription(string description)
        {
            Check.NotEmpty(description, nameof(description));
            Asset.ShortDescription = description;
            return this;
        }

        public AssetModifier PurchaseDate(DateTime? date)
        {
            if (date != null)
                Check.IsValidDate(date.Value, nameof(date));

            Asset.PurchaseDate = date;
            return this;
        }

        public AssetModifier UseDate(DateTime date)
        {
            Check.IsValidDate(date, nameof(date));
            Asset.UseDate = date;
            return this;
        }

        public AssetModifier Cost(decimal cost)
        {
            Check.MoreThanZero(cost, nameof(cost));
            Asset.Cost = cost;
            return this;
        }

        public AssetModifier PastDepreciationValue(decimal? pastDepreciationValue)
        {
            if (pastDepreciationValue == null)
                return this;

            Check.MoreThanZero(pastDepreciationValue.Value, nameof(pastDepreciationValue));
            Asset.PastTotalDepreciationValue = pastDepreciationValue;
            return this;
        }

        public AssetModifier WithCostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));
            Asset.CostCenterId = costCenterId;
            return this;
        }

        public AssetModifier WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            Asset.CostCenter = costCenter;
            Asset.CostCenterId = costCenter.CostCenterId;
            return this;
        }

        public AssetModifier RelatedToGroup(int assetGroupId, int number)
        {
            Check.MoreThanZero(assetGroupId, nameof(assetGroupId));
            Check.MoreThanZero(number, nameof(number));

            if (Asset.AssetGroupId != assetGroupId)
                Asset.Number = number;

            Asset.AssetGroupId = assetGroupId;

            return this;
        }

        public AssetModifier RelatedToGroup(AssetGroup assetGroup, int number)
        {
            Check.NotNull(assetGroup, nameof(assetGroup));
            Check.MoreThanZero(number, nameof(number));

            if (Asset.AssetGroupId != assetGroup.AssetGroupId)
                Asset.Number = number;

            Asset.AssetGroup = assetGroup;
            Asset.AssetGroupId = assetGroup.AssetGroupId;
            return this;
        }
        public Asset Confirm() => Asset;
    }
}