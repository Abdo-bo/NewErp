using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class GovernmentCustodyRepository : Repository<GovernmentCustody>, IGovernmentCustodyRepository
    {
        private AccountingDbContext Context { get; }
        internal GovernmentCustodyRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<GovernmentCustody> GetByDate(DateTime dateFrom, DateTime dateTo)
            => Context.GovernmentCustodies
            .Include(b => b.CostCenter)
            .Include(b => b.CreditAccount)
            .Include(b => b.CustodyAccount)
            .ThenInclude(c=>c.Parent)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.Authorization)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.DebtAccount)
            .Where(b => b.Date >= dateFrom && b.Date <= dateTo);

        public IEnumerable<GovernmentCustody> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => Context.GovernmentCustodies
                .Include(b => b.CreditAccount)
                .Include(b => b.CustodyAccount)
                .ThenInclude(c => c.Parent)
                .Include(b => b.GovernmentCustodyDetails)
                .ThenInclude(d => d.Authorization)
                .Include(b => b.GovernmentCustodyDetails)
                .ThenInclude(d => d.DebtAccount)
                .Where(
                    b =>
                        b.Date.Date >= dateFrom
                        && b.Date.Date <= dateTo
                        && b.CreditAccountId == accountingManualId);

        public IEnumerable<GovernmentCustody> GetNonReconciled(DateTime dateTo, int accountingManualId)
        {
            var ReconicelBond = Context.BankReconciliationDetails
             .Include(b => b.BankReconciliation)
             .Where(d => d.BankReconciliation.DateTo <= dateTo.Date
             && d.BankReconciliation.BankAccountId == accountingManualId);

            return Context.GovernmentCustodies
                .Include(b => b.CreditAccount)
                .Include(b => b.CustodyAccount)
                .Include(b => b.GovernmentCustodyDetails)
                .ThenInclude(d => d.Authorization)
                .Include(b => b.GovernmentCustodyDetails)
                .ThenInclude(d => d.DebtAccount)
                .Where(d => d.Date.Date <= dateTo.Date 
               // && d.IsReconciled == false 
                && d.CreditAccountId == accountingManualId)
                .Where(x => !ReconicelBond.Any(e => e.BondNumber.Equals(x.BondNumber))); 
        }

        public IEnumerable<GovernmentCustody> GetByDate(DateTime date) => Context.GovernmentCustodies
            .Include(b => b.CreditAccount)
            .Include(b => b.CustodyAccount)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.Authorization)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.DebtAccount)
            .Where(b => b.Date == date.Date);

        public IEnumerable<GovernmentCustody> GetCustodies() => GetCustodies(true);

        public IEnumerable<GovernmentCustody> GetCustodies(bool isClosed) => Context.GovernmentCustodies
            .Include(b => b.Entry)
            .Include(b => b.CreditAccount)
            .Include(b => b.CustodyAccount)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.Authorization)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.DebtAccount)
            .Where(b => b.IsClosed == isClosed);

        public IEnumerable<GovernmentCustody> GetCustodies(bool isClosed, PaymentMethod paymentMethod) => Context.GovernmentCustodies
            .Include(b => b.Entry)
            .Include(b => b.CreditAccount)
            .Include(b => b.CustodyAccount)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.Authorization)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.DebtAccount)
            .Where(b => b.IsClosed == isClosed && b.PaymentMethod == paymentMethod);

        public IEnumerable<GovernmentCustody> GetClosedCustodies() => GetClosedCustodies(true);

        public IEnumerable<GovernmentCustody> GetClosedCustodies(bool isDeported) => Context.GovernmentCustodies
            .Include(b => b.Entry)
            .Include(b => b.CreditAccount)
            .Include(b => b.CustodyAccount)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.Authorization)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.DebtAccount)
            .Where(b => b.IsClosed && b.Entry.IsDeported == isDeported);

        public GovernmentCustody GetWithDetailsById(long governmentCustodyId) => Context.GovernmentCustodies
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .Include(b => b.CostCenter)
            .Include(b => b.CreditAccount)
            .Include(b => b.CustodyAccount)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.Authorization)
            .Include(b => b.GovernmentCustodyDetails)
            .ThenInclude(d => d.DebtAccount)
            .FirstOrDefault(b => b.GovernmentCustodyId == governmentCustodyId);

        public IEnumerable<GovernmentCustody> GetBy(DocumentSearchDto searchDto)
        {
            var governmentCustodies = Context.GovernmentCustodies
                .Include(b => b.Entry)
                .ThenInclude(e => e.EntryDetails)
                .Include(b => b.CostCenter)
                .Include(b => b.CreditAccount)
                .Include(b => b.CustodyAccount)
                .Include(b => b.GovernmentCustodyDetails)
                .ThenInclude(d => d.Authorization)
                .Include(b => b.GovernmentCustodyDetails)
                .ThenInclude(d => d.DebtAccount)
                .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed);

            if (searchDto.State == EntryState.All)
                return governmentCustodies;

            if (searchDto.Type == DocumentType.Bond)
                governmentCustodies = governmentCustodies.Where(g => g.PaymentMethod == PaymentMethod.Bond);

            if (searchDto.Type == DocumentType.Cash)
                governmentCustodies = governmentCustodies.Where(g => g.PaymentMethod == PaymentMethod.Cash);

            var deported = searchDto.State == EntryState.Deported;

            return governmentCustodies.Where(e => e.Entry.IsDeported == deported);
        }

        public long GetMaxNumber()
            => Context.GovernmentCustodies.Max(b => b.Number) + 1;

        public int GetMaxFundBook(int accountingManualId)
        {
            var maxInBills = Context.GovernmentBills
                .Where(g => g.CreditAccountId == accountingManualId)
                .Max(g => g.FundBook) + 1;

            var maxInCustodies = Context.GovernmentCustodies
                .Where(g => g.Type == CustodyType.Recover && g.CreditAccountId == accountingManualId)
                .Max(g => g.FundBook) + 1;

            if (maxInCustodies == null)
                return maxInBills;

            return maxInBills > maxInCustodies.Value ? maxInBills : maxInCustodies.Value;
        }

        public int NewCustodiesCount()
            => Context.GovernmentCustodies.Count(b => !b.IsClosed);

        public IEnumerable<long> GetCustodyImagesIds(long governmentCustodyId)
            => Context.GovernmentCustodyImages
                .Where(b => b.GovernmentCustodyId == governmentCustodyId)
                .Select(b => b.GovernmentCustodyImageId);

        public byte[] LoadImage(long governmentCustodyImageId)
            => Context.GovernmentCustodyImages.Find(governmentCustodyImageId)?.Image;

        public void RemoveImage(long governmentCustodyImageId)
        {
            var image = Context.GovernmentCustodyImages.Find(governmentCustodyImageId);
            if (image == null)
                return;
            Context.GovernmentCustodyImages.Remove(image);
        }

        public GovernmentCustody GetByBondNumber(long bondNumber, int accountingManualId)
            => Context.GovernmentCustodies.SingleOrDefault(
                r => r.BondNumber == bondNumber && r.CreditAccountId == accountingManualId);
        public IEnumerable<GovernmentCustody> GetByBondNumberOrBank(long bondNumber, int accountingManualId)
             => Context.GovernmentCustodies.Include(g => g.CreditAccount).Where(
                r => r.BondNumber == bondNumber && r.CreditAccountId == accountingManualId);
        public bool BondNumberExisted(long bondNumber, long idToExcept)
        {
            var stringBondNumber = bondNumber.ToString();

            return Context.GovernmentBills
                .Any(b => b.BondNumber == bondNumber || b.DebtBondNumber == stringBondNumber)
                   || Context.GovernmentCustodies
                       .Any(b => b.BondNumber == bondNumber && b.GovernmentCustodyId != idToExcept)
                   || Context.GovernmentCustodyDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.BillBonds
                       .Any(b => b.BondNumber == bondNumber)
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

        public IEnumerable<GovernmentCustodyImage> GetWithImg(long DocId)
          => Context.GovernmentCustodyImages
           .Include(i => i.GovernmentCustody)
          .Where(i => i.GovernmentCustodyId == DocId);
    }
}