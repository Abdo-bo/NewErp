namespace Almotkaml.Accounting.Abstraction
{
    public interface IAccounting : IApplication<IApplicationUser, ISettings, ICompanyInfo, Permission>
    {
        // add by ali alherbade 20-05-2019
        ICanceledBondBusiness CanceledBond { get; }
        ICanceledBondTempBusiness CanceledBondTemp { get; }
        IBondBusiness Bond { get; }
        //
        IAccountingLevelBusiness AccountingLevel { get; }
        IAssetGroupBusiness AssetGroup { get; }
        IAssetBusiness Asset { get; }
        IAssetReportBusienss AssetReport { get; }
        ICustodyBusiness Custody { get; }
        IClosedCustodyBusiness ClosedCustody { get; }
        ICompanyInfoBusiness CompanyInfo { get; }
        IHomeBusiness Home { get; }
        IAccountingManualBusiness AccountingManual { get; }
        IBillCashBusiness BillCash { get; }
        IBillBondBusiness BillBond { get; }
        IAuthorizationBusiness Authorization { get; }
        IGovernmentBillBusiness GovernmentBill { get; }
        IBackUpRestoreBusiness BackUpRestore { get; }
        IDeportedEntryBusiness DeportedEntry { get; }
        IEntryReport EntryReport { get; }
        ICostCenterBusiness CostCenter { get; }
        IReceiptCashBusiness ReceiptCash { get; }
        IReceiptBondBusiness ReceiptBond { get; }
        IAccountBusiness Account { get; }
        IBankReconciliationBusiness BankReconciliation { get; }
        IBankReconciliationReport BankReconciliationReport { get; }
        IManualEntryBusiness ManualEntry { get; }
        INewEntryBusiness NewEntry { get; }
        IClosingEntryBusiness ClosingEntry { get; }
        IExternalEntryBusiness ExternalEntry { get; }
        IClosedBillBusiness ClosedBill { get; }
        IClosedReceiptBusiness ClosedReceipt { get; }
        IUserBusiness User { get; }
        IUserGroupBusiness UserGroup { get; }
        ISettingsBusiness Setting { get; }
        ITrialBalanceReport TrialBalanceReport { get; }
        IBillReportBusiness BillReport { get; }
        IReceiptReportBusiness ReceiptReport { get; }
        IAccountStatementReport AccountStatementReport { get; }
        IEstimatedBudgetBusiness EstimatedBudget { get; }
        IUserActivityBusiness UserActivity { get; }
        IFiscalYearBusiness FiscalYear { get; }
        IGovernmentCustodyBusiness GovernmentCustody { get; }
        IAuthorizationTransferBusiness AuthorizationTransfer { get; }
        IPastSuspendedBondBusiness PastSuspendedBond { get; }
        IRevenuesBusiness Revenues { get; }
        IEarnsAndLossesReport EarnsAndLossesReport { get; }
        IIncomeStatementReport IncomeStatementReport { get; }
        IBalanceSheetReport BalanceSheetReport { get; }
        IFinalAccountStatementReport FinalAccountStatementReport { get; }
        IExpensesWithoutNoticeBusiness ExpensesWithoutNotice { get; }
        IArchiveBusiness Archive { get; }
        ICashflowstatementReport CashflowstatementReport { get; }
        ISaleInvoiceBusiness SaleInvoice { get; }
        IClosedSaleInvoiceBusiness ClosedSaleInvoice { get; }

    }
}
