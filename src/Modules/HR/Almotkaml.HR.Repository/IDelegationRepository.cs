using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;

namespace Almotkaml.HR.Repository
{
    public interface IDelegationRepository : IRepository<Delegation>
    {
        bool GetDelegationWithEmployee(string jobNumber, DateTime dateFrom, DateTime dateTo);
    }
}