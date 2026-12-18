using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IClosingEntryBusiness
    {
        EntryIndexModel Prepare();
        bool Save(EntryIndexModel model);
    }
}