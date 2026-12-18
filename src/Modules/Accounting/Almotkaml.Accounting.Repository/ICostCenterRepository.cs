using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface ICostCenterRepository : IRepository<CostCenter>, ILimitedInDemoRepository, ICheckNameExisted
    {
        decimal GetTransferedBalanceForCostCenter(int costCenterId, DateTime dateTime);
        IEnumerable<EntryDetail> GetDetailsByCostCenterId(int costCenterId, DateTime dateFrom, DateTime dateTo);

    }
}