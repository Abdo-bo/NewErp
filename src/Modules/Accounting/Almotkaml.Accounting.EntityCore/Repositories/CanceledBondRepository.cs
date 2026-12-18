using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class CanceledBondRepository : Repository<CanceledBondes>, ICanceledBondRepository
    {
        private AccountingDbContext DbContext { get; }

        public CanceledBondRepository(AccountingDbContext dbContext, UnitOfWork unitOfWork) : base(dbContext)
        {
            DbContext = dbContext;
        }

        public IEnumerable<CanceledBondes> GetWithAccountingName()
            => DbContext.CanceledBondes
                .Include(b => b.AccountingManual)
                ;

        public CanceledBondes GetByBondNumber(string bondNumber)
            => DbContext.CanceledBondes.FirstOrDefault(c => c.BondNumber == bondNumber);

        public IEnumerable<CanceledBondes> GetBy(CanceledBondSearchDto canceledBondDto)
        {
            var grid = DbContext.CanceledBondes
                  .Include(b => b.AccountingManual)
                  .Where(e => e.Date.Date >= canceledBondDto.DateFrom && e.Date.Date <= canceledBondDto.DateTo);

            if (canceledBondDto.BankAccountId > 0)
                grid = grid.Where(e => e.AccountingManualId == canceledBondDto.BankAccountId);

            if (canceledBondDto.BondNumber != null)
                grid=grid.Where(e => e.BondNumber == canceledBondDto.BondNumber);
            
               
            return grid.OrderBy(b => b.Date).ThenBy(b => b.BondNumber);
        }
        

        public bool BondNumberExisted(string bondNumber)
            => DbContext.CanceledBondes.Any(c => c.BondNumber == bondNumber);
    }
}