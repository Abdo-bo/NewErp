using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IReceiptBondBusiness
    {
        ReceiptBondIndexModel Index();
        ReceiptBondFormModel Prepare();
        ReceiptBondFormModel Find(long id);
        void Refresh(ReceiptBondFormModel model);
        bool Save(ReceiptBondFormModel model);
        bool SelectDetail(ReceiptBondFormModel model);
        bool DeleteDetail(ReceiptBondFormModel model);
        bool Delete(ReceiptBondFormModel model);
        bool Close(long id);
        bool Close(ReceiptBondFormModel model);
        bool Reopen(long id);
        bool Reopen(ReceiptBondFormModel model);
        bool Deport(long id);
        bool Deport(ReceiptBondFormModel model);
        ReceiptBondReportModel Report();
        bool Report(ReceiptBondReportModel model);
    }
}