using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IDeportedEntryBusiness
    {
        DeportedEntrySearchModel Prepare();
        bool Search(DeportedEntrySearchModel model);
    }
}