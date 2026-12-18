using System;
using System.Collections.Generic;
using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IGovernmentCustodyDetailRepository : IRepository<GovernmentCustodyDetail>
    {
        IEnumerable<GovernmentCustodyDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<GovernmentCustodyDetail> GetNonReconciled(DateTime dateTo, int accountingManualId);
        bool BondNumberExisted(string bondNumber, long idToExcept);
    }
}