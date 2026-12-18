using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class CanceledBondTempRepository : Repository<CanceledBondesTemp>, ICanceledBondTempRepository
    {
        private AccountingDbContext DbContext { get; }

        public CanceledBondTempRepository(AccountingDbContext dbContext, UnitOfWork unitOfWork) : base(dbContext)
        {
            DbContext = dbContext;
        }
      
        public IEnumerable<CanceledBondesTemp> GetWithAccountingName()
            => DbContext.CanceledBondesTemp
                .Include(b => b.BankAccount)
                ;

        public CanceledBondesTemp GetByBondNumber(string bondNumber)
            => DbContext.CanceledBondesTemp.FirstOrDefault(c => c.BondNumber == bondNumber);

        public bool BondNumberExisted(string bondNumber)
            => DbContext.CanceledBondesTemp.Any(c => c.BondNumber == bondNumber);
                                                        //code haithem 29-9-2019
     
        public IEnumerable<CanceledBondesTemp> GetByBankAccountId(int bankAccountId)
          => DbContext.CanceledBondesTemp
              .Include(p => p.BankAccount)
              .Where(p => p.BankAccountId == bankAccountId);

        public IEnumerable<CanceledBondesTemp> GetByID(int Id)
        {
            var x = DbContext.CanceledBondesTemp
              .Include(p => p.BankAccount)
              .Where(p => p.CanceledBondesId == Id);
            return x;
        }

        public IEnumerable<CanceledBondesTemp> GetApproval(bool approval = true)
        => DbContext.CanceledBondesTemp
              .Include(p => p.BankAccount)
              .Where(p => p.Aprovel == approval);


        public IEnumerable<CanceledBondesTemp> GetApprovalToDate(DateTime cancelDateTo, bool approval = true)
      => DbContext.CanceledBondesTemp
            .Include(p => p.BankAccount)
            .Where(p => p.Aprovel == approval 
                && p.CancelDate <= cancelDateTo);

        public IEnumerable<CanceledBondesTemp> GetApprovalToDate(DateTime cancelDateTo, int bankAccountId, bool approval = true)
     => DbContext.CanceledBondesTemp
           .Include(p => p.BankAccount)
           .Where(p => p.Aprovel == approval
               && p.CancelDate <= cancelDateTo
               && p.BankAccountId== bankAccountId);


        public CanceledBondesTemp GetWithDetailsById(long bondId)
            => DbContext.CanceledBondesTemp
              .Include(p => p.BankAccount)
              .Include(p => p.ReceiverAccount)
              .Include(b => b.Entry)
              .ThenInclude(e => e.EntryDetails)
              .FirstOrDefault(p => p.CanceledBondesId == bondId);

        //public object GetWithAccountingName(int bankAccountId)
        //{
        //    throw new NotImplementedException();
        //}


        //--------------------------------------------------

    }
}