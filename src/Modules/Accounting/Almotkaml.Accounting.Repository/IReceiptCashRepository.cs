using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IReceiptCashRepository : IRepository<ReceiptCash>, ILimitedInDemoRepository
    {
        IEnumerable<ReceiptCash> GetByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<ReceiptCash> GetByDate(DateTime date);
        IEnumerable<ReceiptCash> GetReceipts();
        IEnumerable<ReceiptCash> GetReceipts(bool isClosed);
        IEnumerable<ReceiptCash> GetClosedReceipts();
        IEnumerable<ReceiptCash> GetClosedReceipts(bool isDeported);
        ReceiptCash GetWithDetailsById(long receiptId);
        IEnumerable<ReceiptCash> GetBy(DocumentSearchDto searchDto);
        long GetMaxNumber();
        int NewReceiptsCount();
    }
}