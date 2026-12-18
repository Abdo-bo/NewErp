using System;
using System.Collections.Generic;
using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IRevenuesRepository : IRepository<Revenue>
    {
        IEnumerable<Revenue> GetByBankAccountId(int bankAccountId);
        IEnumerable<Revenue> GetByType(RevenuesType revenuesType);
        IEnumerable<Revenue> GetBy(DateTime dateFrom, DateTime dateTo);
        IEnumerable<Revenue> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<Revenue> GetBy(DateTime dateTo, int accountingManualId);
    }
}