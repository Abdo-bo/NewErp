using System;

namespace Almotkaml.Accounting.Domain.AssetFactory
{
    public class AssetBuilder : INumberHolder, IDescriptionHolder, IUseDateHolder, IPurchaseDateHolder, ICostHolder, IPastTotalDepreciationValueHolder
        , ICostCenterHolder, IAssetGroupHolder, IBuild
    {
        private Asset Asset { get; } = new Asset();

        public IDescriptionHolder WithNumber(int number)
        {
            Check.MoreThanZero(number, nameof(number));
            Asset.Number = number;
            return this;
        }

        public IUseDateHolder WithShortDescription(string description)
        {
            Check.NotEmpty(description, nameof(description));
            Asset.ShortDescription = description;
            return this;
        }

        public IPurchaseDateHolder UsedInDate(DateTime date)
        {
            Check.IsValidDate(date, nameof(date));
            Asset.UseDate = date;
            return this;
        }

        public ICostHolder PurchaseInDate(DateTime? date)
        {
            if (date == null)
                return this;

            Check.IsValidDate(date.Value, nameof(date));
            Asset.PurchaseDate = date;
            return this;
        }

        public IPastTotalDepreciationValueHolder WithCost(decimal cost)
        {
            Check.MoreThanZero(cost, nameof(cost));
            Asset.Cost = cost;
            return this;
        }

        public ICostCenterHolder WithPastDepreciationValue(decimal? pastDepreciationValue)
        {
            if (pastDepreciationValue == null)
                return this;

            Check.MoreThanZero(pastDepreciationValue.Value, nameof(pastDepreciationValue));
            Asset.PastTotalDepreciationValue = pastDepreciationValue;
            return this;
        }

        public IAssetGroupHolder WithCostCenterId(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));
            Asset.CostCenterId = costCenterId;
            return this;
        }

        public IAssetGroupHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            Asset.CostCenter = costCenter;
            Asset.CostCenterId = costCenter.CostCenterId;
            return this;
        }

        public IBuild RelatedToGroupId(int assetGroupId)
        {
            Check.MoreThanZero(assetGroupId, nameof(assetGroupId));
            Asset.AssetGroupId = assetGroupId;
            return this;
        }

        public IBuild RelatedToGroup(AssetGroup assetGroup)
        {
            Check.NotNull(assetGroup, nameof(assetGroup));
            Asset.AssetGroup = assetGroup;
            Asset.AssetGroupId = assetGroup.AssetGroupId;
            return this;
        }
        public Asset Build() => Asset;
    }
}