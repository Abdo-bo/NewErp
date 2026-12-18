using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.EntityCore.Repositories;
using Almotkaml.Accounting.EntityCore.Resources;
using Almotkaml.Accounting.Repository;
using Almotkaml.Erp.Accounting.Repository;
using Almotkaml.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Resources;
using IAccountingManualRepository = Almotkaml.Accounting.Repository.IAccountingManualRepository;

namespace Almotkaml.Accounting.EntityCore
{
	public class UnitOfWork : IUnitOfWork, IErpUnitOfWork
	{
		private readonly AppConfig _appConfig;
		private IActivityRepository _activities;
		private IAssetGroupRepository _assetGroups;
		private IAssetRepository _assets;
		private IAssetGroupFieldRepository _assetGroupFields;
		private IAssetFieldRepository _assetFields;
		private ICustodyRepository _custodies;
		private ICustodyDetailRepository _custodyDetails;
		private ICompanyInfoRepository _companyInfo;
		private IAuthorizationRepository _authorizations;
		private IBillBondRepository _billBonds;
		private IBillCashRepository _billCashs;
		private IBillBondDetailRepository _billBondDetails;
		private IBillCashDetailRepository _billCashDetails;
		private IAccountingLevelRepository _accountingLevel;
		private AccountingManualRepository _accountingManuals;
		private IUserRepository _users;
		private IUserGroupRepository _userGroups;
		private IReceiptBondRepository _receiptBonds;
		private IReceiptCashRepository _receiptCashs;
		private IReceiptBondDetailRepository _receiptBondDetails;
		private IReceiptCashDetailRepository _receiptCashDetails;
		private CostCenterRepository _costCenters;
		private IEntryRepository _entries;
		private IEntryDetailRepository _entryDetails;
		private ISettingRepository _settings;
		private IEstimatedBudgetDetailRepository _estimatedBudgetDetails;
		private IEstimatedBudgetRepository _estimatedBudgets;
		private IFiscalYearRepository _fiscalYears;
		private IGovernmentBillRepository _governmentBills;
		private IGovernmentCustodyRepository _governmentCustodies;
		private IGovernmentCustodyDetailRepository _governmentCustodyDetails;
		private IAuthorizationTransferRepository _authorizationTransfers;
        private IAuthorizationTransferDetailRepository _authorizationTransferDetails; 
        private INotificationRepository _notifications;
		private IBankReconciliationRepository _bankReconciliations;
		private IBankReconciliationDetailRepository _bankReconciliationDetails;
		private IPastSuspendedBondRepository _pastSuspendedBonds;
        private IRevenuesRepository _revenues;
        private ICanceledBondRepository _canceledBonds;
		private ICanceledBondTempRepository _canceledBondsTemp;
        private IExpensesWithoutNoticeRepository _expensesWithoutNotice;
        private IGovernmentBillDetailRepository _governmentBillDetails;
        private ICashflowstatementRepository _cashflowstatements;
        private ICashflowstatementDetailRepository _cashflowstatementDetails;
        private ISaleInvoiceRepository _saleInvoice;





        private UnitOfWork(AppConfig appConfig, int loggedInUserId = 0)
		{
			_appConfig = appConfig;
			Check.NotNull(appConfig, nameof(appConfig));
			DbContext = new AccountingDbContext(appConfig.ConnectionString, loggedInUserId);

			if (!DbContext.Database.GetPendingMigrations().Any())
				return;

			DbContext.Database.Migrate();
			SeedData.Load(DbContext);
		}

		private AccountingDbContext DbContext { get; }
		public void Dispose() => DbContext.Dispose();

		public bool TryComplete()
		{
			try
			{
				DbContext.SaveChanges();
			}
			catch (Exception e)
			{
				Message = Messages.Error;

				if (!(e.InnerException?.Message.Contains("table \"dbo.") ?? false))
					return false;

				var tableName = e.InnerException.Message.Between("table \"dbo.", '"');

				if (string.IsNullOrWhiteSpace(tableName))
				{
					Message = Messages.UnableToDeleteRecord;
					return false;
				}

				Message = Messages.UnableToDelete + " "
						  + new ResourceManager(typeof(Tables)).GetString(tableName);
				return false;
			}

			return true;
		}

		public void Complete(Expression<Func<Notify, bool>> expression)
		{
			if (expression != null)
				DbContext.Activities.Add(Activity.New(DbContext.LoggedInUserId, expression.ToExpressionTarget()));

			Complete();
		}

		public bool TryComplete(Expression<Func<Notify, bool>> expression)
		{
			if (expression != null)
				DbContext.Activities.Add(Activity.New(DbContext.LoggedInUserId, expression.ToExpressionTarget()));

			return TryComplete();
		}

