using Almotkaml.Accounting.Models;
using Almotkaml.Business;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IAssetBusiness : IDefaultBusiness<AssetIndexModel, AssetFormModel, int>
    {
        AssetIndexModel Index(int assetGroupId);
        void Refresh(AssetFormModel model, int id);
    }
}