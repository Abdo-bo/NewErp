using System.Collections.Generic;

namespace Almotkaml.Repository
{
    public interface IRepository<TDomain> where TDomain : class
    {
        void Add(TDomain domain);
        void AddRange(IEnumerable<TDomain> domains);


        TDomain Find(object id);

      

        IEnumerable<TDomain> GetAll();

        void Remove(TDomain domain);
        void RemoveRange(IEnumerable<TDomain> domains);
        #region Accountig DB
        void AddAccountig(TDomain domain);
        void AddRangeAccountig(IEnumerable<TDomain> domains);
        TDomain FindAccountig(object id);
        IEnumerable<TDomain> GetAllAccountig();
        void RemoveAccountig(TDomain domain);
        void RemoveRangeAccountig(IEnumerable<TDomain> domains);
        #endregion
    }
}