using Almotkaml.Accounting.Models;
using Almotkaml.Business;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IAccountingManualBusiness : IDefaultBusiness<AccountingManualIndexModel, AccountingManualFormModel, int>
    {
        AccountingManualIndexModel Index(short accountingLevelId);
        bool CreateChildAccount(AccountingManualIndexModel model);
        void Refresh(AccountingManualFormModel model, bool parentChaned);
        AccountingManualReportModel Report();
        AccountingManualReportModel Report(short accountingLevelId);
    }
}