using Almotkaml.Accounting.EntityCore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Almotkaml.Accounting.EntityCore
{
    internal class DeletableEntitiesConfigurations
    {
        public static int SmallField => Configurations.SmallField;
        public static int MidField => Configurations.MidField;
        public static string DecimalField => Configurations.DecimalField;
        public static string Table(string name) => "_" + name;
        public static void ConfigureBillBond(EntityTypeBuilder<DeletedBillBond> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedBillBonds)));
            deletedEntity.Property(d => d.BondNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.Receiver).HasMaxLength(SmallField);
        }
        public static void ConfigureBillBondDetail(EntityTypeBuilder<DeletedBillBondDetail> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedBillBondDetails)));
            deletedEntity.Property(d => d.AuthorizationNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.Notes).HasMaxLength(MidField);
            deletedEntity.Property(d => d.ExchangeRate).ForSqlServerHasColumnType(DecimalField);
            deletedEntity.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);
        }
        public static void ConfigureBillCash(EntityTypeBuilder<DeletedBillCash> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedBillCashes)));
            deletedEntity.Property(d => d.Receiver).HasMaxLength(SmallField);
        }
        public static void ConfigureBillCashDetail(EntityTypeBuilder<DeletedBillCashDetail> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedBillCashDetails)));
            deletedEntity.Property(d => d.AuthorizationNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.Notes).HasMaxLength(MidField);
            deletedEntity.Property(d => d.ExchangeRate).ForSqlServerHasColumnType(DecimalField);
            deletedEntity.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);
        }

        public static void ConfigureEntry(EntityTypeBuilder<DeletedEntry> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedEntries)));
            deletedEntity.Property(d => d.Description).HasMaxLength(MidField);
        }
        public static void ConfigureEntryDetail(EntityTypeBuilder<DeletedEntryDetail> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedEntryDetails)));
            deletedEntity.Property(d => d.CostCenterName).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.Notes).HasMaxLength(MidField);
            deletedEntity.Property(d => d.Credit).ForSqlServerHasColumnType(DecimalField);
            deletedEntity.Property(d => d.Debt).ForSqlServerHasColumnType(DecimalField);
        }

        public static void ConfigureReceiptBond(EntityTypeBuilder<DeletedReceiptBond> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedReceiptBonds)));
            deletedEntity.Property(d => d.BondNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.Receiver).HasMaxLength(SmallField);
        }
        public static void ConfigureReceiptBondDetail(EntityTypeBuilder<DeletedReceiptBondDetail> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedReceiptBondDetails)));
            deletedEntity.Property(d => d.AuthorizationNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.Notes).HasMaxLength(MidField);
            deletedEntity.Property(d => d.ExchangeRate).ForSqlServerHasColumnType(DecimalField);
            deletedEntity.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);
        }
        public static void ConfigureReceiptCash(EntityTypeBuilder<DeletedReceiptCash> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedReceiptCashes)));
            deletedEntity.Property(d => d.Receiver).HasMaxLength(SmallField);
        }
        public static void ConfigureReceiptCashDetail(EntityTypeBuilder<DeletedReceiptCashDetail> deletedEntity)
        {
            deletedEntity.ToTable(Table(nameof(AccountingDbContext.DeletedReceiptCashDetails)));
            deletedEntity.Property(d => d.AuthorizationNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            deletedEntity.Property(d => d.Notes).HasMaxLength(MidField);
            deletedEntity.Property(d => d.ExchangeRate).ForSqlServerHasColumnType(DecimalField);
            deletedEntity.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);
        }
        public static void ConfigureDeletedCustody(EntityTypeBuilder<DeletedCustody> deletedCustody)
        {
            deletedCustody.ToTable(Table(nameof(AccountingDbContext.DeletedCustodies)));
        }
        public static void ConfigureDeletedCustodyDetail(EntityTypeBuilder<DeletedCustodyDetail> deletedCustodyDetail)
        {
            deletedCustodyDetail.ToTable(Table(nameof(AccountingDbContext.DeletedCustodyDetails)));
            deletedCustodyDetail.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            deletedCustodyDetail.Property(d => d.Notes).HasMaxLength(SmallField);
            deletedCustodyDetail.Property(d => d.ExchangeRate).HasColumnType(DecimalField);
            deletedCustodyDetail.Property(d => d.Value).HasColumnType(DecimalField);
        }

        public static void ConfigureDeletedGovernmentBill(EntityTypeBuilder<DeletedGovernmentBill> deletedGovernmentBill)
        {
            deletedGovernmentBill.ToTable(Table(nameof(AccountingDbContext.DeletedGovernmentBills)));
            deletedGovernmentBill.Property(d => d.Receiver).HasMaxLength(SmallField);
            deletedGovernmentBill.Property(d => d.Statement).HasMaxLength(MidField);
        }
        public static void ConfigureDeletedGovernmentCustody(EntityTypeBuilder<DeletedGovernmentCustody> deletedGovernmentCustody)
        {
            deletedGovernmentCustody.ToTable(Table(nameof(AccountingDbContext.DeletedGovernmentCustodies)));
            deletedGovernmentCustody.Property(c => c.Receiver).HasMaxLength(SmallField);
            deletedGovernmentCustody.Property(c => c.Statement).HasMaxLength(MidField);
        }
        public static void ConfigureDeletedGovernmentCustodyDetail(EntityTypeBuilder<DeletedGovernmentCustodyDetail> deletedGovernmentCustodyDetail)
        {
            deletedGovernmentCustodyDetail.ToTable(Table(nameof(AccountingDbContext.DeletedGovernmentCustodyDetails)));
            deletedGovernmentCustodyDetail.Property(d => d.Note).HasMaxLength(SmallField);
            deletedGovernmentCustodyDetail.Property(d => d.Value).HasColumnType(DecimalField);
        }

    }
}