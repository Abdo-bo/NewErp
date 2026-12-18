using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IUnitOfWork : IDefaultUnitOfWork<Notify>
    {
        IActivityRepository Activities { get; }
        IAssetGroupRepository AssetGroups { get; }
        IAssetRepository Assets { get; }
        IAssetGroupFieldRepository AssetGroupFields { get; }
        IAssetFieldRepository AssetFields { get; }
        ICustodyRepository Custodies { get; }
        ICustodyDetailRepository CustodyDetails { get; }
        ICompanyInfoRepository CompanyInfo { get; }
        IAuthorizationRepository Authorizations { get; }
        IBillBondRepository BillBonds { get; }
        IBillCashRepository BillCashs { get; }
        IBillBondDetailRepository BillBondDetails { get; }
        IBillCashDetailRepository BillCashDetails { get; }
        IAccountingLevelRepository AccountingLevel { get; }
        IAccountingManualRepository AccountingManuals { get; }
        ICanceledBondRepository CanceledBonds { get; }
        ICanceledBondTempRepository CanceledBondsTemp { get; }
        IGovernmentBillDetailRepository GovernmentBillDetails { get; }

        IUserRepository Users { get; }
        IUserGroupRepository UserGroups { get; }
        IReceiptBondRepository ReceiptBonds { get; }
        IReceiptCashRepository ReceiptCashs { get; }
        IReceiptBondDetailRepository ReceiptBondDetails { get; }
        IReceiptCashDetailRepository ReceiptCashDetails { get; }
        ICostCenterRepository CostCenters { get; }
        IEntryRepository Entries { get; }
        IEntryDetailRepository EntryDetails { get; }
        ISettingRepository Settings { get; }
        IEstimatedBudgetDetailRepository EstimatedBudgetDetails { get; }
        IEstimatedBudgetRepository EstimatedBudgets { get; }
        ICashflowstatementRepository Cashflowstatements { get; }
        ICashflowstatementDetailRepository CashflowstatementDetails { get; }
        IFiscalYearRepository FiscalYears { get; }
        IGovernmentBillRepository GovernmentBills { get; }
        IGovernmentCustodyRepository GovernmentCustodies { get; }
        IGovernmentCustodyDetailRepository GovernmentCustodyDetails { get; }
        IAuthorizationTransferRepository AuthorizationTransfers { get; }
        IAuthorizationTransferDetailRepository AuthorizationTransferDetails { get; }
        INotificationRepository Notifications { get; }
        IBankReconciliationRepository BankReconciliations { get; }
        IBankReconciliationDetailRepository BankReconciliationDetails { get; }
        IPastSuspendedBondRepository PastSuspendedBonds { get; }
        IRevenuesRepository Revenues { get; }
        IExpensesWithoutNoticeRepository ExpensesWithoutNotice { get; }
        ISaleInvoiceRepository SaleInvoices { get; }

    }
}