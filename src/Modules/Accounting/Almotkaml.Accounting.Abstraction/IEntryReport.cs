using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IEntryReport
    {
        EntryReportModel Prepare();
        bool Search(EntryReportModel model);
        EntryReportModel Report(EntryReportModel model);
    }
}