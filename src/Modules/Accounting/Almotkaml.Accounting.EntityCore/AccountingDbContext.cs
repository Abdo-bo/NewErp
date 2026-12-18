using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.EntityCore.Entities;
using Almotkaml.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore
{
    public class AccountingDbContext : DbContext
    {
        private readonly string _connectionString;
        internal int LoggedInUserId { get; set; }
        public AccountingDbContext() { }

        public AccountingDbContext(string connectionString, int loggedInUserId)
        {
            _connectionString = connectionString;
            LoggedInUserId = loggedInUserId;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserGroup>(Configurations.ConfigureUserGroup);
            modelBuilder.Entity<User>(Configurations.ConfigureUser);
            modelBuilder.Entity<Activity>(Configurations.ConfigureActivity);
            modelBuilder.Entity<Notification>(Configurations.ConfigureNotification);
            modelBuilder.Entity<Setting>(Configurations.ConfigureSetting);
            modelBuilder.Entity<AccountingLevel>(Configurations.ConfigureAccountingLevel);
            modelBuilder.Entity<AccountingManual>(Configurations.ConfigureAccountingManual);
            modelBuilder.Entity<CostCenter>(Configurations.ConfigureCostCenter);
            modelBuilder.Entity<Entry>(Configurations.ConfigureEntry);
            modelBuilder.Entity<EntryDetail>(Configurations.ConfigureEntryDetail);
            modelBuilder.Entity<BillBond>(Configurations.ConfigureBillBond);
            modelBuilder.Entity<BillBondDetail>(Configurations.ConfigureBillBondDetail);
            modelBuilder.Entity<BillCash>(Configurations.ConfigureBillCash);
            modelBuilder.Entity<BillCashDetail>(Configurations.ConfigureBillCashDetail);
            modelBuilder.Entity<ReceiptBond>(Configurations.ConfigureReceiptBond);
            modelBuilder.Entity<ReceiptBondDetail>(Configurations.ConfigureReceiptBondDetail);
            modelBuilder.Entity<ReceiptCash>(Configurations.ConfigureReceiptCash);
            modelBuilder.Entity<ReceiptCashDetail>(Configurations.ConfigureReceiptCashDetail);
            modelBuilder.Entity<EstimatedBudget>(Configurations.ConfigureEstimatedBudget);
            modelBuilder.Entity<EstimatedBudgetDetail>(Configurations.ConfigureEstimatedBudgetDetail);
            modelBuilder.Entity<Cashflowstatement>(Configurations.ConfigureCashflowstatement);
            modelBuilder.Entity<CashflowstatementDetail>(Configurations.ConfigureCashflowstatementDetail);
            modelBuilder.Entity<Info>(Configurations.ConfigureInfo);
            modelBuilder.Entity<AssetGroup>(Configurations.ConfigureAssetGroup);
            modelBuilder.Entity<Asset>(Configurations.ConfigureAsset);
            modelBuilder.Entity<AssetGroupField>(Configurations.ConfigureAssetGroupField);
            modelBuilder.Entity<AssetField>(Configurations.ConfigureAssetField);
            modelBuilder.Entity<Custody>(Configurations.ConfigureCustody);
            modelBuilder.Entity<CustodyDetail>(Configurations.ConfigureCustodyDetail);
            modelBuilder.Entity<FiscalYear>(Configurations.ConfigureFiscalYear);
            modelBuilder.Entity<GovernmentBill>(Configurations.ConfigureGovernmentBill);
            modelBuilder.Entity<GovernmentBillDetail>(Configurations.ConfigureGovernmentBillDetail);
            modelBuilder.Entity<BaseAuthorization>(Configurations.ConfigureBaseAuthorization);
            modelBuilder.Entity<BaseAuthorizationDetail>(Configurations.ConfigureBaseAuthorizationDetail);
            modelBuilder.Entity<Authorization>(Configurations.ConfigureAuthorization);
            modelBuilder.Entity<AuthorizationDetail>(Configurations.ConfigureAuthorizationDetail);
            modelBuilder.Entity<GovernmentCustody>(Configurations.ConfigureGovernmentCustody);
            modelBuilder.Entity<GovernmentCustodyDetail>(Configurations.ConfigureGovernmentCustodyDetail);
            modelBuilder.Entity<AuthorizationTransfer>(Configurations.ConfigureAuthorizationTransfer);
            modelBuilder.Entity<AuthorizationTransferDetail>(Configurations.ConfigureAuthorizationTransferDetail);
            modelBuilder.Entity<GovernmentBillImage>(Configurations.ConfigureBillImage);
            modelBuilder.Entity<GovernmentCustodyImage>(Configurations.ConfigureCustodyImage);
            modelBuilder.Entity<EntryImage>(Configurations.ConfigureEntryImage);
            modelBuilder.Entity<BankReconciliation>(Configurations.ConfigureBankReconciliation);
            modelBuilder.Entity<BankReconciliationDetail>(Configurations.ConfigureBankReconciliationDetail);
            modelBuilder.Entity<PastSuspendedBond>(Configurations.ConfigurePastSuspendedBond);
            modelBuilder.Entity<CanceledBondes>(Configurations.ConfigureCanceledBond);
            modelBuilder.Entity<CanceledBondesTemp>(Configurations.ConfigureCanceledBondTemp);
            modelBuilder.Entity<Revenue>(Configurations.ConfigureRevenue);
            modelBuilder.Entity<ExpensesWithoutNotice>(Configurations.ConfigureExpensesWithoutNotice);
            modelBuilder.Entity<DeletedBillBond>(DeletableEntitiesConfigurations.ConfigureBillBond);
            modelBuilder.Entity<DeletedBillBondDetail>(DeletableEntitiesConfigurations.ConfigureBillBondDetail);
            modelBuilder.Entity<DeletedBillCash>(DeletableEntitiesConfigurations.ConfigureBillCash);
            modelBuilder.Entity<DeletedBillCashDetail>(DeletableEntitiesConfigurations.ConfigureBillCashDetail);
            modelBuilder.Entity<DeletedEntry>(DeletableEntitiesConfigurations.ConfigureEntry);
            modelBuilder.Entity<DeletedEntryDetail>(DeletableEntitiesConfigurations.ConfigureEntryDetail);
            modelBuilder.Entity<DeletedReceiptBond>(DeletableEntitiesConfigurations.ConfigureReceiptBond);
            modelBuilder.Entity<DeletedReceiptBondDetail>(DeletableEntitiesConfigurations.ConfigureReceiptBondDetail);
            modelBuilder.Entity<DeletedReceiptCash>(DeletableEntitiesConfigurations.ConfigureReceiptCash);
            modelBuilder.Entity<DeletedReceiptCashDetail>(DeletableEntitiesConfigurations.ConfigureReceiptCashDetail);
            modelBuilder.Entity<DeletedCustody>(DeletableEntitiesConfigurations.ConfigureDeletedCustody);
            modelBuilder.Entity<DeletedCustodyDetail>(DeletableEntitiesConfigurations.ConfigureDeletedCustodyDetail);
            modelBuilder.Entity<DeletedGovernmentBill>(DeletableEntitiesConfigurations.ConfigureDeletedGovernmentBill);
            modelBuilder.Entity<DeletedGovernmentCustody>(DeletableEntitiesConfigurations.ConfigureDeletedGovernmentCustody);
            modelBuilder.Entity<DeletedGovernmentCustodyDetail>(DeletableEntitiesConfigurations.ConfigureDeletedGovernmentCustodyDetail);
            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (_connectionString == null)
            {
                optionsBuilder.UseSqlServer("Server=.; Database=AlmotkamlAccountingardo; Integrated security=true;");
                return;
            }
            optionsBuilder.UseSqlServer(_connectionString);
        }

        public override int SaveChanges()
        {
            ChangeTracker.DetectChanges();

            SaveUserGroups();
            SaveUsers();

            // Added Entries
            var addedEntries = ChangeTracker.Entries().Where(e => e.State == EntityState.Added);

            foreach (var entry in addedEntries)
            {
                if (entry.Properties.Any(p => p.Metadata.Name == Configurations.DateCreated))
                    entry.Property(Configurations.DateCreated).CurrentValue = DateTime.UtcNow;

                if (entry.Properties.Any(p => p.Metadata.Name == Configurations.CreatedBy))
                    entry.Property(Configurations.CreatedBy).CurrentValue = LoggedInUserId;
            }


            // Modified Entries
            var modifiedEntries = ChangeTracker.Entries().Where(e => e.State == EntityState.Modified);

            foreach (var entry in modifiedEntries)
            {
                if (entry.Properties.Any(p => p.Metadata.Name == Configurations.DateModified))
                    entry.Property(Configurations.DateModified).CurrentValue = DateTime.UtcNow;

                if (entry.Properties.Any(p => p.Metadata.Name == Configurations.ModifiedBy))
                    entry.Property(Configurations.ModifiedBy).CurrentValue = LoggedInUserId;
            }

            // Prefent removing used accounts 
            if (ChangeTracker.Entries<AccountingManual>()
                .Where(e => e.State == EntityState.Deleted)
                .Any(entry => ManualIsUsed(entry.Entity)))
                throw new Exception("Unable to remove parent account",
                    new Exception("Unable to remove parent account"));

            // Deleted Entries
            DeleteBillBonds();
            DeleteBillBondDetails();
            DeleteBillCashes();
            DeleteBillCashDetails();
            DeleteEntries();
            DeleteEntryDetails();
            DeleteReceiptBonds();
            DeleteReceiptBondDetails();
            DeleteReceiptCashes();
            DeleteReceiptCashDetails();
            DeleteCustodies();
            DeleteCustodyDetails();
            DeleteGovernmentBills();
            DeleteGovernmentCustodies();
            DeleteGovernmentCustodyDetails();

            return base.SaveChanges();
        }
        //add by ali alherbade 28-2019
        //public DbSet<CanceledBondesTemp> CanceledBondesTemps { get; set; }

        //
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetGroup> AssetGroups { get; set; }
        public DbSet<AssetField> AssetFields { get; set; }
        public DbSet<AssetGroupField> AssetGroupFields { get; set; }
        public DbSet<Custody> Custodies { get; set; }
        public DbSet<CustodyDetail> CustodyDetails { get; set; }
        public DbSet<Info> Info { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<BankReconciliation> BankReconciliations { get; set; }
        public DbSet<BankReconciliationDetail> BankReconciliationDetails { get; set; }
        public DbSet<PastSuspendedBond> PastSuspendedBonds { get; set; }
        public DbSet<CanceledBondes> CanceledBondes { get; set; }
	public DbSet<CanceledBondesTemp> CanceledBondesTemp { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AccountingManual> AccountingManuals { get; set; }
        public DbSet<AccountingLevel> AccountingLevels { get; set; }
        public DbSet<CostCenter> CostCenters { get; set; }
        public DbSet<Entry> Entries { get; set; }
        public DbSet<EntryDetail> EntryDetails { get; set; }
        public DbSet<BillBond> BillBonds { get; set; }
        public DbSet<BillBondDetail> BillBondDetails { get; set; }
        public DbSet<BillCash> BillCashes { get; set; }
        public DbSet<BillCashDetail> BillCashDetails { get; set; }
        public DbSet<ReceiptBond> ReceiptBonds { get; set; }
        public DbSet<ReceiptBondDetail> ReceiptBondDetails { get; set; }
        public DbSet<ReceiptCash> ReceiptCashes { get; set; }
        public DbSet<ReceiptCashDetail> ReceiptCashDetails { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<EstimatedBudget> EstimatedBudgets { get; set; }
        public DbSet<Cashflowstatement> Cashflowstatements { get; set; }
        public DbSet<CashflowstatementDetail> CashflowstatementDetail { get; set; }
        public DbSet<EstimatedBudgetDetail> EstimatedBudgetDetails { get; set; }
        public DbSet<FiscalYear> FiscalYears { get; set; }
        public DbSet<GovernmentBill> GovernmentBills { get; set; }
        public DbSet<GovernmentBillDetail> GovernmentBillDetail { get; set; }
        public DbSet<BaseAuthorization> BaseAuthorizations { get; set; }
        public DbSet<BaseAuthorizationDetail> BaseAuthorizationDetails { get; set; }
        public DbSet<Authorization> Authorizations { get; set; }
        public DbSet<AuthorizationDetail> AuthorizationDetails { get; set; }
        public DbSet<GovernmentCustody> GovernmentCustodies { get; set; }
        public DbSet<GovernmentCustodyDetail> GovernmentCustodyDetails { get; set; }
        public DbSet<AuthorizationTransfer> AuthorizationTransfers { get; set; }
        public DbSet<AuthorizationTransferDetail> AuthorizationTransferDetail { get; set; }
        public DbSet<GovernmentBillImage> GovernmentBillImages { get; set; }
        public DbSet<GovernmentCustodyImage> GovernmentCustodyImages { get; set; }
        public DbSet<EntryImage> EntryImages { get; set; }
        public DbSet<Revenue> Revenues { get; set; }
        public DbSet<ExpensesWithoutNotice> ExpensesWithoutNotices { get; set; }
        public DbSet<SaleInvoice> SaleInvoices { get; set; }

        public DbSet<DeletedBillBond> DeletedBillBonds { get; set; }
        public DbSet<DeletedBillBondDetail> DeletedBillBondDetails { get; set; }
        public DbSet<DeletedBillCash> DeletedBillCashes { get; set; }
        public DbSet<DeletedBillCashDetail> DeletedBillCashDetails { get; set; }
        public DbSet<DeletedEntry> DeletedEntries { get; set; }
        public DbSet<DeletedEntryDetail> DeletedEntryDetails { get; set; }
        public DbSet<DeletedReceiptBond> DeletedReceiptBonds { get; set; }
        public DbSet<DeletedReceiptBondDetail> DeletedReceiptBondDetails { get; set; }
        public DbSet<DeletedReceiptCash> DeletedReceiptCashes { get; set; }
        public DbSet<DeletedReceiptCashDetail> DeletedReceiptCashDetails { get; set; }
        public DbSet<DeletedCustody> DeletedCustodies { get; set; }
        public DbSet<DeletedCustodyDetail> DeletedCustodyDetails { get; set; }
        public DbSet<DeletedGovernmentBill> DeletedGovernmentBills { get; set; }
        public DbSet<DeletedGovernmentCustody> DeletedGovernmentCustodies { get; set; }
        public DbSet<DeletedGovernmentCustodyDetail> DeletedGovernmentCustodyDetails { get; set; }

        private void SaveUserGroups()
        {
            var userGroupEntries = ChangeTracker
                .Entries<UserGroup>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Unchanged);

            foreach (var userGroup in userGroupEntries)
            {
                var permissions = userGroup.Entity.Permissions.ToSerializedObject();
                if (permissions != userGroup.Property<string>(Configurations.Column(nameof(UserGroup.Permissions))).CurrentValue)
                {
                    userGroup.Property<string>(Configurations.Column(nameof(UserGroup.Permissions))).CurrentValue = permissions;

                    if (userGroup.State == EntityState.Unchanged)
                        userGroup.State = EntityState.Modified;
                }
            }
        }
        private void SaveUsers()
        {
            var userEntries = ChangeTracker
                .Entries<User>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Unchanged);

            foreach (var user in userEntries)
            {
                var notify = user.Entity.Notify.ToSerializedObject();
                if (notify != user.Property<string>(Configurations.Column(nameof(User.Notify))).CurrentValue)
                {
                    user.Property<string>(Configurations.Column(nameof(User.Notify))).CurrentValue = notify;

                    var passwordProperty = user.Property(nameof(user.Entity.Password));

                    if (user.State == EntityState.Added || passwordProperty.OriginalValue != passwordProperty.CurrentValue)
                        user.Entity.SetValue(u => u.Password, user.Entity.Password.ToMd5());

                    if (user.State == EntityState.Unchanged)
                        user.State = EntityState.Modified;
                }
            }
        }


        private void DeleteBillBonds()
        {
            var deletedEntries = ChangeTracker.Entries<BillBond>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedBillBond()
                {
                    Date = entry.Entity.Date,
                    Number = entry.Entity.Number,
                    BillBondId = entry.Entity.BillBondId,
                    EntryId = entry.Entity.EntryId,
                    IsClosed = entry.Entity.IsClosed,
                    ToAccountingManualId = entry.Entity.ToAccountingManualId,
                    Receiver = entry.Entity.Receiver,
                    BondNumber = entry.Entity.BondNumber.ToString(),
                    IsReconciled = entry.Entity.IsReconciled,
                    DeletedBy = LoggedInUserId,
                });
                var billBondDetails = BillBondDetails
                    .Where(o => o.BillBondId == entry.Entity.BillBondId);
                RemoveRange(billBondDetails);
            }
        }
        private void DeleteBillBondDetails()
        {
            var deletedEntries = ChangeTracker.Entries<BillBondDetail>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedBillBondDetail()
                {
                    BillBondId = entry.Entity.BillBondId,
                    BillBondDetailId = entry.Entity.BillBondDetailId,
                    Value = entry.Entity.Value,
                    FromAccountingManualId = entry.Entity.FromAccountingManualId,
                    CostCenterId = entry.Entity.CostCenterId,
                    AuthorizationNumber = entry.Entity.AuthorizationNumber,
                    DocumentNumber = entry.Entity.DocumentNumber,
                    Notes = entry.Entity.Notes,
                    ExchangeRate = entry.Entity.ExchangeRate,
                    DeletedBy = LoggedInUserId,
                });
            }
        }

        private void DeleteBillCashes()
        {
            var deletedEntries = ChangeTracker.Entries<BillCash>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedBillCash()
                {
                    Date = entry.Entity.Date,
                    Number = entry.Entity.Number,
                    BillCashId = entry.Entity.BillCashId,
                    EntryId = entry.Entity.EntryId,
                    IsClosed = entry.Entity.IsClosed,
                    ToAccountingManualId = entry.Entity.ToAccountingManualId,
                    Receiver = entry.Entity.Receiver,
                    DeletedBy = LoggedInUserId,
                });
                var billCashDetails = BillCashDetails
                    .Where(o => o.BillCashId == entry.Entity.BillCashId);
                RemoveRange(billCashDetails);
            }
        }
        private void DeleteBillCashDetails()
        {
            var deletedEntries = ChangeTracker.Entries<BillCashDetail>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedBillCashDetail()
                {
                    BillCashId = entry.Entity.BillCashId,
                    BillCashDetailId = entry.Entity.BillCashDetailId,
                    Value = entry.Entity.Value,
                    FromAccountingManualId = entry.Entity.FromAccountingManualId,
                    CostCenterId = entry.Entity.CostCenterId,
                    AuthorizationNumber = entry.Entity.AuthorizationNumber,
                    DocumentNumber = entry.Entity.DocumentNumber,
                    Notes = entry.Entity.Notes,
                    ExchangeRate = entry.Entity.ExchangeRate,
                    DeletedBy = LoggedInUserId,
                });
            }
        }

        private void DeleteEntries()
        {
            var deletedEntries = ChangeTracker.Entries<Entry>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedEntry()
                {
                    Date = entry.Entity.Date,
                    Number = entry.Entity.Number,
                    EntryId = entry.Entity.EntryId,
                    Description = entry.Entity.Statement,
                    IsDeported = entry.Entity.IsDeported,
                    Type = entry.Entity.Type,
                    DeletedBy = LoggedInUserId,
                });
                var entryDetails = EntryDetails
                    .Where(o => o.EntryId == entry.Entity.EntryId);
                RemoveRange(entryDetails);
            }
        }
        private void DeleteEntryDetails()
        {
            var deletedEntries = ChangeTracker.Entries<EntryDetail>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedEntryDetail()
                {
                    EntryId = entry.Entity.EntryId,
                    EntryDetailId = entry.Entity.EntryDetailId,
                    CostCenterId = entry.Entity.CostCenterId,
                    DocumentNumber = entry.Entity.DocumentNumber,
                    Notes = entry.Entity.Notes,
                    CostCenterName = entry.Entity.CostCenterName,
                    AccountingManualId = entry.Entity.AccountingManualId,
                    Credit = entry.Entity.Credit,
                    Debt = entry.Entity.Debt,
                    DeletedBy = LoggedInUserId,
                });
            }
        }

        private void DeleteReceiptBonds()
        {
            var deletedEntries = ChangeTracker.Entries<ReceiptBond>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedReceiptBond()
                {
                    Date = entry.Entity.Date,
                    Number = entry.Entity.Number,
                    ReceiptBondId = entry.Entity.ReceiptBondId,
                    EntryId = entry.Entity.EntryId,
                    IsClosed = entry.Entity.IsClosed,
                    Receiver = entry.Entity.Receiver,
                    BondNumber = entry.Entity.BondNumber,
                    IsReconciled = entry.Entity.IsReconciled,
                    FromAccountingManualId = entry.Entity.FromAccountingManualId,
                    DeletedBy = LoggedInUserId,
                });
                var receiptBondDetails = ReceiptBondDetails
                    .Where(o => o.ReceiptBondId == entry.Entity.ReceiptBondId);
                RemoveRange(receiptBondDetails);
            }
        }
        private void DeleteReceiptBondDetails()
        {
            var deletedEntries = ChangeTracker.Entries<ReceiptBondDetail>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedReceiptBondDetail()
                {
                    ReceiptBondId = entry.Entity.ReceiptBondId,
                    ReceiptBondDetailId = entry.Entity.ReceiptBondDetailId,
                    Value = entry.Entity.Value,
                    CostCenterId = entry.Entity.CostCenterId,
                    AuthorizationNumber = entry.Entity.AuthorizationNumber,
                    DocumentNumber = entry.Entity.DocumentNumber,
                    Notes = entry.Entity.Notes,
                    ExchangeRate = entry.Entity.ExchangeRate,
                    ToAccountingManualId = entry.Entity.ToAccountingManualId,
                    DeletedBy = LoggedInUserId,
                });
            }
        }

        private void DeleteReceiptCashes()
        {
            var deletedEntries = ChangeTracker.Entries<ReceiptCash>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedReceiptCash()
                {
                    Date = entry.Entity.Date,
                    Number = entry.Entity.Number,
                    ReceiptCashId = entry.Entity.ReceiptCashId,
                    EntryId = entry.Entity.EntryId,
                    IsClosed = entry.Entity.IsClosed,
                    Receiver = entry.Entity.Receiver,
                    FromAccountingManualId = entry.Entity.FromAccountingManualId,
                    DeletedBy = LoggedInUserId,
                });
                var receiptCashDetails = ReceiptCashDetails
                    .Where(o => o.ReceiptCashId == entry.Entity.ReceiptCashId);
                RemoveRange(receiptCashDetails);
            }
        }
        private void DeleteReceiptCashDetails()
        {
            var deletedEntries = ChangeTracker.Entries<ReceiptCashDetail>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedReceiptCashDetail()
                {
                    ReceiptCashId = entry.Entity.ReceiptCashId,
                    ReceiptCashDetailId = entry.Entity.ReceiptCashDetailId,
                    Value = entry.Entity.Value,
                    ToAccountingManualId = entry.Entity.ToAccountingManualId,
                    CostCenterId = entry.Entity.CostCenterId,
                    AuthorizationNumber = entry.Entity.AuthorizationNumber,
                    DocumentNumber = entry.Entity.DocumentNumber,
                    Notes = entry.Entity.Notes,
                    ExchangeRate = entry.Entity.ExchangeRate,
                    DeletedBy = LoggedInUserId,
                });
            }
        }
        private void DeleteCustodies()
        {
            var deletedEntries = ChangeTracker.Entries<Custody>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedCustody()
                {
                    Date = entry.Entity.Date,
                    Number = entry.Entity.Number,
                    CustodyId = entry.Entity.CustodyId,
                    EntryId = entry.Entity.EntryId,
                    IsClosed = entry.Entity.IsClosed,
                    ToAccountingManualId = entry.Entity.ToAccountingManualId,
                    RelatedToAccountId = entry.Entity.RelatedToAccountId,
                    DeletedBy = LoggedInUserId,
                });
                var custodyDetails = CustodyDetails
                    .Where(o => o.CustodyId == entry.Entity.CustodyId);
                RemoveRange(custodyDetails);
            }
        }
        private void DeleteCustodyDetails()
        {
            var deletedEntries = ChangeTracker.Entries<CustodyDetail>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedCustodyDetail()
                {
                    CustodyId = entry.Entity.CustodyId,
                    CustodyDetailId = entry.Entity.CustodyDetailId,
                    Value = entry.Entity.Value,
                    CostCenterId = entry.Entity.CostCenterId,
                    DocumentNumber = entry.Entity.DocumentNumber,
                    Notes = entry.Entity.Notes,
                    ExchangeRate = entry.Entity.ExchangeRate,
                    FromAccountingManualId = entry.Entity.FromAccountingManualId,
                    DeletedBy = LoggedInUserId,
                });
            }
        }

        private void DeleteGovernmentBills()
        {
            var deletedEntries = ChangeTracker.Entries<GovernmentBill>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedGovernmentBill()
                {
                    Date = entry.Entity.Date,
                    Number = entry.Entity.Number,
                    GovernmentBillId = entry.Entity.GovernmentBillId,
                    EntryId = entry.Entity.EntryId,
                    IsClosed = entry.Entity.IsClosed,
                    Receiver = entry.Entity.Receiver,
                    BondNumber = entry.Entity.BondNumber,
                    CostCenterId = entry.Entity.CostCenterId,
                    Statement = entry.Entity.Statement,
                    AuthorizationId = entry.Entity.AuthorizationId,
                    RecordNumber = entry.Entity.RecordNumber,
                    FundBook = entry.Entity.FundBook,
                    PaymentMethod = entry.Entity.PaymentMethod,
                    IsReconciled = entry.Entity.IsReconciled,
                    Value = entry.Entity.Value,
                    CreditAccountId = entry.Entity.CreditAccountId,
                    DebtAccountId = entry.Entity.DebtAccountId,
                    ExtraDebtAccountId = entry.Entity.ExtraDebtAccountId,
                    ExtraValue = entry.Entity.ExtraValue,
                    DeletedBy = LoggedInUserId,
                });
            }
        }

        private void DeleteGovernmentCustodies()
        {
            var deletedEntries = ChangeTracker.Entries<GovernmentCustody>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedGovernmentCustody()
                {
                    Date = entry.Entity.Date,
                    Number = entry.Entity.Number,
                    GovernmentCustodyId = entry.Entity.GovernmentCustodyId,
                    EntryId = entry.Entity.EntryId,
                    IsClosed = entry.Entity.IsClosed,
                    Receiver = entry.Entity.Receiver,
                    Statement = entry.Entity.Statement,
                    CustodyAccountId = entry.Entity.CustodyAccountId,
                    CostCenterId = entry.Entity.CostCenterId,
                    BondNumber = entry.Entity.BondNumber,
                    CreditAccountId = entry.Entity.CreditAccountId,
                    FundBook = entry.Entity.FundBook,
                    IsReconciled = entry.Entity.IsReconciled,
                    PaymentMethod = entry.Entity.PaymentMethod,
                    RecordNumber = entry.Entity.RecordNumber,
                    Type = entry.Entity.Type,
                    DeletedBy = LoggedInUserId,
                });

                var governmentCustodyDetails = GovernmentCustodyDetails
                    .Where(o => o.GovernmentCustodyId == entry.Entity.GovernmentCustodyId);
                RemoveRange(governmentCustodyDetails);
            }
        }
        private void DeleteGovernmentCustodyDetails()
        {
            var deletedEntries = ChangeTracker.Entries<GovernmentCustodyDetail>().Where(e => e.State == EntityState.Deleted);

            foreach (var entry in deletedEntries.ToList())
            {
                Add(new DeletedGovernmentCustodyDetail()
                {
                    GovernmentCustodyId = entry.Entity.GovernmentCustodyId,
                    GovernmentCustodyDetailId = entry.Entity.GovernmentCustodyDetailId,
                    Value = entry.Entity.Value,
                    IsReconciled = entry.Entity.IsReconciled,
                    Note = entry.Entity.Note,
                    DebtAccountId = entry.Entity.DebtAccountId,
                    AuthorizationId = entry.Entity.AuthorizationId,
                    DeletedBy = LoggedInUserId,
                });
            }
        }


        internal bool ManualIsUsed(AccountingManual accountingManual)
            => AccountingManuals.Any(a => a.Parent == accountingManual)
               || BillBonds.Any(a => a.ToAccountingManual == accountingManual)
               || BillBondDetails.Any(a => a.FromAccountingManual == accountingManual)
               || BillCashes.Any(a => a.ToAccountingManual == accountingManual)
               || BillCashDetails.Any(a => a.FromAccountingManual == accountingManual)
               || ReceiptBonds.Any(a => a.FromAccountingManual == accountingManual)
               || ReceiptBondDetails.Any(a => a.ToAccountingManual == accountingManual)
               || ReceiptCashes.Any(a => a.FromAccountingManual == accountingManual)
               || ReceiptCashDetails.Any(a => a.ToAccountingManual == accountingManual)
               || EntryDetails.Any(a => a.AccountingManual == accountingManual)
               || Custodies.Any(a => a.ToAccountingManual == accountingManual || a.RelatedToAccount == accountingManual)
               || CustodyDetails.Any(a => a.FromAccountingManual == accountingManual)
               || GovernmentBills.Any(a => a.CreditAccount == accountingManual || a.DebtAccount == accountingManual || a.ExtraDebtAccount == accountingManual)
               || GovernmentCustodies.Any(a => a.CreditAccount == accountingManual || a.CustodyAccount == accountingManual)
               || GovernmentCustodyDetails.Any(a => a.DebtAccount == accountingManual)
               ||
               Settings.Any(
                   a => a.Name == nameof(Domain.Settings.Banks) && a.Value == accountingManual.AccountingManualId.ToString())
               ||
               Settings.Any(
                   a =>
                       a.Name == nameof(Domain.Settings.Treasuries) &&
                       a.Value == accountingManual.AccountingManualId.ToString())
               ||
               Settings.Any(
                   a =>
                       a.Name == nameof(Domain.Settings.EarnsAndLosses) &&
                       a.Value == accountingManual.AccountingManualId.ToString())
               ||
               Settings.Any(
                   a => a.Name == nameof(Domain.Settings.Expenses) && a.Value == accountingManual.AccountingManualId.ToString())
               ||
              Settings.Any(
                   a => a.Name == nameof(Domain.Settings.Assets) && a.Value == accountingManual.AccountingManualId.ToString())
               ||
              Settings.Any(
                   a => a.Name == nameof(Domain.Settings.Liabilities) && a.Value == accountingManual.AccountingManualId.ToString())
               ||
               Settings.Any(
                   a =>
                       a.Name == nameof(Domain.Settings.PastYearsEarnsAndLosses) &&
                       a.Value == accountingManual.AccountingManualId.ToString())
               ||
               Settings.Any(
                   a => a.Name == nameof(Domain.Settings.Revenues) && a.Value == accountingManual.AccountingManualId.ToString());
    }
}