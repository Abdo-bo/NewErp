using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IEstimatedBudgetDetailRepository : IRepository<EstimatedBudgetDetail>
    {
        IEnumerable<EstimatedBudgetDetail> GetEstimatedBudgetDetailBy(int estimatedBudgetId);

    }
}