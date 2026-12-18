using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IBillBondBusiness
    {
        BillBondIndexModel Index();
        BillBondFormModel Prepare();
        BillBondFormModel Find(long id);
        void Refresh(BillBondFormModel model, bool accountingManualChanged = false);
        bool Save(BillBondFormModel model);
        bool SelectDetail(BillBondFormModel model);
        bool DeleteDetail(BillBondFormModel model);
        bool Delete(BillBondFormModel model);
        bool Close(long id);
        bool Close(BillBondFormModel model);
        bool Reopen(long id);
        bool Reopen(BillBondFormModel model);
        bool Deport(long id);
        bool Deport(BillBondFormModel model);
        bool UpdateBondSequence(BillBondFormModel model);
        BillBondReportModel Report();
        bool Report(BillBondReportModel model);
    }
}