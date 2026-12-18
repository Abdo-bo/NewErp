using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IGovernmentCustodyBusiness
    {
        GovernmentCustodyIndexModel Index();
        GovernmentCustodyIndexModel Index(PaymentMethod paymentMethod);
        GovernmentCustodyFormModel Prepare();
        GovernmentCustodyFormModel Find(long id);
        void Refresh(GovernmentCustodyFormModel model, bool accountingManualChanged = false);
        bool Save(GovernmentCustodyFormModel model);
        bool SelectDetail(GovernmentCustodyFormModel model);
        bool DeleteDtail(GovernmentCustodyFormModel model);
        bool Delete(GovernmentCustodyFormModel model);
        bool Close(long id);
        bool Close(GovernmentCustodyFormModel model);
        bool Reopen(long id);
        bool Reopen(GovernmentCustodyFormModel model);
        bool Deport(long id);
        bool Deport(GovernmentCustodyFormModel model);
        bool UpdateBondSequence(GovernmentCustodyFormModel model);
        CustodyReportModel Report();
        bool Report(CustodyReportModel model);
        byte[] LoadImage(long governmentCustodyImageId);
        bool DeleteImage(long governmentCustodyImageId);
    }
}