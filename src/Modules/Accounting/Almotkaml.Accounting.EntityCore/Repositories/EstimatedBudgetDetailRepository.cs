using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class EstimatedBudgetDetailRepository : Repository<EstimatedBudgetDetail>, IEstimatedBudgetDetailRepository
    {
        private AccountingDbContext Context { get; }

        internal EstimatedBudgetDetailRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<EstimatedBudgetDetail> GetEstimatedBudgetDetailBy(int estimatedBudgetId)
        {
            return Context.EstimatedBudgetDetails
                .Include(e => e.EstimatedBudget)
                .Where(e => e.EstimatedBudgetId == estimatedBudgetId);
        }
    }
}