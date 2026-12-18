using Almotkaml.Repository;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore
{
    public abstract class Repository<TDomain> : IRepository<TDomain>, ILimitedInDemoRepository
        where TDomain : class
    {
        protected string Column(string name) => "_" + name;
        private AccountingDbContext Context { get; }

        internal Repository(AccountingDbContext context)
        {
            Context = context;
        }
        public virtual void Add(TDomain domain) => Context.Set<TDomain>().Add(domain);

        public virtual TDomain Find(object id) => Context.Set<TDomain>().Find(id);

        public virtual IEnumerable<TDomain> GetAll() => Context.Set<TDomain>();

        public virtual void Remove(TDomain domain) => Context.Set<TDomain>().Remove(domain);

        public virtual void RemoveRange(IEnumerable<TDomain> domains)
            => Context.Set<TDomain>().RemoveRange(domains);


        public virtual void AddRange(IEnumerable<TDomain> domains)
            => Context.Set<TDomain>().AddRange(domains);

        public int LimitReached() => Context.Set<TDomain>().Count();
        #region Accountig DB (منقولة من وحدة الموارد البشرية لتوحيد النواة)
        public void AddAccountig(TDomain domain) => AContext.Set<TDomain>().Add(domain);

        public virtual TDomain FindAccountig(object id) => AContext.Set<TDomain>().Find(id);

        public virtual IEnumerable<TDomain> GetAllAccountig() => AContext.Set<TDomain>();

        public virtual void RemoveAccountig(TDomain domain) => AContext.Set<TDomain>().Remove(domain);

        public virtual void RemoveRangeAccountig(IEnumerable<TDomain> domains)
            => AContext.Set<TDomain>().RemoveRange(domains);

        public virtual void AddRangeAccountig(IEnumerable<TDomain> domains) => AContext.Set<TDomain>().AddRange(domains);
        #endregion
    }
}
