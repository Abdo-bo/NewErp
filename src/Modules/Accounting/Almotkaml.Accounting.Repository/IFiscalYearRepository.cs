using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IFiscalYearRepository : IRepository<FiscalYear>
    {
        bool YearExisted(int year);
        bool IsReadyToClose(int year, ISettings settings);
        bool IsEmpty(int year);
        bool YearNotExistedOrClosed(int year);
    }
}