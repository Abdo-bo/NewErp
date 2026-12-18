using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class EntryRepository : Repository<Entry>, IEntryRepository
    {
        private AccountingDbContext Context { get; }
        public UnitOfWork UnitOfWork { get; }
        internal EntryRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
            UnitOfWork = unitOfWork;
        }

        public int GetMaxNumber(DateTime date)
        {
            var begin = new DateTime(date.Year, date.Month, 1);
            var end = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));

            return Context.Entries
                .Where(e => e.Date >= begin && e.Date <= end)
                .Max(b => b.Number) + 1;

            //var begin = new DateTime(date.Year, 1, 1);
            //var end = new DateTime(date.Year, 12,31);
            return Context.Entries
                .Where(e => e.Date >= begin && e.Date <= end)
                .Max(b => b.Number)+1;
        }

        public IEnumerable<Entry> GetNonDeportedEntries() => Context.Entries
            .Include(e => e.EntryDetails)
            .Where(e => !e.IsDeported)
            .OrderBy(b => b.Date.Month)
            .ThenBy(b => b.Number);

        public IEnumerable<Entry> GetNonDeportedEntries(EntryType type) => Context.Entries
            .Include(e => e.EntryDetails)
            .Where(e => !e.IsDeported && e.Type == type)
            .OrderBy(b => b.Date.Month)
            .ThenBy(b => b.Number);

        public IEnumerable<Entry> GetByType(EntryType type) => GetByType(type, true);

        public IEnumerable<Entry> GetByType(EntryType type, bool isDeported) => Context.Entries
            .Where(e => e.Type == type && e.IsDeported == isDeported)
            .OrderBy(b => b.Date.Month)
            .ThenBy(b => b.Number);

        public IEnumerable<Entry> GetByTypeAndYear(EntryType type, int year) => Context.Entries
            .Where(e => e.Type == type && e.Date.Year == year)
            .OrderBy(b => b.Date.Month)
            .ThenBy(b => b.Number);

        public IEnumerable<Entry> GetAllTypesExcept(EntryType type) => GetAllTypesExcept(type, true);


        public IEnumerable<Entry> GetAllTypesExcept(EntryType type, bool isDeported) => Context.Entries
            .Where(t => t.Type != type && t.IsDeported == isDeported)
            .OrderBy(b => b.Date.Month)
            .ThenBy(b => b.Number);

        public IEnumerable<Entry> GetByDate(DateTime dateFrom, DateTime dateTo)
            => GetByDate(dateFrom, dateTo, true);

        public IEnumerable<Entry> GetByDate(DateTime dateFrom, DateTime dateTo, bool isDeported)
            => Context.Entries
            .Where(e => e.IsDeported == isDeported && e.Date >= dateFrom && e.Date <= dateTo)
            .OrderBy(b => b.Date.Month)
            .ThenBy(b => b.Number);
        public IEnumerable<Entry> GetAllByDate(DateTime dateFrom, DateTime dateTo)
           => Context.Entries
           .Where(e => e.Date >= dateFrom && e.Date <= dateTo)
           .OrderBy(b => b.Date.Month)
           .ThenBy(b => b.Number);
        public IEnumerable<Entry> GetByDateAndType(DateTime dateFrom, DateTime dateTo, EntryState state)
        {
            var entries = Context.Entries
                .Where(e => e.Date >= dateFrom && e.Date <= dateTo);

            if (state == EntryState.All)
                return entries;

            var deported = state == EntryState.Deported;

            return entries.Where(e => e.IsDeported == deported)
                .OrderBy(b => b.Date.Month)
                .ThenBy(b => b.Number);
        }

        public IEnumerable<Entry> GetRange(DateTime dateFrom, DateTime dateTo, int numberFrom, int numberTo, EntryState state)
        {
            var entries = Context.Entries
                .Include(e => e.EntryDetails)
                .ThenInclude(d => d.AccountingManual)
                .ThenInclude(a => a.Parent)
                .ThenInclude(a => a.Parent)
                .Include(e => e.EntryDetails)
                .ThenInclude(d => d.CostCenter)
                .Where(
                    e =>
                        e.Date.Date >= dateFrom.Date
                        && e.Date.Date <= dateTo.Date
                        &&
                        (
                            (e.Number >= numberFrom && e.Date.Month == dateFrom.Month)
                            || (e.Number <= numberTo && e.Date.Month == dateTo.Month)
                            || (e.Date.Month != dateFrom.Month && e.Date.Month != dateTo.Month)
                        )
                );

            if (state == EntryState.All)
                return entries;

            var deported = state == EntryState.Deported;

            return entries.Where(e => e.IsDeported == deported)
                .OrderBy(b => b.Date.Month)
                .ThenBy(b => b.Number);
        }

        public Entry GetEntryWithDetails(long entryId) => Context.Entries
            .Include(e => e.EntryDetails)
            .ThenInclude(d => d.AccountingManual)
            .ThenInclude(a => a.Parent)
            .ThenInclude(a => a.Parent)
            .Include(e => e.EntryDetails)
            .ThenInclude(d => d.CostCenter)
            .FirstOrDefault(e => e.EntryId == entryId);

        public IEnumerable<Entry> GetBy(EntrySearchDto searchDto)
        {
            var entries = Context.Entries
                .Include(e => e.EntryDetails)
                .ThenInclude(d => d.AccountingManual)
                .Include(e => e.EntryDetails)
                .ThenInclude(d => d.CostCenter)
                .Where(e => e.Date.Date >= searchDto.DateFrom && e.Date.Date <= searchDto.DateTo);

            if (searchDto.BankAccountId > 0)
                entries = entries.Where(x => x.EntryDetails.Any(e => e.AccountingManualId.Equals(searchDto.BankAccountId)));

            if (searchDto.Number != null)
                entries = entries.Where(e => e.Number == searchDto.Number.Value);

            if (searchDto.State == EntryState.Deported)
                entries = entries.Where(e => e.IsDeported);

            if (searchDto.State == EntryState.UnDeported)
                entries = entries.Where(e => e.IsDeported == false);

            if (searchDto.Type != EntryType.Unknown)
                entries = entries.Where(e => e.Type == searchDto.Type);

            return entries
                .OrderBy(b => b.Date.Month)
                .ThenBy(b => b.Number);
        }

        public ICloseable GetDocumentByEntryId(long id)
        {
            var billBond = Context.BillBonds.FirstOrDefault(b => b.EntryId == id);
            var billCash = Context.BillCashes.FirstOrDefault(b => b.EntryId == id);
            var receiptBond = Context.ReceiptBonds.FirstOrDefault(r => r.EntryId == id);
            var receiptCash = Context.ReceiptCashes.FirstOrDefault(r => r.EntryId == id);
            var custody = Context.Custodies.FirstOrDefault(r => r.EntryId == id);
            var governmentBill = Context.GovernmentBills.FirstOrDefault(r => r.EntryId == id);
            var governmentCustody = Context.GovernmentCustodies.FirstOrDefault(r => r.EntryId == id);
            var revenues = Context.Revenues.FirstOrDefault(r => r.EntryId == id);
            var canceledBonde = Context.CanceledBondesTemp.FirstOrDefault(r => r.EntryId == id);
            var saleinvoces = Context.SaleInvoices.FirstOrDefault(r => r.EntryId == id);


            if (billBond != null)
                return billBond;

            if (billCash != null)
                return billCash;

            if (receiptBond != null)
                return receiptBond;

            if (custody != null)
                return custody;

            if (governmentBill != null)
                return governmentBill;

            if (governmentCustody != null)
                return governmentCustody;

            if (governmentCustody != null)
                return governmentCustody;

            if (governmentCustody != null)
                return governmentCustody;

            if (revenues != null)
                return revenues;

            if (canceledBonde != null)
                return canceledBonde;

            if (saleinvoces != null)
                return saleinvoces;

            return receiptCash;
        }

        public Entry GetClosedEntryBy(int year) => Context.Entries
            .FirstOrDefault(e => e.IsDeported && e.Type == EntryType.Close && e.Date.Year == year);

        public Entry GetByNumber(int number, DateTime date) => Context.Entries
            .FirstOrDefault(e => e.Number == number && e.Date.Year == date.Year && e.Date.Month == date.Month);

        public int NewEntriesCount() => Context.Entries
            .Count(e => e.IsDeported == false);

        public int NewEntriesCountWithType(EntryType type) => Context.Entries
            .Count(e => e.IsDeported == false && e.Type == type);

        public int NewEntriesCountExceptType(EntryType type) => Context.Entries
            .Count(e => e.IsDeported == false && e.Type != type);

        public IEnumerable<long> GetEntryImagesIds(long entryId)
            => Context.EntryImages
                .Where(b => b.EntryId == entryId)
                .Select(b => b.EntryImageId);

        public byte[] LoadImage(long entryImageId)
             => Context.EntryImages.Find(entryImageId)?.Image;

        public void RemoveImage(long entryImageId)
        {
            var image = Context.EntryImages.Find(entryImageId);
            if (image == null)
                return;
            Context.EntryImages.Remove(image);
        }

        public IEnumerable<EntryImage> GetWithImg(long DocId)
            => Context.EntryImages.Include(i => i.Entry)
            .Where(i => i.EntryId == DocId);

        private IEnumerable<Entry> PrivateGetByManualId(int accountingManualId, DateTime dateFrom, DateTime dateTo)
        {
            var entrys = Context.Entries
                .Include(d => d.EntryDetails)
                .ThenInclude(d => d.CostCenter)
                .Include(d => d.EntryDetails)
                .ThenInclude(e => e.AccountingManual)
                .Where(e => e.EntryDetails.Any(d => d.AccountingManualId == accountingManualId))
                .Where(
                    d => d.IsDeported
                        && d.Date.Date >= dateFrom.Date
                        && d.Date.Date <= dateTo.Date
                );

            return entrys;
        }

        public IEnumerable<Entry> GetByManualId(int accountingManualId, DateTime dateFrom, DateTime dateTo)
        {
            if (IsAnalyticalAccount(accountingManualId))
                return PrivateGetByManualId(accountingManualId, dateFrom, dateTo);

            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountingManualId).ToList();

            var entryDetails = new List<Entry>();

            foreach (var childManual in childManuals)
            {
                var details = PrivateGetByManualId(childManual.AccountingManualId, dateFrom, dateTo);
                entryDetails.AddRange(details);
            }

            return entryDetails.OrderBy(d => d.Date)
                .ThenBy(d => d.Number);
        }

        public bool IsAnalyticalAccount(int accountingManualId)
        {
            var level = Context.AccountingLevels.OrderByDescending(l => l.Digits).First();

            var manual = Context.AccountingManuals.Find(accountingManualId);
            // add by ali alherbade 22-10-2019
            // Ã·» Õ”«»«  «·«»‰«¡
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountingManualId).ToList();
            // «· Õﬁﬁ „‰ «‰Â Õ”«»  Õ·Ì·Ì Ê·« ÌÊÃœ ·œÌÂ Õ”«»«  «»‰«¡
            if (childManuals.Count == 0)
                return true;
            //
            return manual?.AccountingLevelId == level.AccountingLevelId;
        }
    }
}