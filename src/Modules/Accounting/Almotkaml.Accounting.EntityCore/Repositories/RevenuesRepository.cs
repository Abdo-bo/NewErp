using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class RevenuesRepository : Repository<Revenue>, IRevenuesRepository
    {
        private AccountingDbContext DbContext { get; }

        public RevenuesRepository(AccountingDbContext dbContext) : base(dbContext)
        {
            DbContext = dbContext;
        }

        public IEnumerable<Revenue> GetByBankAccountId(int bankAccountId)
            => DbContext.Revenues
                .Include(p => p.BankAccount)
                .Where(p => p.BankAccountId == bankAccountId);

        public IEnumerable<Revenue> GetByType(RevenuesType revenuesType)
              => DbContext.Revenues
                .Include(p => p.BankAccount)
                .Where(p => p.RevenuesType == revenuesType);
        public IEnumerable<Revenue> GetBy(DateTime dateFrom, DateTime dateTo)
            => DbContext.Revenues
                .Include(b => b.BankAccount)
                .Where(
                    b =>
                        b.Date.Date >= dateFrom
                        && b.Date.Date <= dateTo);
        public IEnumerable<Revenue> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => DbContext.Revenues
                .Include(b => b.BankAccount)
                .Where(
                    b =>
                        b.Date.Date >= dateFrom
                        && b.Date.Date <= dateTo
                        && b.BankAccountId == accountingManualId);

        public IEnumerable<Revenue> GetBy( DateTime dateTo, int accountingManualId)
        {
            var ReconicelBond = DbContext.BankReconciliationDetails
                .Include(b => b.BankReconciliation)
                .Where(d => d.BankReconciliation.DateTo <= dateTo.Date);

            return DbContext.Revenues
                .Include(b => b.BankAccount)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date
                        && d.BankAccountId == accountingManualId);

        }

     
    }
}