		public void Complete()
		{
			try
			{
				DbContext.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception(e.ToString());
			}
		}

		public bool BackUp(string path)
		{
			var cn = new SqlConnection(_appConfig.ConnectionString);

			if (cn.State != ConnectionState.Open)
				cn.Open();

			if (string.IsNullOrWhiteSpace(path))
			{
				const string folder = @"D:\" + nameof(Accounting) + "BackUp";

				Directory.CreateDirectory(folder);

				path = folder + @"\A" + DateTime.Now.ToString("yyMMddHHmmss") + ".bak";
			}

			var cmd = new SqlCommand
			{
				CommandText = @"BACKUP DATABASE " + _appConfig.DbName
							  + @" TO DISK = '" + path + "'",
				CommandType = CommandType.Text,
				Connection = cn
			};

			cmd.ExecuteReader();
			cn.Close();
			return true;
		}

		public bool Restore(string location)
		{
			try
			{
				var con = new SqlConnection(_appConfig.ConnectionString);

				if (con.State != ConnectionState.Open)
					con.Open();

				var sqlStmt2 = "ALTER DATABASE " + _appConfig.DbName + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
				var bu2 = new SqlCommand(sqlStmt2, con);
				bu2.ExecuteNonQuery();

				var sqlStmt3 = "USE MASTER RESTORE DATABASE  " + _appConfig.DbName + " FROM DISK= '" + location + "' WITH REPLACE;";
				var bu3 = new SqlCommand(sqlStmt3, con);
				bu3.ExecuteNonQuery();

				var sqlStmt4 = "ALTER DATABASE  " + _appConfig.DbName + " SET MULTI_USER";
				var bu4 = new SqlCommand(sqlStmt4, con);
				bu4.ExecuteNonQuery();

				con.Close();
			}
			catch
			{
				return false;
			}

			return true;
		}

		public string Message { get; internal set; }

		public IActivityRepository Activities
		{
			get
			{
				if (_activities != null)
					return _activities;

				_activities = new ActivityRepository(DbContext, this);
				return _activities;
			}
		}

		public IAssetGroupRepository AssetGroups
		{
			get
			{
				if (_assetGroups != null)
					return _assetGroups;

				_assetGroups = new AssetGroupRepository(DbContext, this);
				return _assetGroups;
			}
		}

		public IAssetRepository Assets
		{
			get
			{
				if (_assets != null)
					return _assets;

				_assets = new AssetRepository(DbContext, this);
				return _assets;
			}
		}

		public IAssetGroupFieldRepository AssetGroupFields
		{
			get
			{
				if (_assetGroupFields != null)
					return _assetGroupFields;

				_assetGroupFields = new AssetGroupFieldRepository(DbContext, this);
				return _assetGroupFields;
			}
		}

		public IAssetFieldRepository AssetFields
		{
			get
			{
				if (_assetFields != null)
					return _assetFields;

				_assetFields = new AssetFieldRepository(DbContext, this);
				return _assetFields;
			}
		}

		public ICustodyRepository Custodies
		{
			get
			{
				if (_custodies != null)
					return _custodies;

				_custodies = new CustodyRepository(DbContext, this);
				return _custodies;
			}
		}

		public ICustodyDetailRepository CustodyDetails
		{
			get
			{
				if (_custodyDetails != null)
					return _custodyDetails;

				_custodyDetails = new CustodyDetailRepository(DbContext, this);
				return _custodyDetails;
			}
		}

		public ICompanyInfoRepository CompanyInfo
		{
			get
			{
				if (_companyInfo != null)
					return _companyInfo;

				_companyInfo = new CompanyInfoRepository(DbContext, this);
				return _companyInfo;
			}
		}

		public IAuthorizationRepository Authorizations
		{
			get
			{
				if (_authorizations != null)
					return _authorizations;

				_authorizations = new AuthorizationRepository(DbContext, this);
				return _authorizations;
			}
		}

		public IBillBondRepository BillBonds
		{
			get
			{
				if (_billBonds != null)
					return _billBonds;

				_billBonds = new BillBondRepository(DbContext, this);
				return _billBonds;
			}
		}

		public IBillCashRepository BillCashs
		{
			get
			{
				if (_billCashs != null)
					return _billCashs;

				_billCashs = new BillCashRepository(DbContext, this);
				return _billCashs;
			}
		}

		public IBillBondDetailRepository BillBondDetails
		{
			get
			{
				if (_billBondDetails != null)
					return _billBondDetails;

				_billBondDetails = new BillBondDetailRepository(DbContext, this);
				return _billBondDetails;
			}
		}

