using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IReceiptCashBusiness
    {
        ReceiptCashIndexModel Index();
        ReceiptCashFormModel Prepare();
        ReceiptCashFormModel Find(long id);
        void Refresh(ReceiptCashFormModel model);
        bool Save(ReceiptCashFormModel model);
        bool SelectDetail(ReceiptCashFormModel model);
        bool DeleteDetail(ReceiptCashFormModel model);
        bool Delete(ReceiptCashFormModel model);
        bool Close(long id);
        bool Close(ReceiptCashFormModel model);
        bool Reopen(long id);
        bool Reopen(ReceiptCashFormModel model);
        bool Deport(long id);
        bool Deport(ReceiptCashFormModel model);
        ReceiptCashReportModel Report();
        bool Report(ReceiptCashReportModel model);
    }
}