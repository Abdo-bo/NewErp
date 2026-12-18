using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IAssetGroupBusiness
    {
        AssetGroupIndexModel Index();
        AssetGroupFormModel Prepare();
        AssetGroupFormModel Find(int assetGroupId);
        void Refresh(AssetGroupFormModel model);
        bool Save(AssetGroupFormModel model);
        bool SaveField(AssetGroupFormModel model);
        bool SelectField(AssetGroupFormModel model);
        bool RemoveField(AssetGroupFormModel model);
        bool Delete(AssetGroupFormModel model);
    }
}