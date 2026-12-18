using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface ITransferHistoryRepository : IRepository<TransferHistory>
    {
        TransferHistory GetTransferHistoryById(int TransferHistoryId);
        int GetMaxNumber(int employeeId);
        IEnumerable<TransferHistory> GetTransferHistoryByEmployee(Employee employee);
        //IEnumerable<TransferHistory> GetTransferHistoryById(int TransferHistoryId);
        IEnumerable<TransferHistory> GetTransferHistoryByEmployeeId(int employeeid);
        IEnumerable<TransferHistory> GetTransferHistoryByDate(int employeeid, DateTime dateFrom, DateTime dateTo);
    }
}