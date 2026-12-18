using Almotkaml.Accounting;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Domain.AccountingDomain;
using Almotkaml.HR.Repository;
using Almotkaml.HR.Repository.AccountingRepositories;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories.AccountingRepositories
{
    public class AccountingManualRepository : Repository<AccountingManual>, IAccountingManualRepository
    {

        //AlmotkamlAccountingOpticsEntities _db = new AlmotkamlAccountingOpticsEntities();
        //private AlmotkamlAccountingOpticsEntities Context { get; }
        private HrDbContext HrContext { get; }
        private AccountingDbContext Context { get; }
        internal AccountingManualRepository(AccountingDbContext context, UnitOfWork unitOfWork)
            : base(context)
        {
            Context = context;
        }
        internal AccountingManualRepository(HrDbContext context)
          : base(context)
        {
            HrContext = context;
        }
        //public IEnumerable<Domain.AccountingManual> GetAccountingManual()
        //{
        //    var accountingManuals = _db.AccountingManuals;
        //    foreach (var acc in accountingManuals)
        //    {
        //        var row = new Domain.AccountingManual()
        //        {
        //            AccountingManualId=acc.AccountingManualId,
        //           Name=acc.Name,
        //        };
        //        HrContext.AccountingManuals.Add(row);
        //    }

        //    return HrContext.AccountingManuals;
        //}
        public IEnumerable<AccountingManual> GetAccountingManual()
        {
            return Context.AccountingManuals;
        }
        public IEnumerable<AccountingManual> GetManualWithChilds(int accountingManualId)
        {
            var accountingManual = Context.AccountingManuals.Find(accountingManualId);

            if (accountingManual == null)
                return new HashSet<AccountingManual>();

            return Context.AccountingManuals
                .Where(a => a.Number.StartsWith(accountingManual.Number))
                .OrderBy(a => a.Number);
        }
    }
}