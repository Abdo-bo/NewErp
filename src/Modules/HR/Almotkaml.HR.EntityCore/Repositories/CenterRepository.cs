using Almotkaml.Accounting;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Domain.AccountingDomain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class CenterRepository : Repository<Center>, ICenterRepository
    {
        private HrDbContext Context { get; }
        private AccountingDbContext AContext { get; }
        internal CenterRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }
        internal CenterRepository(HrDbContext context, AccountingDbContext aContext)
        : base(context)
        {
            Context = context;
            AContext = aContext;
        }
        public bool NameIsExisted(string name) => Context.Centers
            .Any(e => e.Name == name);

        public bool NameIsExisted(string name, int idToExcept) => Context.Centers
            .Any(e => e.Name == name && e.CenterId != idToExcept);

        public int GetCenterNumberBy(int? centerId) => Context.Centers
            .FirstOrDefault(c => c.CenterId == centerId)?.CenterNumber ?? 0;
        public override IEnumerable<Center> GetAll()
        {
            return Context.Centers
                .Include(p => p.Employee);
        }
        public override Center Find(object id)
        {
            var center = Context.Centers
                .Include(e => e.Employee).FirstOrDefault(e => e.CenterId == (int)id);

            return center;
        }
        public IEnumerable<CostCenter> GetCostCenters()
        {
            return AContext.CostCenters;
        }
    }
}