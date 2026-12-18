using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IEntryRepository : IRepository<Entry>, ILimitedInDemoRepository
    {
        int GetMaxNumber(DateTime date);
        IEnumerable<Entry> GetNonDeportedEntries();
        IEnumerable<Entry> GetNonDeportedEntries(EntryType type);
        IEnumerable<Entry> GetByType(EntryType type);
        IEnumerable<Entry> GetByType(EntryType type, bool isDeported);
        IEnumerable<Entry> GetByTypeAndYear(EntryType type, int year);
        IEnumerable<Entry> GetAllTypesExcept(EntryType type);
        IEnumerable<Entry> GetAllTypesExcept(EntryType type, bool isDeported);
        IEnumerable<Entry> GetByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<Entry> GetByDate(DateTime dateFrom, DateTime dateTo, bool isDeported);
        IEnumerable<Entry> GetAllByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<Entry> GetByDateAndType(DateTime dateFrom, DateTime dateTo, EntryState state);
        IEnumerable<Entry> GetRange(DateTime dateFrom, DateTime dateTo, int numberFrom, int numberTo, EntryState state);
        Entry GetEntryWithDetails(long entryId);
        IEnumerable<Entry> GetBy(EntrySearchDto searchDto);
        ICloseable GetDocumentByEntryId(long id);
        Entry GetClosedEntryBy(int year);
        Entry GetByNumber(int number, DateTime date);
        int NewEntriesCount();
        int NewEntriesCountWithType(EntryType type);
        int NewEntriesCountExceptType(EntryType type);

        IEnumerable<long> GetEntryImagesIds(long entryId);
        byte[] LoadImage(long entryImageId);
        void RemoveImage(long entryImageId);
        IEnumerable<EntryImage> GetWithImg(long DocId);
        IEnumerable<Entry> GetByManualId(int accountingManualId, DateTime dateFrom, DateTime dateTo);
    }
}