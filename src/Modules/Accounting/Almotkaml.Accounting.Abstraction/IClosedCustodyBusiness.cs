using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IClosedCustodyBusiness
    {
        ClosedCustodyModel Prepare();
        bool Search(ClosedCustodyModel model);
    }
}