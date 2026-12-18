using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IReceiptBondRepository : IRepository<ReceiptBond>, ILimitedInDemoRepository
    {
        IEnumerable<ReceiptBond> GetByDate(DateTime date);
        IEnumerable<ReceiptBond> GetByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<ReceiptBond> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<ReceiptBond> GetNonReconciled(DateTime dateTo, int accountingManualId);
        IEnumerable<ReceiptBond> GetReceipts();
        IEnumerable<ReceiptBond> GetReceipts(bool isClosed);
        IEnumerable<ReceiptBond> GetClosedReceipts();
        IEnumerable<ReceiptBond> GetClosedReceipts(bool isDeported);
        ReceiptBond GetWithDetailsById(long receiptId);
        IEnumerable<ReceiptBond> GetBy(DocumentSearchDto searchDto);
        long GetMaxNumber();
        int NewReceiptsCount();
        ReceiptBond GetByBondNumber(string bondNumber, int accountingManualId);
        bool BondNumberExisted(string bondNumber, long idToExcept);
    }
}