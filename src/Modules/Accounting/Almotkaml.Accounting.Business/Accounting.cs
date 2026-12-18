using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.App_Business.Assets;
using Almotkaml.Accounting.Business.App_Business.Documents;
using Almotkaml.Accounting.Business.App_Business.Entries;
using Almotkaml.Accounting.Business.App_Business.General;
using Almotkaml.Accounting.Business.App_Business.Main;
using Almotkaml.Accounting.Business.App_Business.Reports;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;


namespace Almotkaml.Accounting.Business
{
    public sealed class Accounting : Application<LoginModel, IUnitOfWork, ApplicationManager, User, ApplicationUser, IApplicationUser, ISettings, Permission, ICompanyInfo>
        , IAccounting
    {
        private IAccountingLevelBusiness _accountingLevel;
        private IAssetGroupBusiness _assetGroup;
        private IAssetBusiness _asset;
        private IAssetReportBusienss _assetReport;
        private ICustodyBusiness _custody;
        private IClosedCustodyBusiness _closedCustody;
        private ICompanyInfoBusiness _companyInfo;
        private IHomeBusiness _home;
        private IAccountingManualBusiness _accountingManual;
        private IBillCashBusiness _billCash;
        private IBillBondBusiness _billBond;
        private IAuthorizationBusiness _authorization;
        private IGovernmentBillBusiness _governmentBill;
        private IBackUpRestoreBusiness _backUpRestore;
        private IDeportedEntryBusiness _deportedEntry;
        private IEntryReport _entryReport;
        private ICostCenterBusiness _costCenter;
        private IReceiptCashBusiness _receiptCash;
        private IReceiptBondBusiness _receiptBond;
        private IAccountBusiness _account;
        private IClosedReceiptBusiness _closedReceipt;
        private IUserBusiness _user;
        private IBankReconciliationReport _bankReconciliationReport;
        private IManualEntryBusiness _manualEntry;
        private INewEntryBusiness _newEntry;
        private IClosingEntryBusiness _closingEntry;
        private IExternalEntryBusiness _externalEntry;
        private IClosedBillBusiness _closedBill;
        private IUserGroupBusiness _userGroup;
        private ISettingsBusiness _setting;
        private ITrialBalanceReport _trialBalanceReport;
        private IBillReportBusiness _billReport;
        private IReceiptReportBusiness _receiptReport;
        private IAccountStatementReport _accountStatementReport;
        private IEstimatedBudgetBusiness _estimatedBudget;
        private IUserActivityBusiness _userActivity;
        private IFiscalYearBusiness _fiscalYear;
        private IGovernmentCustodyBusiness _governmentCustody;
        private IAuthorizationTransferBusiness _authorizationTransfer;
        private IBankReconciliationBusiness _bankReconciliation;
        private IPastSuspendedBondBusiness _pastSuspendedBond;
        private IEarnsAndLossesReport _earnsAndLossesReport;
        private IIncomeStatementReport _incomeStatementReport;
        private IBalanceSheetReport _balanceSheetReport;
        private IFinalAccountStatementReport _finalAccountStatementReport;
        // add by ali alherbade 20-05-2019
        private ICanceledBondBusiness _CanceledBond;
        private ICanceledBondTempBusiness _CanceledBondTemp;
        private IBondBusiness _Bond;
        private IRevenuesBusiness _Revenues;
        private IExpensesWithoutNoticeBusiness _ExpensesWithoutNotice;
        private IArchiveBusiness _archiveBusiness;
        public  ICashflowstatementReport _CashflowstatementReport;
        public  ISaleInvoiceBusiness _SaleInvoice;
        public IClosedSaleInvoiceBusiness _ClosedSaleInvoice;

        public Accounting(StartUp<LoginModel> startUp) : base(startUp)
        {
        }

        public Accounting(StartUp<IApplicationUser, ISettings, ICompanyInfo> startUp) : base(startUp)
        {
        }

        public IAccountingLevelBusiness AccountingLevel
        {
            get
            {
                if (_accountingLevel != null)
                    return _accountingLevel;
                _accountingLevel = new AccountingLevelBusiness(this);
                return _accountingLevel;
            }
        }

        public IAssetGroupBusiness AssetGroup
        {
            get
            {
                if (_assetGroup != null)
                    return _assetGroup;
                _assetGroup = new AssetGroupBusiness(this);
                return _assetGroup;
            }
        }

        public IAssetBusiness Asset
        {
            get
            {
                if (_asset != null)
                    return _asset;
                _asset = new AssetBusiness(this);
                return _asset;
            }
        }

        public IAssetReportBusienss AssetReport
        {
            get
            {
                if (_assetReport != null)
                    return _assetReport;
                _assetReport = new AssetReportBusienss(this);
                return _assetReport;
            }
        }

        public ICustodyBusiness Custody
        {
            get
            {
                if (_custody != null)
                    return _custody;
                _custody = new CustodyBusiness(this);
                return _custody;
            }
        }

        public IClosedCustodyBusiness ClosedCustody
        {
            get
            {
                if (_closedCustody != null)
                    return _closedCustody;
                _closedCustody = new ClosedCustodyBusiness(this);
                return _closedCustody;
            }
        }

        public ICompanyInfoBusiness CompanyInfo
        {
            get
            {
                if (_companyInfo != null)
                    return _companyInfo;
                _companyInfo = new CompanyInfoBusiness(this);
                return _companyInfo;
            }
        }

        public IHomeBusiness Home
        {
            get
            {
                if (_home != null)
                    return _home;
                _home = new HomeBusiness(this);
                return _home;
            }
        }

        public IAccountingManualBusiness AccountingManual
        {
            get
            {
                if (_accountingManual != null)
                    return _accountingManual;
                _accountingManual = new AccountingManualBusiness(this);
                return _accountingManual;
            }
        }

        public IBillCashBusiness BillCash
        {
            get
            {
                if (_billCash != null)
                    return _billCash;
                _billCash = new BillCashBusiness(this);
                return _billCash;
            }
        }

        public IBillBondBusiness BillBond
        {
            get
            {
                if (_billBond != null)
                    return _billBond;
                _billBond = new BillBondBusiness(this);
                return _billBond;
            }
        }

        public IAuthorizationBusiness Authorization
        {
            get
            {
                if (_authorization != null)
                    return _authorization;
                _authorization = new AuthorizationBusiness(this);
                return _authorization;
            }
        }

        public IGovernmentBillBusiness GovernmentBill
        {
            get
            {
                if (_governmentBill != null)
                    return _governmentBill;
                _governmentBill = new GovernmentBillBusiness(this);
                return _governmentBill;
            }
        }

        public IBackUpRestoreBusiness BackUpRestore
        {
            get
            {
                if (_backUpRestore != null)
                    return _backUpRestore;
                _backUpRestore = new BackUpRestoreBusiness(this);
                return _backUpRestore;
            }
        }

        public IDeportedEntryBusiness DeportedEntry
        {
            get
            {
                if (_deportedEntry != null)
                    return _deportedEntry;
                _deportedEntry = new DeportedEntryBusiness(this);
                return _deportedEntry;
            }
        }

        public IEntryReport EntryReport
        {
            get
            {
                if (_entryReport != null)
                    return _entryReport;
                _entryReport = new EntryReport(this);
                return _entryReport;
            }
        }

        public ICostCenterBusiness CostCenter
        {
            get
            {
                if (_costCenter != null)
                    return _costCenter;
                _costCenter = new CostCenterBusiness(this);
                return _costCenter;
            }
        }

        public IReceiptCashBusiness ReceiptCash
        {
            get
            {
                if (_receiptCash != null)
                    return _receiptCash;
                _receiptCash = new ReceiptCashBusiness(this);
                return _receiptCash;
            }
        }

        public IReceiptBondBusiness ReceiptBond
        {
            get
            {
                if (_receiptBond != null)
                    return _receiptBond;
                _receiptBond = new ReceiptBondBusiness(this);
                return _receiptBond;
            }
        }

        public IAccountBusiness Account
        {
            get
            {
                if (_account != null)
                    return _account;
                _account = new AccountBusiness(this);
                return _account;
            }
        }

        public IBankReconciliationBusiness BankReconciliation
        {
            get
            {
                if (_bankReconciliation != null)
                    return _bankReconciliation;
                _bankReconciliation = new BankReconciliationBusiness(this);
                return _bankReconciliation;
            }
        }

        public IClosedReceiptBusiness ClosedReceipt
        {
            get
            {
                if (_closedReceipt != null)
                    return _closedReceipt;
                _closedReceipt = new ClosedReceiptBusiness(this);
                return _closedReceipt;
            }
        }

        public IUserBusiness User
        {
            get
            {
                if (_user != null)
                    return _user;
                _user = new UserBusiness(this);
                return _user;
            }
        }

        public IBankReconciliationReport BankReconciliationReport
        {
            get
            {
                if (_bankReconciliationReport != null)
                    return _bankReconciliationReport;
                _bankReconciliationReport = new App_Business.Documents.BankReconciliationReport(this);
                return _bankReconciliationReport;
            }
        }

        public IManualEntryBusiness ManualEntry
        {
            get
            {
                if (_manualEntry != null)
                    return _manualEntry;
                _manualEntry = new ManualEntryBusiness(this);
                return _manualEntry;
            }
        }

        public INewEntryBusiness NewEntry
        {
            get
            {
                if (_newEntry != null)
                    return _newEntry;
                _newEntry = new NewEntryBusiness(this);
                return _newEntry;
            }
        }

        public IClosingEntryBusiness ClosingEntry
        {
            get
            {
                if (_closingEntry != null)
                    return _closingEntry;
                _closingEntry = new ClosingEntryBusiness(this);
                return _closingEntry;
            }
        }

        public IExternalEntryBusiness ExternalEntry
        {
            get
            {
                if (_externalEntry != null)
                    return _externalEntry;
                _externalEntry = new ExternalEntryBusiness(this);
                return _externalEntry;
            }
        }

        public IClosedBillBusiness ClosedBill
        {
            get
            {
                if (_closedBill != null)
                    return _closedBill;
                _closedBill = new ClosedBillBusiness(this);
                return _closedBill;
            }
        }

        public IUserGroupBusiness UserGroup
        {
            get
            {
                if (_userGroup != null)
                    return _userGroup;
                _userGroup = new UserGroupBusiness(this);
                return _userGroup;
            }
        }

        public ISettingsBusiness Setting
        {
            get
            {
                if (_setting != null)
                    return _setting;
                _setting = new SettingsBusiness(this);
                return _setting;
            }
        }

        public ITrialBalanceReport TrialBalanceReport
        {
            get
            {
                if (_trialBalanceReport != null)
                    return _trialBalanceReport;
                _trialBalanceReport = new TrialBalanceReport(this);
                return _trialBalanceReport;
            }
        }

        public IBillReportBusiness BillReport
        {
            get
            {
                if (_billReport != null)
                    return _billReport;
                _billReport = new BillReportBusiness(this);
                return _billReport;
            }
        }

        public IReceiptReportBusiness ReceiptReport
        {
            get
            {
                if (_receiptReport != null)
                    return _receiptReport;
                _receiptReport = new ReceiptReportBusiness(this);
                return _receiptReport;
            }
        }

        public IAccountStatementReport AccountStatementReport
        {
            get
            {
                if (_accountStatementReport != null)
                    return _accountStatementReport;
                _accountStatementReport = new App_Business.Reports.AccountStatementReport(this);
                return _accountStatementReport;
            }
        }

        public IEstimatedBudgetBusiness EstimatedBudget
        {
            get
            {
                if (_estimatedBudget != null)
                    return _estimatedBudget;
                _estimatedBudget = new EstimatedBudgetBusiness(this);
                return _estimatedBudget;
            }
        }

        public IUserActivityBusiness UserActivity
        {
            get
            {
                if (_userActivity != null)
                    return _userActivity;
                _userActivity = new UserActivityBusiness(this);
                return _userActivity;
            }
        }

        public IFiscalYearBusiness FiscalYear
        {
            get
            {
                if (_fiscalYear != null)
                    return _fiscalYear;
                _fiscalYear = new FiscalYearBusiness(this);
                return _fiscalYear;
            }
        }

        public IGovernmentCustodyBusiness GovernmentCustody
        {
            get
            {
                if (_governmentCustody != null)
                    return _governmentCustody;
                _governmentCustody = new GovernmentCustodyBusiness(this);
                return _governmentCustody;
            }
        }

        public IAuthorizationTransferBusiness AuthorizationTransfer
        {
            get
            {
                if (_authorizationTransfer != null)
                    return _authorizationTransfer;
                _authorizationTransfer = new AuthorizationTransferBusiness(this);
                return _authorizationTransfer;
            }
        }

        public IPastSuspendedBondBusiness PastSuspendedBond
        {
            get
            {
                if (_pastSuspendedBond != null)
                    return _pastSuspendedBond;
                _pastSuspendedBond = new PastSuspendedBondBusiness(this);
                return _pastSuspendedBond;
            }
        }
        public IEarnsAndLossesReport EarnsAndLossesReport
        {
            get
            {
                if (_earnsAndLossesReport != null)
                    return _earnsAndLossesReport;
                _earnsAndLossesReport = new EarnsAndLossesReport(this);
                return _earnsAndLossesReport;
            }
        }
        public IIncomeStatementReport IncomeStatementReport
        {
            get
            {
                if (_incomeStatementReport != null)
                    return _incomeStatementReport;
                _incomeStatementReport = new IncomeStatementReport(this);
                return _incomeStatementReport;
            }
        }
        public IBalanceSheetReport BalanceSheetReport
        {
            get
            {
                if (_balanceSheetReport != null)
                    return _balanceSheetReport;
                _balanceSheetReport = new BalanceSheetReport(this);
                return _balanceSheetReport;
            }
        }
        public IFinalAccountStatementReport FinalAccountStatementReport
        {
            get
            {
                if (_finalAccountStatementReport != null)
                    return _finalAccountStatementReport;
                _finalAccountStatementReport = new FinalAccountStatementReport(this);
                return _finalAccountStatementReport;
            }
        }
        //add by ali alherbade 20-05-2019
        public ICanceledBondBusiness CanceledBond
        {
            get
            {
                if (_CanceledBond != null)
                    return _CanceledBond;
                _CanceledBond = new CanceledBondBusiness(this);
                return _CanceledBond;
            }
        }

        public ICanceledBondTempBusiness CanceledBondTemp
        {
            get
            {
                if (_CanceledBond != null)
                    return _CanceledBondTemp;
                _CanceledBondTemp = new CanceledBondTempBusiness(this);
                return _CanceledBondTemp;
            }
        }
        public IBondBusiness Bond
        {
            get
            {
                if (_Bond != null)
                    return _Bond;
                _Bond = new BondBusiness(this);
                return _Bond;
            }
        }
        public IRevenuesBusiness Revenues
        {
            get
            {
                if (_Revenues != null)
                    return _Revenues;
                _Revenues = new RevenuesBusiness(this);
                return _Revenues;
            }
        }
        public IExpensesWithoutNoticeBusiness ExpensesWithoutNotice
        {
            get
            {
                if (_ExpensesWithoutNotice != null)
                    return _ExpensesWithoutNotice;
                _ExpensesWithoutNotice = new ExpensesWithoutNoticeBusiness(this);
                return _ExpensesWithoutNotice;
            }
        }
        public IArchiveBusiness Archive
        {
            get
            {
                if (_archiveBusiness != null)
                    return _archiveBusiness;
                _archiveBusiness = new ArchiveBusiness(this);
                return _archiveBusiness;
            }
        }
        public ICashflowstatementReport CashflowstatementReport
        {
            get
            {
                if (_CashflowstatementReport != null)
                    return _CashflowstatementReport;
                _CashflowstatementReport = new CashflowstatementReport(this);
                return _CashflowstatementReport;
            }
        }
        public ISaleInvoiceBusiness SaleInvoice
        {
            get
            {
                if (_SaleInvoice != null)
                    return _SaleInvoice;
                _SaleInvoice = new SaleInvoiceBusiness(this);
                return _SaleInvoice;
            }
        }
        public IClosedSaleInvoiceBusiness ClosedSaleInvoice
        {
            get
            {
                if (_ClosedSaleInvoice != null)
                    return _ClosedSaleInvoice;
                _ClosedSaleInvoice = new ClosedSaleInvoiceBusiness(this);
                return _ClosedSaleInvoice;
            }
        }
        
    }
}