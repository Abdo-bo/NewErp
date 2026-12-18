using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface ICashflowstatementDetailRepository : IRepository<CashflowstatementDetail>, ILimitedInDemoRepository
    {
        IEnumerable<CashflowstatementDetail> GetCashflowstatementDetailBy(int CashflowstatementId);

    }
}