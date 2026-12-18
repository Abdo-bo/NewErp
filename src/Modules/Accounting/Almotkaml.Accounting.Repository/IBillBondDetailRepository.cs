using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IBillBondDetailRepository : IRepository<BillBondDetail>
    {
        BillBondDetail GetDetailWithHeader(long detailId);
        IEnumerable<BillBondDetail> GetBy(DateTime dateFrom, DateTime dateTo, string authorizationNumber);
        IEnumerable<BillDto> GetByDocumentNumber(string documentNumber);
        IEnumerable<BillDto> GetByDocumentNumber(string documentNumber, long billDetailId);
        IEnumerable<BillBondDetail> GetNonReconciled(DateTime dateTo, int accountingManualId);
        IEnumerable<BillBondDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        bool BondNumberExisted(string bondNumber, long idToExcept);
    }
}