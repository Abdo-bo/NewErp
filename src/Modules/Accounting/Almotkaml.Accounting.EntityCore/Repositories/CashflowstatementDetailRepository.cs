using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class CashflowstatementDetailRepository : Repository<CashflowstatementDetail>, ICashflowstatementDetailRepository
    {

        private AccountingDbContext Context { get; }

        internal CashflowstatementDetailRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<CashflowstatementDetail> GetCashflowstatementDetailBy(int cashflowstatementId)
        {
            return Context.CashflowstatementDetail
                .Include(e => e.Cashflowstatement)
                .Where(e => e.CashflowstatementId == cashflowstatementId);
        }
    }
}