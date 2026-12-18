using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IGovernmentBillBusiness
    {
        GovernmentBillIndexModel Index();
        GovernmentBillIndexModel SalariesBillIndex();
        GovernmentBillIndexModel Index(PaymentMethod paymentMethod);
        GovernmentBillIndexModel Index(ApprovementType type);
        bool Search(GovernmentBillIndexModel model);

        GovernmentBillFormModel Prepare();
        /// <summary>
        /// find the GovernmentBill by id
        /// </summary>
        /// <param name="id">GovernmentBillID</param>
        /// <returns></returns>
        GovernmentBillFormModel Find(long id);
        void Refresh(GovernmentBillFormModel model, bool accountingManualChanged = false);
        bool Save(GovernmentBillFormModel model);
        bool Delete(GovernmentBillFormModel model);
        bool Close(long id);
        bool Close(GovernmentBillFormModel model);
        bool Reopen(long id);
        bool Reopen(GovernmentBillFormModel model);
        bool Deport(long id);
        bool Deport(GovernmentBillFormModel model);
        bool UpdateBondSequence(GovernmentBillFormModel model);
        BillBondReportModel Report();
        bool Report(BillBondReportModel model);
        byte[] LoadImage(long governmentBillImageId);
        bool DeleteImage(long governmentBillImageId);
        bool DeleteDtail(GovernmentBillFormModel model);
        bool SalariesBillApprove(GovernmentBillFormModel model);

        //add by ali alherbade 4-7-2019
        bool Approval(long id, ApprovementType approvementType);
        //add by ali alherbade 4-7-2019
        bool rejected(long id, ApprovementType approvementType, string note);
        bool SelectDetail(GovernmentBillFormModel model);

    }
}