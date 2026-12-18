using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IAssetGroupFieldRepository : IRepository<AssetGroupField>, ICheckNameExisted
    {
        IEnumerable<AssetGroupField> GetByAssetGroup(int assetGroupId);
    }
}