using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class AssetGroupFieldRepository : Repository<AssetGroupField>, IAssetGroupFieldRepository
    {
        private AccountingDbContext Context { get; }
        internal AssetGroupFieldRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public bool NameIsExisted(string name) => Context.AssetGroupFields.Any(a => a.Name == name);

        public bool NameIsExisted(string name, int idToExcept)
            => Context.AssetGroupFields.Any(a => a.Name == name && a.AssetGroupId != idToExcept);

        public IEnumerable<AssetGroupField> GetByAssetGroup(int assetGroupId)
            => Context.AssetGroupFields.Where(a => a.AssetGroupId == assetGroupId);
    }
}