using System;
using System.Collections.Generic;
using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IPastSuspendedBondRepository : IRepository<PastSuspendedBond>
    {
        IEnumerable<PastSuspendedBond> GetByBankAccountId(int bankAccountId);
        IEnumerable<PastSuspendedBond> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<PastSuspendedBond> GetBy(DateTime dateTo, int accountingManualId);
        IEnumerable<PastSuspendedBond> GetNonReconciled(DateTime dateTo, int accountingManualId);
        bool BondNumberExisted(string bondNumber, int idToExcept);
    }
}