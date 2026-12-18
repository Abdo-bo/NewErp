using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IExpensesWithoutNoticeBusiness
    {
        BankReconciliationIndexModel Index();
        BankReconciliationIndexModel Index(int bankAccountId);
        BankReconciliationFormModel Prepare();
        BankReconciliationFormModel Find(int bankReconciliationId);
        BankReconciliationFormModel Report(int bankReconciliationId);
        bool Save(BankReconciliationFormModel model);
        bool Recheck(BankReconciliationFormModel model);
        bool Restore(BankReconciliationFormModel model);
        bool DeleteDetail(int bankReconciliationDetailId);
        bool Delete(int bankReconciliationId);
    }
}