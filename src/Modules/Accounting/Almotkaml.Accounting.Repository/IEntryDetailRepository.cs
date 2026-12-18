using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IEntryDetailRepository : IRepository<EntryDetail>
    {
        EntryDetail GetDetailWithHeader(long detailId);
        decimal GetTransferedBalanceForManual(int accountingManualId, DateTime dateTime);
        IEnumerable<EntryDetail> GetDetailsByManualId(int accountingManualId, DateTime dateFrom, DateTime dateTo);
        IEnumerable<EntryDetail> GetDetailsByManualId(int accountingManualId, DateTime dateFrom, DateTime dateTo, EntryType type);
        IEnumerable<EntryDetail> GetNonReconciled(DateTime dateTo, int accountingManualId);
        bool DocumentNumberExisted(string documentNumber);
        bool BondNumberExisted(long bondNumber, long idToExcept);
        bool DocumentNumberExisted(string documentNumber, long entryDetailId);
        // add by ali alherbade 
        bool IsAnalyticalAccount(int accountingManualId);
    }
}