		public IBillCashDetailRepository BillCashDetails
		{
			get
			{
				if (_billCashDetails != null)
					return _billCashDetails;

				_billCashDetails = new BillCashDetailRepository(DbContext, this);
				return _billCashDetails;
			}
		}

		public IAccountingLevelRepository AccountingLevel
		{
			get
			{
				if (_accountingLevel != null)
					return _accountingLevel;

				_accountingLevel = new AccountingLevelRepository(DbContext, this);
				return _accountingLevel;
			}
		}

		public IAccountingManualRepository AccountingManuals
		{
			get
			{
				if (_accountingManuals != null)
					return _accountingManuals;

				_accountingManuals = new AccountingManualRepository(DbContext, this);
				return _accountingManuals;
			}
		}

		public ICanceledBondRepository CanceledBonds
		{
			get
			{
				if (_canceledBonds != null)
					return _canceledBonds;

				_canceledBonds = new CanceledBondRepository(DbContext, this);
				return _canceledBonds;
			}
		}
	 public ICanceledBondTempRepository CanceledBondsTemp
		{
			get
			{
				if (_canceledBondsTemp != null)
					return _canceledBondsTemp;

				_canceledBondsTemp = new CanceledBondTempRepository(DbContext, this);
				return _canceledBondsTemp;
			}
		}
		public IUserRepository Users
		{
			get
			{
				if (_users != null)
					return _users;

				_users = new UserRepository(DbContext, this);
				return _users;
			}
		}

		public IUserGroupRepository UserGroups
		{
			get
			{
				if (_userGroups != null)
					return _userGroups;

				_userGroups = new UserGroupRepository(DbContext, this);
				return _userGroups;
			}
		}

		public IReceiptBondRepository ReceiptBonds
		{
			get
			{
				if (_receiptBonds != null)
					return _receiptBonds;

				_receiptBonds = new ReceiptBondRepository(DbContext, this);
				return _receiptBonds;
			}
		}

		public IReceiptCashRepository ReceiptCashs
		{
			get
			{
				if (_receiptCashs != null)
					return _receiptCashs;

				_receiptCashs = new ReceiptCashRepository(DbContext, this);
				return _receiptCashs;
			}
		}

		public IReceiptBondDetailRepository ReceiptBondDetails
		{
			get
			{
				if (_receiptBondDetails != null)
					return _receiptBondDetails;

				_receiptBondDetails = new ReceiptBondDetailRepository(DbContext, this);
				return _receiptBondDetails;
			}
		}

		public IReceiptCashDetailRepository ReceiptCashDetails
		{
			get
			{
				if (_receiptCashDetails != null)
					return _receiptCashDetails;

				_receiptCashDetails = new ReceiptCashDetailRepository(DbContext, this);
				return _receiptCashDetails;
			}
		}

		public Repository.ICostCenterRepository CostCenters
		{
			get
			{
				if (_costCenters != null)
					return _costCenters;

				_costCenters = new CostCenterRepository(DbContext, this);
				return _costCenters;
			}
		}

		public IEntryRepository Entries
		{
			get
			{
				if (_entries != null)
					return _entries;

				_entries = new EntryRepository(DbContext, this);
				return _entries;
			}
		}

		public IEntryDetailRepository EntryDetails
		{
			get
			{
				if (_entryDetails != null)
					return _entryDetails;

				_entryDetails = new EntryDetailRepository(DbContext, this);
				return _entryDetails;
			}
		}

		public ISettingRepository Settings
		{
			get
			{
				if (_settings != null)
					return _settings;

				_settings = new SettingRepository(DbContext, this);
				return _settings;
			}
		}

		public IEstimatedBudgetDetailRepository EstimatedBudgetDetails
		{
			get
			{
				if (_estimatedBudgetDetails != null)
					return _estimatedBudgetDetails;

				_estimatedBudgetDetails = new EstimatedBudgetDetailRepository(DbContext, this);
				return _estimatedBudgetDetails;
			}
		}

		public IEstimatedBudgetRepository EstimatedBudgets
        {
            get
            {
                if (_estimatedBudgets != null)
                    return _estimatedBudgets;

                _estimatedBudgets = new EstimatedBudgetRepository(DbContext, this);
                return _estimatedBudgets;
            }

        }

            public ICashflowstatementRepository Cashflowstatements
        {
            get
            {
                if (_cashflowstatements != null)
                    return _cashflowstatements;

                _cashflowstatements = new CashflowstatementRepository(DbContext, this);
                return _cashflowstatements;
            }
        }
        
        public ICashflowstatementDetailRepository CashflowstatementDetails
        {
            get
            {
                if (_cashflowstatementDetails != null)
                    return _cashflowstatementDetails;

                _cashflowstatementDetails = new CashflowstatementDetailRepository(DbContext, this);
                return _cashflowstatementDetails;
            }
        }
      


