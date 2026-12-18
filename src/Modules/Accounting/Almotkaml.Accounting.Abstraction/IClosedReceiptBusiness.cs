using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IClosedReceiptBusiness
    {
        ClosedReceiptModel Prepare();
        bool Search(ClosedReceiptModel model);
    }
}