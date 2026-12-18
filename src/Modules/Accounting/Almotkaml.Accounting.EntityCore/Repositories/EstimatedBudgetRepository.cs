using System.Linq;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class EstimatedBudgetRepository : Repository<EstimatedBudget>, IEstimatedBudgetRepository
    {
        private AccountingDbContext Context { get; }

        internal EstimatedBudgetRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public override EstimatedBudget Find(object id)
        {
            return Context.EstimatedBudgets
                .Include(d => d.EstimatedBudgetDetails)
                .FirstOrDefault(e => e.EstimatedBudgetId == (int) id);
        }
    }
}