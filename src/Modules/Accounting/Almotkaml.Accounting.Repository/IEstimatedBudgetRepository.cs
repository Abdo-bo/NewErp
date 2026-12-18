using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IEstimatedBudgetRepository : IRepository<EstimatedBudget>, ILimitedInDemoRepository
    {

    }
}