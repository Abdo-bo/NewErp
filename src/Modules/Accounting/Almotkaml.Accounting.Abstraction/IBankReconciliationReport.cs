using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IBankReconciliationReport
    {
        BankReconciliationReportModel Prepare();
        bool Search(BankReconciliationReportModel model);
        bool Submit(BankReconciliationReportModel model);
        bool Delete(BankReconciliationReportModel model,int id);
        void Refresh(BankReconciliationReportModel model);
        bool Report(BankReconciliationReportModel model);
        //bool CanselBound(BankReconciliationReportModel model);
    }
}