using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IFiscalYearBusiness
    {
        FiscalYearModel Prepare();
        bool Create(FiscalYearModel model);
        bool Delete(FiscalYearModel model);
        bool Close(FiscalYearModel model);
        bool Open(FiscalYearModel model);
    }
}