using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IReceiptCashDetailRepository : IRepository<ReceiptCashDetail>
    {
        ReceiptCashDetail GetDetailWithHeader(long detailId);
        IEnumerable<ReceiptCashDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<ReceiptCashDetail> GetNonReconciled(DateTime dateTo, int accountingManualId);
        IEnumerable<ReceiptDto> GetByDocumentNumber(string documentNumber);
        IEnumerable<ReceiptDto> GetByDocumentNumber(string documentNumber, long receiptDetailId);
        IEnumerable<ReceiptCashDetail> GetBy(DateTime dateFrom, DateTime dateTo, string authorizationNumber);
        bool BondNumberExisted(string bondNumber, long idToExcept);
    }
}