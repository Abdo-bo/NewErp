using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class AssetFieldRepository : Repository<AssetField>, IAssetFieldRepository
    {
        private AccountingDbContext Context { get; }
        internal AssetFieldRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }
    }
}