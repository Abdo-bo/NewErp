using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IBillCashBusiness
    {
        BillCashIndexModel Index();
        BillCashFormModel Prepare();
        BillCashFormModel Find(long id);
        void Refresh(BillCashFormModel model);
        bool Save(BillCashFormModel model);
        bool SelectDetail(BillCashFormModel model);
        bool DeleteDetail(BillCashFormModel model);
        bool Delete(BillCashFormModel model);
        bool Close(long id);
        bool Close(BillCashFormModel model);
        bool Reopen(long id);
        bool Reopen(BillCashFormModel model);
        bool Deport(long id);
        bool Deport(BillCashFormModel model);
        BillCashReportModel Report();
        bool Report(BillCashReportModel model);
    }
}