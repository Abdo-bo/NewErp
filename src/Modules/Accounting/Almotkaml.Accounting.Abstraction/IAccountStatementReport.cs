using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IAccountStatementReport
    {
        AccountStatementReportModel Custodies();
        AccountStatementReportModel Entries();
        bool Entries(AccountStatementReportModel model);
        bool Entries(TrialBalanceReportModel model);
        AccountStatementReportModel BankAndTreasury();
        bool BankAndTreasury(AccountStatementReportModel model);
        AuthorizationReportModel Authorizations();
        bool Authorizations(AuthorizationReportModel model);
        AccountStatementReportModel CostCenters();
        bool CostCenters(AccountStatementReportModel model);
        GovernmentAuthorizationReportModel GovernmentAuthorizations();
        void Refresh(GovernmentAuthorizationReportModel model);
        bool GovernmentAuthorizations(GovernmentAuthorizationReportModel model);
        GovernmentAuthorizationBalanceModel GovernmentAuthorizationsBalance();
        void Refresh(GovernmentAuthorizationBalanceModel model);
        bool GovernmentAuthorizationsBalance(GovernmentAuthorizationBalanceModel model);
    }
}