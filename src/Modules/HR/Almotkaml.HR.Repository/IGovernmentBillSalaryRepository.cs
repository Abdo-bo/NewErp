using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface IGovernmentBillSalaryRepository : IRepository<GovernmentBillSalary>
    {
        IEnumerable<GovernmentBillSalary> GetBills();
        IEnumerable<GovernmentBillSalary> GetBills(bool isClosed);
        IEnumerable<GovernmentBillSalary> GetBills(bool isClosed, int Year);
        long GetMaxNumber();
        string GetMaxNumber(DateTime date);
        GovernmentBillSalary GetWithBillById(long BillId);
        IEnumerable<GovernmentBillSalary> GetBillsByDetails(long id);
    }
}