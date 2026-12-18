using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface IVacationBalanceDetailsRepository : IRepository<VacationBalanceDetails>
    {
        IEnumerable<VacationBalanceDetails> GetBalanceByEmployeeId(int employeeid);
        
    }
}