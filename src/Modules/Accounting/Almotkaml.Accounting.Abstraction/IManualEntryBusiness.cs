using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IManualEntryBusiness
    {
        EntryIndexModel Index();
        bool Deport(EntryIndexModel model);
        ManualEntryFormModel Prepare();
        ManualEntryFormModel Find(long id);
        void Refresh(ref ManualEntryFormModel model, bool numberIsChanged, bool accountingManualChanged = false);
        bool UpdateBondSequence(ManualEntryDetailGridRow model);
        bool Save(ManualEntryFormModel model);
        bool DeleteDetail(ManualEntryFormModel model);
        bool Deport(ManualEntryFormModel model);
        byte[] LoadImage(long governmentCustodyImageId);
        bool DeleteImage(long governmentCustodyImageId);
    }
}