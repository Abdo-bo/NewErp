using System.Linq;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class CashflowstatementRepository : Repository<Cashflowstatement>, ICashflowstatementRepository
    {
        private AccountingDbContext Context { get; }

        internal CashflowstatementRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public override Cashflowstatement Find(object id)
        {
            return Context.Cashflowstatements
                .Include(d => d.CashflowstatementDetails)
                .FirstOrDefault(e => e.Cashflowstatementid == (int) id);
        }
    }
}