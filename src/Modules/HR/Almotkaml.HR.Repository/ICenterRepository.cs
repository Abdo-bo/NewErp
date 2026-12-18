using Almotkaml.HR.Domain;
using Almotkaml.HR.Domain.AccountingDomain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface ICenterRepository : IRepository<Center>, ICheckNameExisted
    {
        int GetCenterNumberBy(int? centerId);
        IEnumerable<CostCenter> GetCostCenters();
    }
}