using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using Almotkaml.Accounting.Resources;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class ExpensesWithoutNoticeRepository : Repository<ExpensesWithoutNotice>, IExpensesWithoutNoticeRepository
    {
        private readonly UnitOfWork _unitOfWork;
        public AccountingDbContext DbContext { get; }

        public ExpensesWithoutNoticeRepository(AccountingDbContext dbContext, UnitOfWork unitOfWork) : base(dbContext)
        {
            _unitOfWork = unitOfWork;
            DbContext = dbContext;
        }
        
        public IEnumerable<ExpensesWithoutNotice> GetByBankAccountId(int bankAccountId,DateTime datefrom)
         => DbContext.ExpensesWithoutNotices
             .Include(b => b.BankAccount)
             .Where(b => b.BankAccountId == bankAccountId && b.MonthDate.Date == datefrom.Date);

        public IEnumerable<ExpensesWithoutNotice> GetByBankAccountId(int bankAccountId)
      => DbContext.ExpensesWithoutNotices
          .Include(b => b.BankAccount)
          .Where(b => b.BankAccountId == bankAccountId );


    }
}