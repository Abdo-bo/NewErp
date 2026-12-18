using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IExternalEntryBusiness
    {
        ExternalEntryIndexModel Index();
        bool Deport(ExternalEntryIndexModel model);
        ExternalEntryFormModel Find(long entryId);
        bool Deport(ExternalEntryFormModel model);
        bool ReDeport(long entryId);
    }
}