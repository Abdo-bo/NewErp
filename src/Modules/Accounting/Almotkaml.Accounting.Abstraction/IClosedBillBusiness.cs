using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IClosedBillBusiness
    {
        ClosedBillModel Prepare();
        bool Search(ClosedBillModel model);
    }
}