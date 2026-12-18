using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Almotkaml.Accounting.EntityCore;
using Almotkaml.Accounting;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    [DbContext(typeof(AccountingDbContext))]
    [Migration("20210713075724_governmentBill_Tbl")]
    partial class governmentBill_Tbl
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "1.1.0-rtm-22752")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AccountingLevel", b =>
                {
                    b.Property<short>("AccountingLevelId")
                        .ValueGeneratedOnAdd();

                    b.Property<short>("Digits");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.HasKey("AccountingLevelId");

                    b.ToTable("AccountingLevels");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AccountingManual", b =>
                {
                    b.Property<int>("AccountingManualId")
                        .ValueGeneratedOnAdd();

                    b.Property<short>("AccountingLevelId");

                    b.Property<decimal>("Balance")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<long>("BondBeginSequence");

                    b.Property<long>("BondEndSequence");

                    b.Property<int>("DebtOrCredit");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<string>("Number")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<string>("OldNumber")
                        .HasMaxLength(128);

                    b.Property<int?>("ParentId");

                    b.Property<int>("Year");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AccountingManualId");

                    b.HasIndex("AccountingLevelId");

                    b.HasIndex("ParentId");

                    b.ToTable("AccountingManuals");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Activity", b =>
                {
                    b.Property<long>("ActivityId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("DateTime");

                    b.Property<int>("FiredBy_UserId");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.HasKey("ActivityId");

                    b.HasIndex("FiredBy_UserId");

                    b.ToTable("Activities");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Asset", b =>
                {
                    b.Property<int>("AssetId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AssetGroupId");

                    b.Property<decimal>("Cost")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("CostCenterId");

                    b.Property<bool>("IsSuspended");

                    b.Property<int>("Number");

                    b.Property<decimal?>("PastTotalDepreciationValue")
                        .HasColumnType("decimal(18,3)");

                    b.Property<DateTime?>("PurchaseDate");

                    b.Property<string>("ShortDescription")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<DateTime?>("SuspensionDate");

                    b.Property<string>("SuspentionNote")
                        .HasMaxLength(1000);

                    b.Property<DateTime>("UseDate");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AssetId");

                    b.HasIndex("AssetGroupId");

                    b.HasIndex("CostCenterId");

                    b.ToTable("Assets");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AssetField", b =>
                {
                    b.Property<int>("AssetId");

                    b.Property<int>("AssetGroupFieldId");

                    b.Property<string>("Value")
                        .HasMaxLength(1000);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AssetId", "AssetGroupFieldId");

                    b.HasIndex("AssetGroupFieldId");

                    b.ToTable("AssetFields");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AssetGroup", b =>
                {
                    b.Property<int>("AssetGroupId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AssetsTitle");

                    b.Property<int>("CreditAccountId");

                    b.Property<int>("DebtAccountId");

                    b.Property<int>("DepreciationRate");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AssetGroupId");

                    b.HasIndex("CreditAccountId");

                    b.HasIndex("DebtAccountId");

                    b.ToTable("AssetGroups");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AssetGroupField", b =>
                {
                    b.Property<int>("AssetGroupFieldId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AssetGroupId");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<string>("Options")
                        .HasMaxLength(1000);

                    b.Property<int>("Type");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AssetGroupFieldId");

                    b.HasIndex("AssetGroupId");

                    b.ToTable("AssetGroupFields");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Authorization", b =>
                {
                    b.Property<int>("AuthorizationId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("BaseAuthorizationId");

                    b.Property<int>("MonthFrom");

                    b.Property<int>("MonthTo");

                    b.Property<string>("Number")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AuthorizationId");

                    b.HasIndex("BaseAuthorizationId");

                    b.ToTable("Authorizations");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AuthorizationDetail", b =>
                {
                    b.Property<int>("AuthorizationDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AuthorizationId");

                    b.Property<int>("BaseAuthorizationDetailId");

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AuthorizationDetailId");

                    b.HasIndex("AuthorizationId");

                    b.HasIndex("BaseAuthorizationDetailId");

                    b.ToTable("AuthorizationDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AuthorizationTransfer", b =>
                {
                    b.Property<int>("AuthorizationTransferId")
                        .ValueGeneratedOnAdd();

                    b.Property<int?>("AuthorizationDetailFromId");

                    b.Property<int?>("AuthorizationDetailToId");

                    b.Property<int?>("BaseAuthorizationId");

                    b.Property<DateTime>("Date");

                    b.Property<int>("Number");

                    b.Property<string>("Statement")
                        .IsRequired()
                        .HasMaxLength(1000);

                    b.Property<decimal?>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AuthorizationTransferId");

                    b.HasIndex("AuthorizationDetailFromId");

                    b.HasIndex("AuthorizationDetailToId");

                    b.HasIndex("BaseAuthorizationId");

                    b.ToTable("AuthorizationTransfers");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AuthorizationTransferDetail", b =>
                {
                    b.Property<int>("AuthorizationTransferDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AuthorizationDetailFromId");

                    b.Property<int>("AuthorizationDetailToId");

                    b.Property<int>("AuthorizationTransferId");

                    b.Property<int>("BaseAuthorizationId");

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("AuthorizationTransferDetailId");

                    b.HasIndex("AuthorizationDetailFromId");

                    b.HasIndex("AuthorizationDetailToId");

                    b.HasIndex("AuthorizationTransferId");

                    b.HasIndex("BaseAuthorizationId");

                    b.ToTable("AuthorizationTransferDetail");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BankReconciliation", b =>
                {
                    b.Property<int>("BankReconciliationId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("BankAccountId");

                    b.Property<DateTime>("DateFrom");

                    b.Property<DateTime>("DateTo");

                    b.Property<decimal>("FirstDurationBalance")
                        .HasColumnType("decimal(18,3)");

                    b.Property<decimal>("LastDurationBalance")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("BankReconciliationId");

                    b.HasIndex("BankAccountId");

                    b.ToTable("BankReconciliations");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BankReconciliationDetail", b =>
                {
                    b.Property<int>("BankReconciliationDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("BankReconciliationId");

                    b.Property<long?>("BondNumber");

                    b.Property<bool>("IsCanceled");

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("BankReconciliationDetailId");

                    b.HasIndex("BankReconciliationId");

                    b.ToTable("BankReconciliationDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BaseAuthorization", b =>
                {
                    b.Property<int>("BaseAuthorizationId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("BaseAccountId");

                    b.Property<int>("Year");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("BaseAuthorizationId");

                    b.HasIndex("BaseAccountId");

                    b.ToTable("BaseAuthorizations");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BaseAuthorizationDetail", b =>
                {
                    b.Property<int>("BaseAuthorizationDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AccountId");

                    b.Property<int>("BaseAuthorizationId");

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("BaseAuthorizationDetailId");

                    b.HasIndex("AccountId");

                    b.HasIndex("BaseAuthorizationId");

                    b.ToTable("BaseAuthorizationDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BillBond", b =>
                {
                    b.Property<long>("BillBondId")
                        .ValueGeneratedOnAdd();

                    b.Property<bool>("AdminApproval");

                    b.Property<string>("BillNumberAsString");

                    b.Property<long>("BondNumber");

                    b.Property<DateTime>("Date");

                    b.Property<long?>("EntryId");

                    b.Property<bool>("IsClosed");

                    b.Property<bool>("IsReconciled");

                    b.Property<long>("Number");

                    b.Property<string>("Receiver")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<bool>("ReferencesApproval");

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<int>("ToAccountingManualId");

                    b.Property<bool>("TreasuryApproval");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("BillBondId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.HasIndex("ToAccountingManualId");

                    b.ToTable("BillBonds");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BillBondDetail", b =>
                {
                    b.Property<long>("BillBondDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AuthorizationNumber")
                        .HasMaxLength(128);

                    b.Property<long>("BillBondId");

                    b.Property<string>("BondNumber")
                        .HasMaxLength(128);

                    b.Property<int>("CostCenterId");

                    b.Property<decimal>("Deduction");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<bool>("IsReconciled");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("BillBondDetailId");

                    b.HasIndex("BillBondId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("FromAccountingManualId");

                    b.ToTable("BillBondDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BillCash", b =>
                {
                    b.Property<long>("BillCashId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("Date");

                    b.Property<long?>("EntryId");

                    b.Property<bool>("IsClosed");

                    b.Property<long>("Number");

                    b.Property<string>("Receiver")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<int>("ToAccountingManualId");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("BillCashId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.HasIndex("ToAccountingManualId");

                    b.ToTable("BillCashes");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BillCashDetail", b =>
                {
                    b.Property<long>("BillCashDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AuthorizationNumber")
                        .HasMaxLength(128);

                    b.Property<long>("BillCashId");

                    b.Property<string>("BondNumber")
                        .HasMaxLength(128);

                    b.Property<int>("CostCenterId");

                    b.Property<decimal>("Deduction");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<bool>("IsReconciled");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("BillCashDetailId");

                    b.HasIndex("BillCashId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("FromAccountingManualId");

                    b.ToTable("BillCashDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CanceledBondes", b =>
                {
                    b.Property<int>("CanceledBondesId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AccountingManualId");

                    b.Property<string>("BondNumber")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<DateTime>("CancelDate");

                    b.Property<int>("CreateBy");

                    b.Property<DateTime>("Date");

                    b.Property<string>("Note");

                    b.Property<string>("ReasonForCancel");

                    b.Property<string>("Receiver");

                    b.Property<decimal>("Value");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("CanceledBondesId");

                    b.HasIndex("AccountingManualId");

                    b.ToTable("CanceledBondes");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CanceledBondesTemp", b =>
                {
                    b.Property<int>("CanceledBondesId")
                        .ValueGeneratedOnAdd();

                    b.Property<bool>("Aprovel");

                    b.Property<int>("BankAccountId");

                    b.Property<string>("BondNumber")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<DateTime>("CancelDate");

                    b.Property<int>("CreateBy");

                    b.Property<DateTime>("Date");

                    b.Property<long?>("EntryId");

                    b.Property<bool>("IsClosed");

                    b.Property<string>("Note");

                    b.Property<string>("ReasonForCancel");

                    b.Property<string>("Receiver");

                    b.Property<int?>("ReceiverAccountId");

                    b.Property<string>("Statement");

                    b.Property<decimal>("Value");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("CanceledBondesId");

                    b.HasIndex("BankAccountId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.HasIndex("ReceiverAccountId");

                    b.ToTable("CanceledBondesTemp");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Cashflowstatement", b =>
                {
                    b.Property<int>("Cashflowstatementid")
                        .ValueGeneratedOnAdd();

                    b.Property<decimal>("CostCenterId")
                        .HasMaxLength(128);

                    b.Property<string>("DateFrom");

                    b.Property<string>("DateTo");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("Cashflowstatementid");

                    b.ToTable("Cashflowstatements");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CashflowstatementDetail", b =>
                {
                    b.Property<int>("CashflowstatementDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("CashflowstatementId");

                    b.Property<int?>("CostCenterId1");

                    b.Property<string>("Field1")
                        .HasMaxLength(128);

                    b.Property<string>("Field10")
                        .HasMaxLength(128);

                    b.Property<string>("Field2")
                        .HasMaxLength(128);

                    b.Property<string>("Field3")
                        .HasMaxLength(128);

                    b.Property<string>("Field4")
                        .HasMaxLength(128);

                    b.Property<string>("Field5")
                        .HasMaxLength(128);

                    b.Property<string>("Field6")
                        .HasMaxLength(128);

                    b.Property<string>("Field7")
                        .HasMaxLength(128);

                    b.Property<string>("Field8")
                        .HasMaxLength(128);

                    b.Property<string>("Field9")
                        .HasMaxLength(128);

                    b.Property<bool>("Rule1");

                    b.Property<bool>("Rule10");

                    b.Property<bool>("Rule2");

                    b.Property<bool>("Rule3");

                    b.Property<bool>("Rule4");

                    b.Property<bool>("Rule5");

                    b.Property<bool>("Rule6");

                    b.Property<bool>("Rule7");

                    b.Property<bool>("Rule8");

                    b.Property<bool>("Rule9");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("CashflowstatementDetailId");

                    b.HasIndex("CashflowstatementId");

                    b.ToTable("CashflowstatementDetail");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CostCenter", b =>
                {
                    b.Property<int>("CostCenterId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("CostCenterId");

                    b.ToTable("CostCenters");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Custody", b =>
                {
                    b.Property<long>("CustodyId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("Date");

                    b.Property<long?>("EntryId");

                    b.Property<bool>("IsClosed");

                    b.Property<long>("Number");

                    b.Property<int?>("RelatedToAccountId");

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<int>("ToAccountingManualId");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("CustodyId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.HasIndex("RelatedToAccountId");

                    b.HasIndex("ToAccountingManualId");

                    b.ToTable("Custodies");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CustodyDetail", b =>
                {
                    b.Property<long>("CustodyDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("CostCenterId");

                    b.Property<long>("CustodyId");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<string>("Notes")
                        .HasMaxLength(128);

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("CustodyDetailId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("CustodyId");

                    b.HasIndex("FromAccountingManualId");

                    b.ToTable("CustodyDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Entry", b =>
                {
                    b.Property<long>("EntryId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("Date");

                    b.Property<bool>("IsDeported");

                    b.Property<int>("Number");

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<int>("Type");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("EntryId");

                    b.ToTable("Entries");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EntryDetail", b =>
                {
                    b.Property<long>("EntryDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AccountingManualId");

                    b.Property<long?>("BondNumber")
                        .HasMaxLength(128);

                    b.Property<int?>("CostCenterId");

                    b.Property<string>("CostCenterName")
                        .HasMaxLength(128);

                    b.Property<decimal>("Credit")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<decimal>("Debt")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<long>("EntryId");

                    b.Property<int?>("ExpensesWithoutNoticeId");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("EntryDetailId");

                    b.HasIndex("AccountingManualId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("EntryId");

                    b.HasIndex("ExpensesWithoutNoticeId");

                    b.ToTable("EntryDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EntryImage", b =>
                {
                    b.Property<long>("EntryImageId")
                        .ValueGeneratedOnAdd();

                    b.Property<long>("EntryId");

                    b.Property<byte[]>("Image")
                        .IsRequired();

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("EntryImageId");

                    b.HasIndex("EntryId");

                    b.ToTable("EntryImages");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EstimatedBudget", b =>
                {
                    b.Property<int>("EstimatedBudgetId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("Date");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("EstimatedBudgetId");

                    b.ToTable("EstimatedBudgets");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EstimatedBudgetDetail", b =>
                {
                    b.Property<int>("EstimatedBudgetDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int?>("CostCenterId1");

                    b.Property<int?>("CostCenterId10");

                    b.Property<int?>("CostCenterId2");

                    b.Property<int?>("CostCenterId3");

                    b.Property<int?>("CostCenterId4");

                    b.Property<int?>("CostCenterId5");

                    b.Property<int?>("CostCenterId6");

                    b.Property<int?>("CostCenterId7");

                    b.Property<int?>("CostCenterId8");

                    b.Property<int?>("CostCenterId9");

                    b.Property<int>("EstimatedBudgetId");

                    b.Property<string>("Field1")
                        .HasMaxLength(128);

                    b.Property<string>("Field10")
                        .HasMaxLength(128);

                    b.Property<string>("Field2")
                        .HasMaxLength(128);

                    b.Property<string>("Field3")
                        .HasMaxLength(128);

                    b.Property<string>("Field4")
                        .HasMaxLength(128);

                    b.Property<string>("Field5")
                        .HasMaxLength(128);

                    b.Property<string>("Field6")
                        .HasMaxLength(128);

                    b.Property<string>("Field7")
                        .HasMaxLength(128);

                    b.Property<string>("Field8")
                        .HasMaxLength(128);

                    b.Property<string>("Field9")
                        .HasMaxLength(128);

                    b.Property<bool>("Rule1");

                    b.Property<bool>("Rule10");

                    b.Property<bool>("Rule2");

                    b.Property<bool>("Rule3");

                    b.Property<bool>("Rule4");

                    b.Property<bool>("Rule5");

                    b.Property<bool>("Rule6");

                    b.Property<bool>("Rule7");

                    b.Property<bool>("Rule8");

                    b.Property<bool>("Rule9");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("EstimatedBudgetDetailId");

                    b.HasIndex("CostCenterId1");

                    b.HasIndex("CostCenterId10");

                    b.HasIndex("CostCenterId2");

                    b.HasIndex("CostCenterId3");

                    b.HasIndex("CostCenterId4");

                    b.HasIndex("CostCenterId5");

                    b.HasIndex("CostCenterId6");

                    b.HasIndex("CostCenterId7");

                    b.HasIndex("CostCenterId8");

                    b.HasIndex("CostCenterId9");

                    b.HasIndex("EstimatedBudgetId");

                    b.ToTable("EstimatedBudgetDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ExpensesWithoutNotice", b =>
                {
                    b.Property<int>("ExpensesWithoutNoticeId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("BankAccountId");

                    b.Property<decimal>("Deposits")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<decimal>("Expenses")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<DateTime>("MonthDate");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("ExpensesWithoutNoticeId");

                    b.HasIndex("BankAccountId");

                    b.ToTable("ExpensesWithoutNotices");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.FiscalYear", b =>
                {
                    b.Property<int>("FiscalYearId")
                        .ValueGeneratedOnAdd();

                    b.Property<bool>("IsClosed");

                    b.Property<int>("Year");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("FiscalYearId");

                    b.ToTable("FiscalYears");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentBill", b =>
                {
                    b.Property<long>("GovernmentBillId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AdminApproval");

                    b.Property<int?>("AuthorizationId");

                    b.Property<string>("BillNumberAsString");

                    b.Property<DateTime?>("BondDate");

                    b.Property<long?>("BondNumber");

                    b.Property<int>("CostCenterId");

                    b.Property<int>("CreditAccountId");

                    b.Property<DateTime>("Date");

                    b.Property<int>("DebtAccountId");

                    b.Property<bool>("DebtAccountIsReconciled");

                    b.Property<string>("DebtBondNumber")
                        .HasMaxLength(128);

                    b.Property<long?>("EntryId");

                    b.Property<decimal>("Exchangee_Rate");

                    b.Property<int?>("ExtraDebtAccountId");

                    b.Property<decimal?>("ExtraValue")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("FundBook");

                    b.Property<string>("FundBookAsString");

                    b.Property<bool>("IsClosed");

                    b.Property<bool>("IsReconciled");

                    b.Property<bool>("IsSalariesBill");

                    b.Property<long>("Number");

                    b.Property<int>("PaymentMethod");

                    b.Property<string>("Receiver")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("RecordNumber");

                    b.Property<int>("ReferencesApproval");

                    b.Property<string>("RejectedReason");

                    b.Property<decimal?>("StampTax");

                    b.Property<int?>("StampTaxAccountId");

                    b.Property<string>("Statement")
                        .IsRequired()
                        .HasMaxLength(1000);

                    b.Property<int>("TreasuryApproval");

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("GovernmentBillId");

                    b.HasIndex("AuthorizationId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("CreditAccountId");

                    b.HasIndex("DebtAccountId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.HasIndex("ExtraDebtAccountId");

                    b.HasIndex("StampTaxAccountId");

                    b.ToTable("GovernmentBills");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentBillDetail", b =>
                {
                    b.Property<int>("GovernmentBillDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int?>("AuthorizationId");

                    b.Property<int>("DebtAccountId");

                    b.Property<int?>("ExtraDebtAccountId");

                    b.Property<long>("GovernmentBillId");

                    b.Property<string>("Statement");

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("GovernmentBillDetailId");

                    b.HasIndex("AuthorizationId");

                    b.HasIndex("DebtAccountId");

                    b.HasIndex("ExtraDebtAccountId");

                    b.HasIndex("GovernmentBillId");

                    b.ToTable("GovernmentBillDetail");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentBillImage", b =>
                {
                    b.Property<long>("GovernmentBillImageId")
                        .ValueGeneratedOnAdd();

                    b.Property<long>("GovernmentBillId");

                    b.Property<byte[]>("Image")
                        .IsRequired();

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("GovernmentBillImageId");

                    b.HasIndex("GovernmentBillId");

                    b.ToTable("GovernmentBillImages");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentCustody", b =>
                {
                    b.Property<long>("GovernmentCustodyId")
                        .ValueGeneratedOnAdd();

                    b.Property<long?>("BondNumber");

                    b.Property<int>("CostCenterId");

                    b.Property<int?>("CreditAccountId");

                    b.Property<int>("CustodyAccountId");

                    b.Property<DateTime>("Date");

                    b.Property<long?>("EntryId");

                    b.Property<int?>("FakeAccountId");

                    b.Property<int?>("FundBook");

                    b.Property<bool>("IsClosed");

                    b.Property<bool>("IsReconciled");

                    b.Property<string>("Note");

                    b.Property<long>("Number");

                    b.Property<int?>("PaymentMethod");

                    b.Property<string>("Receiver")
                        .IsRequired()
                        .HasMaxLength(1000);

                    b.Property<int>("RecordNumber");

                    b.Property<string>("Statement")
                        .IsRequired()
                        .HasMaxLength(1000);

                    b.Property<int>("Type");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("GovernmentCustodyId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("CreditAccountId");

                    b.HasIndex("CustodyAccountId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.HasIndex("FakeAccountId");

                    b.ToTable("GovernmentCustodies");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentCustodyDetail", b =>
                {
                    b.Property<long>("GovernmentCustodyDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int?>("AuthorizationId");

                    b.Property<string>("BondNumber")
                        .HasMaxLength(128);

                    b.Property<int>("DebtAccountId");

                    b.Property<long>("GovernmentCustodyId");

                    b.Property<bool>("IsReconciled");

                    b.Property<string>("Note")
                        .HasMaxLength(1000);

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("GovernmentCustodyDetailId");

                    b.HasIndex("AuthorizationId");

                    b.HasIndex("DebtAccountId");

                    b.HasIndex("GovernmentCustodyId");

                    b.ToTable("GovernmentCustodyDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentCustodyImage", b =>
                {
                    b.Property<long>("GovernmentCustodyImageId")
                        .ValueGeneratedOnAdd();

                    b.Property<long>("GovernmentCustodyId");

                    b.Property<byte[]>("Image")
                        .IsRequired();

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("GovernmentCustodyImageId");

                    b.HasIndex("GovernmentCustodyId");

                    b.ToTable("GovernmentCustodyImages");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Notification", b =>
                {
                    b.Property<long>("NotificationId")
                        .ValueGeneratedOnAdd();

                    b.Property<long>("ActivityId");

                    b.Property<bool>("IsRead");

                    b.Property<int>("Receiver_UserId");

                    b.HasKey("NotificationId");

                    b.HasIndex("ActivityId");

                    b.HasIndex("Receiver_UserId");

                    b.ToTable("Notifications");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.PastSuspendedBond", b =>
                {
                    b.Property<int>("PastSuspendedBondId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("BankAccountId");

                    b.Property<string>("BondNumber")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<DateTime>("Date");

                    b.Property<bool>("IsReconciled");

                    b.Property<string>("Note")
                        .HasMaxLength(1000);

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("PastSuspendedBondId");

                    b.HasIndex("BankAccountId");

                    b.ToTable("PastSuspendedBonds");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ReceiptBond", b =>
                {
                    b.Property<long>("ReceiptBondId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("BondNumber")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<DateTime>("Date");

                    b.Property<long?>("EntryId");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<bool>("IsClosed");

                    b.Property<bool>("IsReconciled");

                    b.Property<long>("Number");

                    b.Property<string>("Receiver")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("ReceiptBondId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.HasIndex("FromAccountingManualId");

                    b.ToTable("ReceiptBonds");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ReceiptBondDetail", b =>
                {
                    b.Property<long>("ReceiptBondDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AuthorizationNumber")
                        .HasMaxLength(128);

                    b.Property<string>("BondNumber")
                        .HasMaxLength(128);

                    b.Property<int>("CostCenterId");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<bool>("IsReconciled");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<long>("ReceiptBondId");

                    b.Property<int>("ToAccountingManualId");

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("ReceiptBondDetailId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("ReceiptBondId");

                    b.HasIndex("ToAccountingManualId");

                    b.ToTable("ReceiptBondDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ReceiptCash", b =>
                {
                    b.Property<long>("ReceiptCashId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("Date");

                    b.Property<long?>("EntryId");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<bool>("IsClosed");

                    b.Property<long>("Number");

                    b.Property<string>("Receiver")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("ReceiptCashId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.HasIndex("FromAccountingManualId");

                    b.ToTable("ReceiptCashes");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ReceiptCashDetail", b =>
                {
                    b.Property<long>("ReceiptCashDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AccountNumberListStaco")
                        .HasMaxLength(128);

                    b.Property<string>("AccountNumberStaco")
                        .HasMaxLength(128);

                    b.Property<string>("AuthorizationNumber")
                        .HasMaxLength(128);

                    b.Property<string>("BankNameStaco")
                        .HasMaxLength(128);

                    b.Property<string>("BankSupplyNumberStaco")
                        .HasMaxLength(128);

                    b.Property<string>("BondNumber")
                        .HasMaxLength(128);

                    b.Property<string>("BondNumberStaco")
                        .HasMaxLength(128);

                    b.Property<int>("CostCenterId");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<bool>("IsReconciled");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<string>("OtherStaco")
                        .HasMaxLength(128);

                    b.Property<long>("ReceiptCashId");

                    b.Property<string>("ThatAboutStaco")
                        .HasMaxLength(128);

                    b.Property<int>("ToAccountingManualId");

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("ReceiptCashDetailId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("ReceiptCashId");

                    b.HasIndex("ToAccountingManualId");

                    b.ToTable("ReceiptCashDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Revenue", b =>
                {
                    b.Property<int>("RevenueId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("BankAccountId");

                    b.Property<int?>("CostCenterId");

                    b.Property<int?>("CreditAccountId");

                    b.Property<DateTime>("Date");

                    b.Property<long?>("EntryId");

                    b.Property<bool>("IsClosed");

                    b.Property<string>("Note")
                        .HasMaxLength(1000);

                    b.Property<int?>("RecordNumber");

                    b.Property<int>("RevenuesType");

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("RevenueId");

                    b.HasIndex("BankAccountId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("CreditAccountId");

                    b.HasIndex("EntryId")
                        .IsUnique();

                    b.ToTable("Revenues");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.SaleInvoice", b =>
                {
                    b.Property<long>("saleinvoiceId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("CostCenterId");

                    b.Property<int>("CreditAccountId");

                    b.Property<DateTime>("Date");

                    b.Property<int>("DebtAccountId");

                    b.Property<long?>("EntryId");

                    b.Property<decimal?>("Exchangee_Rate");

                    b.Property<bool>("IsClosed");

                    b.Property<string>("Note");

                    b.Property<int>("Number");

                    b.Property<decimal>("Value");

                    b.HasKey("saleinvoiceId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("CreditAccountId");

                    b.HasIndex("DebtAccountId");

                    b.HasIndex("EntryId");

                    b.ToTable("SaleInvoices");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.User", b =>
                {
                    b.Property<int>("UserId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Password")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("UserGroupId");

                    b.Property<string>("UserName")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.Property<string>("_Notify")
                        .IsRequired();

                    b.HasKey("UserId");

                    b.HasIndex("UserGroupId");

                    b.ToTable("Users");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.UserGroup", b =>
                {
                    b.Property<int>("UserGroupId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.Property<string>("_Permissions")
                        .IsRequired();

                    b.HasKey("UserGroupId");

                    b.ToTable("UserGroups");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedBillBond", b =>
                {
                    b.Property<long>("DeletedBillBondId")
                        .ValueGeneratedOnAdd();

                    b.Property<long>("BillBondId");

                    b.Property<string>("BondNumber")
                        .HasMaxLength(128);

                    b.Property<DateTime>("Date");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<long?>("EntryId");

                    b.Property<bool>("IsClosed");

                    b.Property<bool>("IsReconciled");

                    b.Property<long>("Number");

                    b.Property<string>("Receiver")
                        .HasMaxLength(128);

                    b.Property<int>("ToAccountingManualId");

                    b.HasKey("DeletedBillBondId");

                    b.ToTable("_DeletedBillBonds");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedBillBondDetail", b =>
                {
                    b.Property<long>("DeletedBillBondDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AuthorizationNumber")
                        .HasMaxLength(128);

                    b.Property<long>("BillBondDetailId");

                    b.Property<long>("BillBondId");

                    b.Property<int>("CostCenterId");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.HasKey("DeletedBillBondDetailId");

                    b.ToTable("_DeletedBillBondDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedBillCash", b =>
                {
                    b.Property<long>("DeletedBillCashId")
                        .ValueGeneratedOnAdd();

                    b.Property<long>("BillCashId");

                    b.Property<DateTime>("Date");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<long?>("EntryId");

                    b.Property<bool>("IsClosed");

                    b.Property<long>("Number");

                    b.Property<string>("Receiver")
                        .HasMaxLength(128);

                    b.Property<int>("ToAccountingManualId");

                    b.HasKey("DeletedBillCashId");

                    b.ToTable("_DeletedBillCashes");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedBillCashDetail", b =>
                {
                    b.Property<long>("DeletedBillCashDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AuthorizationNumber")
                        .HasMaxLength(128);

                    b.Property<long>("BillCashDetailId");

                    b.Property<long>("BillCashId");

                    b.Property<int>("CostCenterId");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.HasKey("DeletedBillCashDetailId");

                    b.ToTable("_DeletedBillCashDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedCustody", b =>
                {
                    b.Property<long>("DeletedCustodyId")
                        .ValueGeneratedOnAdd();

                    b.Property<long>("CustodyId");

                    b.Property<DateTime>("Date");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<long?>("EntryId");

                    b.Property<bool>("IsClosed");

                    b.Property<long>("Number");

                    b.Property<int?>("RelatedToAccountId");

                    b.Property<int>("ToAccountingManualId");

                    b.HasKey("DeletedCustodyId");

                    b.ToTable("_DeletedCustodies");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedCustodyDetail", b =>
                {
                    b.Property<long>("DeletedCustodyDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("CostCenterId");

                    b.Property<long>("CustodyDetailId");

                    b.Property<long>("CustodyId");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasColumnType("decimal(18,3)");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<string>("Notes")
                        .HasMaxLength(128);

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.HasKey("DeletedCustodyDetailId");

                    b.ToTable("_DeletedCustodyDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedEntry", b =>
                {
                    b.Property<long>("DeletedEntryId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("Date");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<string>("Description")
                        .HasMaxLength(1000);

                    b.Property<long>("EntryId");

                    b.Property<bool>("IsDeported");

                    b.Property<int>("Number");

                    b.Property<int>("Type");

                    b.HasKey("DeletedEntryId");

                    b.ToTable("_DeletedEntries");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedEntryDetail", b =>
                {
                    b.Property<long>("DeletedEntryDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AccountingManualId");

                    b.Property<int?>("CostCenterId");

                    b.Property<string>("CostCenterName")
                        .HasMaxLength(128);

                    b.Property<decimal>("Credit")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<decimal>("Debt")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<int>("DeletedBy");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<long>("EntryDetailId");

                    b.Property<long>("EntryId");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.HasKey("DeletedEntryDetailId");

                    b.ToTable("_DeletedEntryDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedGovernmentBill", b =>
                {
                    b.Property<long>("DeletedGovernmentBillId")
                        .ValueGeneratedOnAdd();

                    b.Property<int?>("AuthorizationId");

                    b.Property<long?>("BondNumber");

                    b.Property<int>("CostCenterId");

                    b.Property<int>("CreditAccountId");

                    b.Property<DateTime>("Date");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DebtAccountId");

                    b.Property<int>("DeletedBy");

                    b.Property<long?>("EntryId");

                    b.Property<int?>("ExtraDebtAccountId");

                    b.Property<decimal?>("ExtraValue");

                    b.Property<int>("FundBook");

                    b.Property<long>("GovernmentBillId");

                    b.Property<bool>("IsClosed");

                    b.Property<bool>("IsReconciled");

                    b.Property<long>("Number");

                    b.Property<int>("PaymentMethod");

                    b.Property<string>("Receiver")
                        .HasMaxLength(128);

                    b.Property<int>("RecordNumber");

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<decimal>("Value");

                    b.HasKey("DeletedGovernmentBillId");

                    b.ToTable("_DeletedGovernmentBills");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedGovernmentCustody", b =>
                {
                    b.Property<long>("DeletedGovernmentCustodyId")
                        .ValueGeneratedOnAdd();

                    b.Property<long?>("BondNumber");

                    b.Property<int>("CostCenterId");

                    b.Property<int?>("CreditAccountId");

                    b.Property<int>("CustodyAccountId");

                    b.Property<DateTime>("Date");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<long?>("EntryId");

                    b.Property<int?>("FundBook");

                    b.Property<long>("GovernmentCustodyId");

                    b.Property<bool>("IsClosed");

                    b.Property<bool>("IsReconciled");

                    b.Property<long>("Number");

                    b.Property<int?>("PaymentMethod");

                    b.Property<string>("Receiver")
                        .HasMaxLength(128);

                    b.Property<int>("RecordNumber");

                    b.Property<string>("Statement")
                        .HasMaxLength(1000);

                    b.Property<int>("Type");

                    b.HasKey("DeletedGovernmentCustodyId");

                    b.ToTable("_DeletedGovernmentCustodies");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedGovernmentCustodyDetail", b =>
                {
                    b.Property<long>("DeletedGovernmentCustodyDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int?>("AuthorizationId");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DebtAccountId");

                    b.Property<int>("DeletedBy");

                    b.Property<long>("GovernmentCustodyDetailId");

                    b.Property<long>("GovernmentCustodyId");

                    b.Property<bool>("IsReconciled");

                    b.Property<string>("Note")
                        .HasMaxLength(128);

                    b.Property<decimal>("Value")
                        .HasColumnType("decimal(18,3)");

                    b.HasKey("DeletedGovernmentCustodyDetailId");

                    b.ToTable("_DeletedGovernmentCustodyDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedReceiptBond", b =>
                {
                    b.Property<long>("DeletedReceiptBondId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("BondNumber")
                        .HasMaxLength(128);

                    b.Property<DateTime>("Date");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<long?>("EntryId");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<bool>("IsClosed");

                    b.Property<bool>("IsReconciled");

                    b.Property<long>("Number");

                    b.Property<long>("ReceiptBondId");

                    b.Property<string>("Receiver")
                        .HasMaxLength(128);

                    b.HasKey("DeletedReceiptBondId");

                    b.ToTable("_DeletedReceiptBonds");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedReceiptBondDetail", b =>
                {
                    b.Property<long>("DeletedReceiptBondDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AuthorizationNumber")
                        .HasMaxLength(128);

                    b.Property<int>("CostCenterId");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<long>("ReceiptBondDetailId");

                    b.Property<long>("ReceiptBondId");

                    b.Property<int>("ToAccountingManualId");

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.HasKey("DeletedReceiptBondDetailId");

                    b.ToTable("_DeletedReceiptBondDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedReceiptCash", b =>
                {
                    b.Property<long>("DeletedReceiptCashId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("Date");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<long?>("EntryId");

                    b.Property<int>("FromAccountingManualId");

                    b.Property<bool>("IsClosed");

                    b.Property<long>("Number");

                    b.Property<long>("ReceiptCashId");

                    b.Property<string>("Receiver")
                        .HasMaxLength(128);

                    b.HasKey("DeletedReceiptCashId");

                    b.ToTable("_DeletedReceiptCashes");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.DeletedReceiptCashDetail", b =>
                {
                    b.Property<long>("DeletedReceiptCashDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("AuthorizationNumber")
                        .HasMaxLength(128);

                    b.Property<int>("CostCenterId");

                    b.Property<DateTime>("DateDeleted");

                    b.Property<int>("DeletedBy");

                    b.Property<string>("DocumentNumber")
                        .HasMaxLength(128);

                    b.Property<decimal>("ExchangeRate")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.Property<long>("ReceiptCashDetailId");

                    b.Property<long>("ReceiptCashId");

                    b.Property<int>("ToAccountingManualId");

                    b.Property<decimal>("Value")
                        .HasAnnotation("SqlServer:ColumnType", "decimal(18,3)");

                    b.HasKey("DeletedReceiptCashDetailId");

                    b.ToTable("_DeletedReceiptCashDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.Info", b =>
                {
                    b.Property<string>("Name")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Value")
                        .HasMaxLength(1000);

                    b.HasKey("Name");

                    b.ToTable("Info");
                });

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Entities.Setting", b =>
                {
                    b.Property<string>("Name")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Value")
                        .IsRequired()
                        .HasMaxLength(1000);

                    b.HasKey("Name");

                    b.ToTable("Settings");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AccountingManual", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingLevel", "Level")
                        .WithMany("AccountingManuals")
                        .HasForeignKey("AccountingLevelId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "Parent")
                        .WithMany("AccountingManuals")
                        .HasForeignKey("ParentId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Activity", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.User", "FiredBy_User")
                        .WithMany("Activities")
                        .HasForeignKey("FiredBy_UserId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Asset", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AssetGroup", "AssetGroup")
                        .WithMany("Assets")
                        .HasForeignKey("AssetGroupId");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AssetField", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AssetGroupField", "AssetGroupField")
                        .WithMany()
                        .HasForeignKey("AssetGroupFieldId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.Asset", "Asset")
                        .WithMany("AssetFields")
                        .HasForeignKey("AssetId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AssetGroup", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "CreditAccount")
                        .WithMany()
                        .HasForeignKey("CreditAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "DebtAccount")
                        .WithMany()
                        .HasForeignKey("DebtAccountId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AssetGroupField", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AssetGroup", "AssetGroup")
                        .WithMany("AssetGroupFields")
                        .HasForeignKey("AssetGroupId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Authorization", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.BaseAuthorization", "BaseAuthorization")
                        .WithMany("Authorizations")
                        .HasForeignKey("BaseAuthorizationId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AuthorizationDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Authorization", "Authorization")
                        .WithMany("AuthorizationDetails")
                        .HasForeignKey("AuthorizationId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.BaseAuthorizationDetail", "BaseAuthorizationDetail")
                        .WithMany("AuthorizationDetails")
                        .HasForeignKey("BaseAuthorizationDetailId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AuthorizationTransfer", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AuthorizationDetail", "AuthorizationDetailFrom")
                        .WithMany()
                        .HasForeignKey("AuthorizationDetailFromId");

                    b.HasOne("Almotkaml.Accounting.Domain.AuthorizationDetail", "AuthorizationDetailTo")
                        .WithMany()
                        .HasForeignKey("AuthorizationDetailToId");

                    b.HasOne("Almotkaml.Accounting.Domain.BaseAuthorization", "BaseAuthorization")
                        .WithMany()
                        .HasForeignKey("BaseAuthorizationId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.AuthorizationTransferDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AuthorizationDetail", "AuthorizationDetailFrom")
                        .WithMany()
                        .HasForeignKey("AuthorizationDetailFromId");

                    b.HasOne("Almotkaml.Accounting.Domain.AuthorizationDetail", "AuthorizationDetailTo")
                        .WithMany()
                        .HasForeignKey("AuthorizationDetailToId");

                    b.HasOne("Almotkaml.Accounting.Domain.AuthorizationTransfer", "AuthorizationTransfer")
                        .WithMany("AuthorizationTransferDetails")
                        .HasForeignKey("AuthorizationTransferId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.BaseAuthorization", "BaseAuthorization")
                        .WithMany()
                        .HasForeignKey("BaseAuthorizationId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BankReconciliation", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "BankAccount")
                        .WithMany()
                        .HasForeignKey("BankAccountId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BankReconciliationDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.BankReconciliation", "BankReconciliation")
                        .WithMany("BankReconciliationDetails")
                        .HasForeignKey("BankReconciliationId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BaseAuthorization", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "BaseAccount")
                        .WithMany()
                        .HasForeignKey("BaseAccountId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BaseAuthorizationDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "Account")
                        .WithMany()
                        .HasForeignKey("AccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.BaseAuthorization", "BaseAuthorization")
                        .WithMany("BaseAuthorizationDetails")
                        .HasForeignKey("BaseAuthorizationId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BillBond", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.BillBond", "EntryId")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "ToAccountingManual")
                        .WithMany("BillBonds")
                        .HasForeignKey("ToAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BillBondDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.BillBond", "BillBond")
                        .WithMany("BillBondDetails")
                        .HasForeignKey("BillBondId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "FromAccountingManual")
                        .WithMany("BillBondDetails")
                        .HasForeignKey("FromAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BillCash", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.BillCash", "EntryId")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "ToAccountingManual")
                        .WithMany("BillCashes")
                        .HasForeignKey("ToAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.BillCashDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.BillCash", "BillCash")
                        .WithMany("BillCashDetails")
                        .HasForeignKey("BillCashId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "FromAccountingManual")
                        .WithMany("BillCashDetails")
                        .HasForeignKey("FromAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CanceledBondes", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "AccountingManual")
                        .WithMany()
                        .HasForeignKey("AccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CanceledBondesTemp", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "BankAccount")
                        .WithMany()
                        .HasForeignKey("BankAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.CanceledBondesTemp", "EntryId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "ReceiverAccount")
                        .WithMany()
                        .HasForeignKey("ReceiverAccountId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CashflowstatementDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Cashflowstatement", "Cashflowstatement")
                        .WithMany("CashflowstatementDetails")
                        .HasForeignKey("CashflowstatementId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Custody", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.Custody", "EntryId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "RelatedToAccount")
                        .WithMany()
                        .HasForeignKey("RelatedToAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "ToAccountingManual")
                        .WithMany("Custodies")
                        .HasForeignKey("ToAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.CustodyDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.Custody", "Custody")
                        .WithMany("CustodyDetails")
                        .HasForeignKey("CustodyId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "FromAccountingManual")
                        .WithMany("CustodyDetails")
                        .HasForeignKey("FromAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EntryDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "AccountingManual")
                        .WithMany("EntryDetails")
                        .HasForeignKey("AccountingManualId");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany("EntryDetails")
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithMany("EntryDetails")
                        .HasForeignKey("EntryId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.ExpensesWithoutNotice")
                        .WithMany("EntryDetails")
                        .HasForeignKey("ExpensesWithoutNoticeId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EntryImage", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithMany("EntryImages")
                        .HasForeignKey("EntryId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EstimatedBudgetDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter1")
                        .WithMany()
                        .HasForeignKey("CostCenterId1");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter10")
                        .WithMany()
                        .HasForeignKey("CostCenterId10");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter2")
                        .WithMany()
                        .HasForeignKey("CostCenterId2");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter3")
                        .WithMany()
                        .HasForeignKey("CostCenterId3");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter4")
                        .WithMany()
                        .HasForeignKey("CostCenterId4");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter5")
                        .WithMany()
                        .HasForeignKey("CostCenterId5");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter6")
                        .WithMany()
                        .HasForeignKey("CostCenterId6");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter7")
                        .WithMany()
                        .HasForeignKey("CostCenterId7");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter8")
                        .WithMany()
                        .HasForeignKey("CostCenterId8");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter9")
                        .WithMany()
                        .HasForeignKey("CostCenterId9");

                    b.HasOne("Almotkaml.Accounting.Domain.EstimatedBudget", "EstimatedBudget")
                        .WithMany("EstimatedBudgetDetails")
                        .HasForeignKey("EstimatedBudgetId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ExpensesWithoutNotice", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "BankAccount")
                        .WithMany()
                        .HasForeignKey("BankAccountId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentBill", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Authorization", "Authorization")
                        .WithMany()
                        .HasForeignKey("AuthorizationId");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "CreditAccount")
                        .WithMany("GovernmentBillCredits")
                        .HasForeignKey("CreditAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "DebtAccount")
                        .WithMany("GovernmentBillDebts")
                        .HasForeignKey("DebtAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.GovernmentBill", "EntryId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "ExtraDebtAccount")
                        .WithMany("GovernmentBillExtraDebts")
                        .HasForeignKey("ExtraDebtAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "StampTaxAccount")
                        .WithMany("GovernmentBillStampTax")
                        .HasForeignKey("StampTaxAccountId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentBillDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Authorization", "Authorization")
                        .WithMany()
                        .HasForeignKey("AuthorizationId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "DebtAccount")
                        .WithMany("GovernmentDebtsBill")
                        .HasForeignKey("DebtAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "ExtraDebtAccount")
                        .WithMany("GovernmentDebtsBillExtra")
                        .HasForeignKey("ExtraDebtAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.GovernmentBill", "GovernmentBill")
                        .WithMany("GovernmentBillDetails")
                        .HasForeignKey("GovernmentBillId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentBillImage", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.GovernmentBill", "GovernmentBill")
                        .WithMany("GovernmentBillImages")
                        .HasForeignKey("GovernmentBillId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentCustody", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "CreditAccount")
                        .WithMany("GovernmentCreditCustodies")
                        .HasForeignKey("CreditAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "CustodyAccount")
                        .WithMany("GovernmentCustodies")
                        .HasForeignKey("CustodyAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.GovernmentCustody", "EntryId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "FakeAccount")
                        .WithMany()
                        .HasForeignKey("FakeAccountId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentCustodyDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Authorization", "Authorization")
                        .WithMany()
                        .HasForeignKey("AuthorizationId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "DebtAccount")
                        .WithMany("GovernmentDebtCustodies")
                        .HasForeignKey("DebtAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.GovernmentCustody", "GovernmentCustody")
                        .WithMany("GovernmentCustodyDetails")
                        .HasForeignKey("GovernmentCustodyId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.GovernmentCustodyImage", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.GovernmentCustody", "GovernmentCustody")
                        .WithMany("GovernmentCustodyImages")
                        .HasForeignKey("GovernmentCustodyId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Notification", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Activity", "Activity")
                        .WithMany("Notifications")
                        .HasForeignKey("ActivityId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.User", "Receiver_User")
                        .WithMany("Notifications")
                        .HasForeignKey("Receiver_UserId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.PastSuspendedBond", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "BankAccount")
                        .WithMany()
                        .HasForeignKey("BankAccountId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ReceiptBond", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.ReceiptBond", "EntryId")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "FromAccountingManual")
                        .WithMany("ReceiptBonds")
                        .HasForeignKey("FromAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ReceiptBondDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.ReceiptBond", "ReceiptBond")
                        .WithMany("ReceiptBondDetails")
                        .HasForeignKey("ReceiptBondId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "ToAccountingManual")
                        .WithMany("ReceiptBondDetails")
                        .HasForeignKey("ToAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ReceiptCash", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.ReceiptCash", "EntryId")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "FromAccountingManual")
                        .WithMany("ReceiptCashes")
                        .HasForeignKey("FromAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.ReceiptCashDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.ReceiptCash", "ReceiptCash")
                        .WithMany("ReceiptCashDetails")
                        .HasForeignKey("ReceiptCashId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "ToAccountingManual")
                        .WithMany("ReceiptCashDetails")
                        .HasForeignKey("ToAccountingManualId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Revenue", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "BankAccount")
                        .WithMany()
                        .HasForeignKey("BankAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "CreditAccount")
                        .WithMany()
                        .HasForeignKey("CreditAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithOne()
                        .HasForeignKey("Almotkaml.Accounting.Domain.Revenue", "EntryId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.SaleInvoice", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany()
                        .HasForeignKey("CostCenterId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "CreditAccount")
                        .WithMany("SaleInvoiceCredits")
                        .HasForeignKey("CreditAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "DebtAccount")
                        .WithMany("SaleInvoiceDebts")
                        .HasForeignKey("DebtAccountId");

                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithMany()
                        .HasForeignKey("EntryId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.User", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.UserGroup", "UserGroup")
                        .WithMany("Users")
                        .HasForeignKey("UserGroupId");
                });
        }
    }
}