        public IFiscalYearRepository FiscalYears
		{
			get
			{
				if (_fiscalYears != null)
					return _fiscalYears;

				_fiscalYears = new FiscalYearsRepository(DbContext, this);
				return _fiscalYears;
			}
		}

		public IGovernmentBillRepository GovernmentBills
		{
			get
			{
				if (_governmentBills != null)
					return _governmentBills;

				_governmentBills = new GovernmentBillRepository(DbContext, this);
				return _governmentBills;
			}
		}

		public IGovernmentCustodyRepository GovernmentCustodies
		{
			get
			{
				if (_governmentCustodies != null)
					return _governmentCustodies;

				_governmentCustodies = new GovernmentCustodyRepository(DbContext, this);
				return _governmentCustodies;
			}
		}

		public IGovernmentCustodyDetailRepository GovernmentCustodyDetails
		{
			get
			{
				if (_governmentCustodyDetails != null)
					return _governmentCustodyDetails;

				_governmentCustodyDetails = new GovernmentCustodyDetailRepository(DbContext, this);
				return _governmentCustodyDetails;
			}
		}

		public IAuthorizationTransferRepository AuthorizationTransfers
		{
			get
			{
				if (_authorizationTransfers != null)
					return _authorizationTransfers;

				_authorizationTransfers = new AuthorizationTransferRepository(DbContext, this);
				return _authorizationTransfers;
			}
		}
        public IAuthorizationTransferDetailRepository AuthorizationTransferDetails
        {
            get
            {
                if (_authorizationTransferDetails != null)
                    return _authorizationTransferDetails;

                _authorizationTransferDetails = new AuthorizationTransferDetailRepository(DbContext, this);
                return _authorizationTransferDetails;
            }
        }
        public INotificationRepository Notifications
		{
			get
			{
				if (_notifications != null)
					return _notifications;

				_notifications = new NotificationRepository(DbContext);
				return _notifications;
			}
		}

		public IBankReconciliationRepository BankReconciliations
		{
			get
			{
				if (_bankReconciliations != null)
					return _bankReconciliations;

				_bankReconciliations = new BankReconciliationRepository(DbContext, this);
				return _bankReconciliations;
			}
		}

		public IBankReconciliationDetailRepository BankReconciliationDetails
		{
			get
			{
				if (_bankReconciliationDetails != null)
					return _bankReconciliationDetails;

				_bankReconciliationDetails = new BankReconciliationDetailRepository(DbContext);
				return _bankReconciliationDetails;
			}
		}

		public IPastSuspendedBondRepository PastSuspendedBonds
		{
			get
			{
				if (_pastSuspendedBonds != null)
					return _pastSuspendedBonds;

				_pastSuspendedBonds = new PastSuspendedBondRepository(DbContext);
				return _pastSuspendedBonds;
			}
		}

        public IRevenuesRepository Revenues
        {
            get
            {
                if (_revenues != null)
                    return _revenues;

                _revenues = new RevenuesRepository(DbContext);
                return _revenues;
            }
        }

        Erp.Accounting.Repository.IAccountingManualRepository IErpUnitOfWork.AccountingManuals
		{
			get
			{
				if (_accountingManuals != null)
					return _accountingManuals;

				_accountingManuals = new AccountingManualRepository(DbContext, this);
				return _accountingManuals;
			}
		}

		Erp.Accounting.Repository.ICostCenterRepository IErpUnitOfWork.CostCenters
		{
			get
			{
				if (_costCenters != null)
					return _costCenters;

				_costCenters = new CostCenterRepository(DbContext, this);
				return _costCenters;
			}
		}

        public IExpensesWithoutNoticeRepository ExpensesWithoutNotice
        {
            get
            {
                if (_expensesWithoutNotice != null)
                    return _expensesWithoutNotice;

                _expensesWithoutNotice = new ExpensesWithoutNoticeRepository(DbContext,this);
                return _expensesWithoutNotice;
            }
        }
        public IGovernmentBillDetailRepository GovernmentBillDetails
        {
            get
            {
                if (_governmentBillDetails != null)
                    return _governmentBillDetails;

                _governmentBillDetails = new GovernmentBillDetailRepository(DbContext, this);
                return _governmentBillDetails;
            }
        }

       
        public ISaleInvoiceRepository SaleInvoices
        {
            get
            {
                if (_saleInvoice != null)
                    return _saleInvoice;

                _saleInvoice = new SaleInvoiceRepository(DbContext, this);
                return _saleInvoice;
            }
        }

    }
}
