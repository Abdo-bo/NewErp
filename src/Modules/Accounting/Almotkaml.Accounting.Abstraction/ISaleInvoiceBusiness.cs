using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface ISaleInvoiceBusiness
    {
        SaleInvoiceIndexModel Index();
        //SaleInvoiceBusinessIndexModel Index(PaymentMethod paymentMethod);
        //SaleInvoiceBusinessIndexModel Index(ApprovementType type);
        //bool Search(SaleInvoiceBusinessIndexModel model);

        SaleInvoiceFormModel Prepare();
        /// <summary>
        /// find the SaleInvoiceBusiness by id
        /// </summary>
        /// <param name = "id" > SaleInvoiceBusinessID </ param >
        /// < returns ></ returns >
        SaleInvoiceFormModel Find(long id);
        void Refresh(SaleInvoiceFormModel model);
        //bool Save(SaleInvoiceBusinessFormModel model);
        bool Delete(SaleInvoiceFormModel model);
        bool Close(long id);
        bool Close(SaleInvoiceFormModel model);
        bool Save(SaleInvoiceFormModel model);
        bool Select(SaleInvoiceFormModel model);
        //bool Reopen(long id);
        //bool Reopen(SaleInvoiceBusinessFormModel model);
        //bool Deport(long id);
        //bool Deport(SaleInvoiceBusinessFormModel model);
        //bool UpdateBondSequence(SaleInvoiceBusinessFormModel model);
        //BillBondReportModel Report();
        //bool Report(BillBondReportModel model);
        //byte[] LoadImage(long SaleInvoiceBusinessImageId);
        //bool DeleteImage(long SaleInvoiceBusinessImageId);
        //bool DeleteDtail(SaleInvoiceBusinessFormModel model);


        //add by ali alherbade 4-7-2019
        //bool Approval(long id, ApprovementType approvementType);
        //add by ali alherbade 4-7-2019
        //bool rejected(long id, ApprovementType approvementType, string note);
        //bool SelectDetail(SaleInvoiceBusinessFormModel model);

    }
}