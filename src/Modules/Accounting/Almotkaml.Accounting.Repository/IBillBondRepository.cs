using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IBillBondRepository : IRepository<BillBond>, ILimitedInDemoRepository
    {
        IEnumerable<BillBond> GetByDate(DateTime date);
        IEnumerable<BillBond> GetByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<BillBond> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<BillBond> GetNonReconciled(DateTime dateTo, int accountingManualId);
        IEnumerable<BillBond> GetBills();
        IEnumerable<BillBond> GetBills(bool isClosed);
        IEnumerable<BillBond> GetClosedBills();
        IEnumerable<BillBond> GetClosedBills(bool isDeported);
        BillBond GetWithDetailsById(long billId);
        IEnumerable<BillBond> GetBy(DocumentSearchDto searchDto);
        long GetMaxNumber();
        int NewBillsCount();
        bool BondNumberExisted(long bondNumber, long idToExcept);
        BillBond GetByBondNumber(long bondNumber, int accountingManualId);
        IEnumerable<BillBond> GetByBondNumberOrBankBillBond(long bondNumber, int accountingManualId);

    }
}