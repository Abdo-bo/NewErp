using System;
using System.Collections.Generic;
using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IGovernmentBillDetailRepository : IRepository<GovernmentBillDetail>
    {
       //// IEnumerable<GovernmentBillDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
      //  IEnumerable<GovernmentBillDetail> GetNonReconciled(DateTime dateTo, int accountingManualId);
      //  bool BondNumberExisted(string bondNumber, long idToExcept);
    }
}