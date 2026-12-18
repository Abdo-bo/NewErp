using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IReceiptBondDetailRepository : IRepository<ReceiptBondDetail>
    {
        ReceiptBondDetail GetDetailWithHeader(long detailId);
        IEnumerable<ReceiptDto> GetByDocumentNumber(string documentNumber);
        IEnumerable<ReceiptDto> GetByDocumentNumber(string documentNumber, long receiptDetailId);
        IEnumerable<ReceiptBondDetail> GetBy(DateTime dateFrom, DateTime dateTo, string authorizationNumber);
        IEnumerable<ReceiptBondDetail> GetNonReconciled(DateTime dateTo, int accountingManualId);
        IEnumerable<ReceiptBondDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        bool BondNumberExisted(string bondNumber, long idToExcept);
    }
}