using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class BankReconciliationDetailRepository : Repository<BankReconciliationDetail>, IBankReconciliationDetailRepository
    {
        public BankReconciliationDetailRepository(AccountingDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}