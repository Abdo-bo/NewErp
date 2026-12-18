using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface ICustodyDetailRepository : IRepository<CustodyDetail>
    {
        CustodyDetail GetDetailWithHeader(long detailId);
        IEnumerable<CustodyDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<Custody> GetByDocumentNumber(string documentNumber);
        IEnumerable<Custody> GetByDocumentNumber(string documentNumber, long custodyDetailId);
    }
}