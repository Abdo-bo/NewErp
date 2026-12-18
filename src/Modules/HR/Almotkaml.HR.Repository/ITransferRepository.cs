using System.Collections.Generic;
using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;

namespace Almotkaml.HR.Repository
{
    public interface ITransferRepository : IRepository<Transfer>
    {
        IEnumerable<Transfer> GetTransferByEmployeeId(int employeeid);
        bool GetTransferWithEmployee(int employeeId, DateTime dateFrom, DateTime dateTo);
    }
}