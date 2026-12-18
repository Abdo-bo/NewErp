using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IBillCashRepository : IRepository<BillCash>, ILimitedInDemoRepository
    {
        IEnumerable<BillCash> GetByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<BillCash> GetByDate(DateTime date);
        IEnumerable<BillCash> GetBills();
        IEnumerable<BillCash> GetBills(bool isClosed);
        IEnumerable<BillCash> GetClosedBills();
        IEnumerable<BillCash> GetClosedBills(bool isDeported);
        BillCash GetWithDetailsById(long billId);
        IEnumerable<BillCash> GetBy(DocumentSearchDto searchDto);
        long GetMaxNumber();
        int NewBillsCount();
    }
}