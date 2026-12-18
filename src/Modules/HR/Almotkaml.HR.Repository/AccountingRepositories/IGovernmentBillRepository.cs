using Almotkaml.HR.Domain;
using Almotkaml.HR.Domain.AccountingDomain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository.AccountingRepositories
{
    public interface IGovernmentBillRepository : IRepository<GovernmentBill>
    {
        IEnumerable<GovernmentBill> GetBills();
        IEnumerable<GovernmentBill> GetBills(bool isClosed);
        IEnumerable<GovernmentBill> GetBills(bool isClosed, int Year);
        long GetMaxNumber();
        string GetMaxNumber(DateTime date);
        IEnumerable<GovernmentBill> GetBillsWithDetail();
        string GetMaxFundBook(int accountingManualId, DateTime date);
        int GetMaxFundBook(int accountingManualId);
    }
}