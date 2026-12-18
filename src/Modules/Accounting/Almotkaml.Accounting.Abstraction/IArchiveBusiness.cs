using Almotkaml.Accounting.Models;
using Almotkaml.Business;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IArchiveBusiness 
    {
        ArchiveModel Prepare();
        bool Search(ArchiveModel model);
        bool Report(ArchiveModel model, long DocId, DocumentsType DocType);
    }
}