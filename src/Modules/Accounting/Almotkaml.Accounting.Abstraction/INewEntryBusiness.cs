using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface INewEntryBusiness
    {
        EntryIndexModel Index();
        bool Deport(EntryIndexModel model);
        EntryFormModel Prepare();
        EntryFormModel Find(long id);
        void Refresh(EntryFormModel model);
        bool Save(EntryFormModel model);
        bool SelectDetail(EntryFormModel model);
        bool DeleteDetail(EntryFormModel model);
        bool Delete(EntryFormModel model);
        bool Deport(EntryFormModel model);
        bool Reopen(EntryFormModel model);
    }
}