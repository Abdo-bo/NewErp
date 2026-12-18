using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IPastSuspendedBondBusiness
    {
        PastSuspendedBondModel Index();
        PastSuspendedBondModel Index(int bankAccountId);
        void Refresh(PastSuspendedBondModel model);
        bool Save(PastSuspendedBondModel model);
        bool Select(PastSuspendedBondModel model);
        bool Delete(PastSuspendedBondModel model);
        // add by ali alherbade 23-07-2019
        bool Cansel(BankReconciliationReportModel model);
        //
        PastSuspendedBondModel Prepare();
    }
}