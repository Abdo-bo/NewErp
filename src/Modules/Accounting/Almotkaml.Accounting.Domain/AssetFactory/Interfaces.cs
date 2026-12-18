using System;

namespace Almotkaml.Accounting.Domain.AssetFactory
{
    public interface INumberHolder
    {
        IDescriptionHolder WithNumber(int number);
    }
    public interface IDescriptionHolder
    {
        IUseDateHolder WithShortDescription(string description);
    }

    public interface IUseDateHolder
    {
        IPurchaseDateHolder UsedInDate(DateTime date);
    }

    public interface IPurchaseDateHolder
    {
        ICostHolder PurchaseInDate(DateTime? date);
    }

    public interface ICostHolder
    {
        IPastTotalDepreciationValueHolder WithCost(decimal cost);
    }

    public interface IPastTotalDepreciationValueHolder
    {
        ICostCenterHolder WithPastDepreciationValue(decimal? pastDepreciationValue);
    }

    public interface ICostCenterHolder
    {
        IAssetGroupHolder WithCostCenterId(int costCenterId);
        IAssetGroupHolder WithCostCenter(CostCenter costCenter);
    }

    public interface IAssetGroupHolder
    {
        IBuild RelatedToGroupId(int assetGroupId);
        IBuild RelatedToGroup(AssetGroup assetGroup);
    }

    public interface IBuild
    {
        Asset Build();
    }
}