using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IClosedSaleInvoiceBusiness
    {
        ClosedSaleInvoiceModel Prepare();
        bool Search(ClosedSaleInvoiceModel model);
    }
}