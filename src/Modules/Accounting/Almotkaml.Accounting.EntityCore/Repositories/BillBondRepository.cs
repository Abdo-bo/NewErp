using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class BillBondRepository : Repository<BillBond>, IBillBondRepository
    {
        private AccountingDbContext Context { get; }
        internal BillBondRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<BillBond> GetByDate(DateTime dateFrom, DateTime dateTo) => Context.BillBonds
            .Include(b => b.ToAccountingManual)
            .Include(b => b.BillBondDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(b => b.BillBondDetails)
            .ThenInclude(b => b.FromAccountingManual)
            .Where(b => b.Date >= dateFrom && b.Date <= dateTo)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<BillBond> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => Context.BillBonds
                .Include(b => b.BillBondDetails)
                .Where(
                    b =>
                        b.Date.Date >= dateFrom
                        && b.Date.Date <= dateTo
                        && b.ToAccountingManualId == accountingManualId)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);

        public IEnumerable<BillBond> GetNonReconciled(DateTime dateTo, int accountingManualId)
            => Context.BillBonds
                    .Include(d => d.BillBondDetails)
                    .Where(d => d.Date.Date <= dateTo.Date && d.IsReconciled == false && d.ToAccountingManualId == accountingManualId)
                    .OrderBy(b => b.Date)
                    .ThenBy(b => b.Number);

        public IEnumerable<BillBond> GetByDate(DateTime date) => Context.BillBonds
            .Include(b => b.ToAccountingManual)
            .Include(b => b.BillBondDetails)
            .Where(b => b.Date == date.Date)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<BillBond> GetBills() => GetBills(true);

        public IEnumerable<BillBond> GetBills(bool isClosed) => Context.BillBonds
            .Include(b => b.ToAccountingManual)
            .Include(b => b.Entry)
            .Include(b => b.BillBondDetails)
            .Where(b => b.IsClosed == isClosed)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<BillBond> GetClosedBills() => GetClosedBills(true);

        public IEnumerable<BillBond> GetClosedBills(bool isDeported) => Context.BillBonds
            .Include(b => b.ToAccountingManual)
            .Include(b => b.Entry)
            .Where(b => b.IsClosed && b.Entry.IsDeported == isDeported)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public BillBond GetWithDetailsById(long billBondId) => Context.BillBonds
            .Include(b => b.ToAccountingManual)
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .Include(b => b.BillBondDetails)
            .ThenInclude(d => d.FromAccountingManual)
            .Include(b => b.BillBondDetails)
            .ThenInclude(d => d.CostCenter)
            .FirstOrDefault(b => b.BillBondId == billBondId);

        public IEnumerable<BillBond> GetBy(DocumentSearchDto searchDto)
        {
            var billBonds = Context.BillBonds
                .Include(b => b.ToAccountingManual)
                .Include(b => b.BillBondDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(b => b.BillBondDetails)
                .ThenInclude(b => b.FromAccountingManual)
                .Include(b => b.Entry)
                .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed);

            if (searchDto.AccountId > 0)
                billBonds = billBonds.Where(g => g.ToAccountingManualId == searchDto.AccountId);

            if (searchDto.State == EntryState.All)
                return billBonds;

            var deported = searchDto.State == EntryState.Deported;

            return billBonds.Where(e => e.Entry.IsDeported == deported)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);
        }

        public long GetMaxNumber() => Context.BillBonds.Max(b => b.Number) + 1;

        public int NewBillsCount() => Context.BillBonds.Count(b => !b.IsClosed);
        public bool BondNumberExisted(long bondNumber, long idToExcept)
        {
            var stringBondNumber = bondNumber.ToString();

            return Context.GovernmentBills
                .Any(b => b.BondNumber == bondNumber || b.DebtBondNumber == stringBondNumber)
                   || Context.GovernmentCustodies
                       .Any(b => b.BondNumber == bondNumber)
                   || Context.GovernmentCustodyDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.BillBonds
                       .Any(b => b.BondNumber == bondNumber && b.BillBondId != idToExcept)
                   || Context.BillBondDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.BillCashDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.ReceiptBonds
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.ReceiptBondDetails
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.ReceiptCashDetails
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.PastSuspendedBonds
                       .Any(p => p.BondNumber == stringBondNumber)
                   || Context.CanceledBondes
                       .Any(p => p.BondNumber == stringBondNumber)
                   || Context.EntryDetails
                        .Any(e => e.BondNumber == bondNumber);
        }

        public BillBond GetByBondNumber(long bondNumber, int accountingManualId)
            => Context.BillBonds.SingleOrDefault(
                r => r.BondNumber == bondNumber && r.ToAccountingManualId == accountingManualId);

        public IEnumerable<BillBond> GetByBondNumberOrBankBillBond(long bondNumber, int accountingManualId)
           => Context.BillBonds.Include(g => g.BillBondDetails)
            .Include(b => b.ToAccountingManual).Where(
              r => r.BondNumber == bondNumber && r.ToAccountingManualId == accountingManualId );
        
    }
}