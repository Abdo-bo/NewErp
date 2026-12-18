using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface ICountryRepository : IRepository<Country>, ICheckNameExisted
    { IEnumerable<Country> lastAdd(); }
}