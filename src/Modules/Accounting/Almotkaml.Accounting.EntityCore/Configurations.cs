using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.EntityCore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Almotkaml.Accounting.EntityCore
{
    public static class Configurations
    {
        #region helpers

        public static string DateCreated => "_" + nameof(DateCreated);
        public static string DateModified => "_" + nameof(DateModified);
        public static string CreatedBy => "_" + nameof(CreatedBy);
        public static string ModifiedBy => "_" + nameof(ModifiedBy);
        public static string Column(string name) => "_" + name;
        public static int SmallField => 128;
        public static int MidField => 1000;
        public static int BigField => 4000;
        public static string DecimalField => "decimal(18,3)";
        public static string ToMd5(this string value)
        {
            var x = new MD5CryptoServiceProvider();
            byte[] bs = Encoding.UTF8.GetBytes(value);
            bs = x.ComputeHash(bs);
            var s = new StringBuilder();
            foreach (byte b in bs)
            {
                s.Append(b.ToString("x2").ToLower());
            }
            return s.ToString();
        }
        /// <summary>PBKDF2-SHA256 مع ملح عشوائي — الصيغة v2$ iterations$ salt$ hash</summary>
        public static string ToPasswordHash(this string value)
        {
            if (value == null) return null;
            var salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(salt);
            using (var pbkdf2 = new Rfc2898DeriveBytes(value, salt, 100000, HashAlgorithmName.SHA256))
            {
                var hash = pbkdf2.GetBytes(32);
                return "v2$100000$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
            }
        }

        public static bool IsPasswordValid(this string stored, string attempt)
        {
            if (string.IsNullOrEmpty(stored)) return false;
            if (stored.StartsWith("v2$", StringComparison.Ordinal))
            {
                var parts = stored.Split('$');
                int iterations;
                if (parts.Length != 4 || !int.TryParse(parts[1], out iterations)) return false;
                byte[] given;
                try { given = Convert.FromBase64String(parts[3]); }
                catch { return false; }
                using (var pbkdf2 = new Rfc2898DeriveBytes(attempt, Convert.FromBase64String(parts[2]), iterations, HashAlgorithmName.SHA256))
                {
                    var calc = pbkdf2.GetBytes(given.Length);
                    var diff = 0;
                    for (var i = 0; i < calc.Length; i++) diff |= calc[i] ^ given[i];
                    return diff == 0;
                }
            }
            // كلمة قديمة بصيغة MD5
            return string.Equals(stored, attempt?.ToMd5(), StringComparison.OrdinalIgnoreCase);
        }

        public static bool NeedsRehash(this string stored)
            => string.IsNullOrEmpty(stored) || !stored.StartsWith("v2$", StringComparison.Ordinal);


        #endregion
        private static void SharedConfigurations<TEntityBuilder>(TEntityBuilder entity)
            where TEntityBuilder : EntityTypeBuilder
        {
            entity.Property<DateTime>(DateCreated);
            entity.Property<DateTime>(DateModified);
            entity.Property<int>(CreatedBy);
            entity.Property<int>(ModifiedBy);
        }

        public static void ConfigureUserGroup(EntityTypeBuilder<UserGroup> userGroup)
        {
            userGroup.Property(g => g.Name).HasMaxLength(SmallField).IsRequired();
            userGroup.Ignore(g => g.Permissions);
            userGroup.Property<string>(Column(nameof(UserGroup.Permissions))).IsRequired();
            userGroup.HasMany(g => g.Users).WithOne(u => u.UserGroup).OnDelete(DeleteBehavior.Restrict);
            SharedConfigurations(userGroup);
        }

        public static void ConfigureUser(EntityTypeBuilder<User> user)
        {
            user.Property(u => u.UserName).HasMaxLength(SmallField).IsRequired();
            user.Property(u => u.Title).HasMaxLength(SmallField).IsRequired();
            user.Property(u => u.Password).HasMaxLength(SmallField).IsRequired();
            user.Ignore(u => u.Notify);
            user.Property<string>(Column(nameof(User.Notify))).IsRequired();
            user.HasOne(u => u.UserGroup).WithMany(g => g.Users).OnDelete(DeleteBehavior.Restrict);
            user.HasMany(u => u.Activities).WithOne(a => a.FiredBy_User).OnDelete(DeleteBehavior.Restrict);
            user.HasMany(u => u.Notifications).WithOne(n => n.Receiver_User).OnDelete(DeleteBehavior.Restrict);
            user.HasMany(a => a.Activities).WithOne().OnDelete(DeleteBehavior.Restrict);
            SharedConfigurations(user);
        }

        public static void ConfigureActivity(EntityTypeBuilder<Activity> activity)
        {
            activity.Property(a => a.Type).HasMaxLength(SmallField).IsRequired();
            activity.HasOne(a => a.FiredBy_User).WithMany(u => u.Activities).OnDelete(DeleteBehavior.Restrict);
            activity.HasMany(a => a.Notifications).WithOne(n => n.Activity).OnDelete(DeleteBehavior.Cascade);
        }

        public static void ConfigureNotification(EntityTypeBuilder<Notification> notification)
        {
            notification.HasOne(n => n.Receiver_User).WithMany(u => u.Notifications).OnDelete(DeleteBehavior.Restrict);
            notification.HasOne(n => n.Activity).WithMany(a => a.Notifications).OnDelete(DeleteBehavior.Cascade);
        }

        public static void ConfigureSetting(EntityTypeBuilder<Setting> setting)
        {
            setting.HasKey(s => s.Name);
            setting.Property(s => s.Value).IsRequired().HasMaxLength(MidField);
        }
        public static void ConfigureAccountingLevel(EntityTypeBuilder<AccountingLevel> accountingLevel)
        {
            accountingLevel.Property(l => l.Name).IsRequired().HasMaxLength(SmallField);
            accountingLevel.HasMany(l => l.AccountingManuals)
                .WithOne(a => a.Level)
                .HasForeignKey(a => a.AccountingLevelId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }

        public static void ConfigureAccountingManual(EntityTypeBuilder<AccountingManual> accountingManual)
        {
            accountingManual.Property(a => a.Name).IsRequired().HasMaxLength(SmallField);
            accountingManual.Property(a => a.Number).IsRequired().HasMaxLength(SmallField);
            accountingManual.Property(a => a.OldNumber).HasMaxLength(SmallField);
            accountingManual.Property(a => a.Balance).ForSqlServerHasColumnType(DecimalField);

            accountingManual.HasOne(a => a.Level)
                .WithMany(l => l.AccountingManuals)
                .HasForeignKey(a => a.AccountingLevelId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasOne(a => a.Parent)
                .WithMany(a => a.AccountingManuals)
                .HasForeignKey(a => a.ParentId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.BillBonds)
                .WithOne(b => b.ToAccountingManual)
                .HasForeignKey(b => b.ToAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.BillCashes)
                .WithOne(b => b.ToAccountingManual)
                .HasForeignKey(b => b.ToAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.BillBondDetails)
                .WithOne(b => b.FromAccountingManual)
                .HasForeignKey(b => b.FromAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.BillCashDetails)
                .WithOne(b => b.FromAccountingManual)
                .HasForeignKey(b => b.FromAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.ReceiptBonds)
                .WithOne(b => b.FromAccountingManual)
                .HasForeignKey(b => b.FromAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.ReceiptBondDetails)
                .WithOne(b => b.ToAccountingManual)
                .HasForeignKey(b => b.ToAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.ReceiptCashes)
                .WithOne(b => b.FromAccountingManual)
                .HasForeignKey(b => b.FromAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.ReceiptCashDetails)
                .WithOne(b => b.ToAccountingManual)
                .HasForeignKey(b => b.ToAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.EntryDetails)
                .WithOne(e => e.AccountingManual)
                .IsRequired()
                .HasForeignKey(e => e.AccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.Custodies)
                .WithOne(e => e.ToAccountingManual)
                .IsRequired()
                .HasForeignKey(e => e.ToAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.CustodyDetails)
                .WithOne(e => e.FromAccountingManual)
                .IsRequired()
                .HasForeignKey(e => e.FromAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.GovernmentBillCredits)
                .WithOne(e => e.CreditAccount)
                .IsRequired()
                .HasForeignKey(e => e.CreditAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.GovernmentBillExtraDebts)
                .WithOne(e => e.ExtraDebtAccount)
                .IsRequired(false)
                .HasForeignKey(e => e.ExtraDebtAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.GovernmentBillStampTax)
                .WithOne(e => e.StampTaxAccount)
                .IsRequired(false)
                .HasForeignKey(e => e.StampTaxAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.GovernmentBillDebts)
                .WithOne(e => e.DebtAccount)
                .IsRequired()
                .HasForeignKey(e => e.DebtAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.SaleInvoiceCredits)
               .WithOne(e => e.CreditAccount)
               .IsRequired()
               .HasForeignKey(e => e.CreditAccountId)
               .OnDelete(DeleteBehavior.Restrict);

            accountingManual.HasMany(a => a.SaleInvoiceDebts)
              .WithOne(e => e.DebtAccount)
              .IsRequired()
              .HasForeignKey(e => e.DebtAccountId)
              .OnDelete(DeleteBehavior.Restrict);


            SharedConfigurations(accountingManual);
        }

        public static void ConfigureCostCenter(EntityTypeBuilder<CostCenter> costCenter)
        {
            costCenter.Property(c => c.Name).IsRequired().HasMaxLength(SmallField);
            costCenter.Property(c => c.Code).IsRequired().HasMaxLength(SmallField);

            costCenter.HasMany(c => c.EntryDetails)
                .WithOne(e => e.CostCenter)
                .HasForeignKey(c => c.CostCenterId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(costCenter);
        }


        public static void ConfigureEntry(EntityTypeBuilder<Entry> entry)
        {
            entry.Property(e => e.Statement).HasMaxLength(MidField);

            entry.HasMany(d => d.EntryDetails)
                .WithOne(e => e.Entry)
                .HasForeignKey(d => d.EntryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(entry);
        }

        public static void ConfigureEntryDetail(EntityTypeBuilder<EntryDetail> entryDetail)
        {
            entryDetail.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            entryDetail.Property(d => d.CostCenterName).HasMaxLength(SmallField);
            entryDetail.Property(d => d.Credit).ForSqlServerHasColumnType(DecimalField);
            entryDetail.Property(b => b.BondNumber).HasMaxLength(SmallField);
            entryDetail.Property(d => d.Debt).ForSqlServerHasColumnType(DecimalField);

            entryDetail.HasOne(d => d.CostCenter)
                .WithMany(c => c.EntryDetails)
                .HasForeignKey(c => c.CostCenterId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entryDetail.HasOne(d => d.AccountingManual)
                .WithMany(a => a.EntryDetails)
                .IsRequired()
                .HasForeignKey(e => e.AccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            entryDetail.HasOne(d => d.Entry)
                .WithMany(e => e.EntryDetails)
                .HasForeignKey(d => d.EntryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            entryDetail.Property(d => d.Notes).HasMaxLength(MidField);

            SharedConfigurations(entryDetail);
        }


        public static void ConfigureBillBond(EntityTypeBuilder<BillBond> billBond)
        {
            billBond.Property(b => b.Receiver).IsRequired().HasMaxLength(SmallField);
            billBond.Property(e => e.Statement).HasMaxLength(MidField);

            billBond.HasOne(b => b.Entry)
                .WithOne()
                .HasForeignKey<BillBond>(b => b.EntryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            billBond.HasMany(b => b.BillBondDetails)
                .WithOne(d => d.BillBond)
                .HasForeignKey(d => d.BillBondId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            billBond.HasOne(b => b.ToAccountingManual)
                .WithMany(a => a.BillBonds)
                .HasForeignKey(b => b.ToAccountingManualId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(billBond);
        }
        public static void ConfigureBillBondDetail(EntityTypeBuilder<BillBondDetail> billBondDetail)
        {
            billBondDetail.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            billBondDetail.Property(d => d.AuthorizationNumber).HasMaxLength(SmallField);
            billBondDetail.Property(d => d.Notes).HasMaxLength(MidField);
            billBondDetail.Property(d => d.ExchangeRate).ForSqlServerHasColumnType(DecimalField);
            billBondDetail.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);
            billBondDetail.Property(d => d.BondNumber).HasMaxLength(SmallField);

            billBondDetail
                .HasOne(d => d.BillBond)
                .WithMany(b => b.BillBondDetails)
                .HasForeignKey(b => b.BillBondId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            billBondDetail.HasOne(d => d.FromAccountingManual)
                .WithMany(a => a.BillBondDetails)
                .HasForeignKey(d => d.FromAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            billBondDetail.HasOne(d => d.CostCenter)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(billBondDetail);
        }


        public static void ConfigureBillCash(EntityTypeBuilder<BillCash> billCash)
        {
            billCash.ToTable("BillCashes");

            billCash.Property(b => b.Receiver).IsRequired().HasMaxLength(SmallField);
            billCash.Property(e => e.Statement).HasMaxLength(MidField);

            billCash.HasOne(b => b.Entry)
                .WithOne()
                .HasForeignKey<BillCash>(b => b.EntryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            billCash.HasMany(b => b.BillCashDetails)
                .WithOne(d => d.BillCash)
                .HasForeignKey(d => d.BillCashId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            billCash.HasOne(b => b.ToAccountingManual)
                .WithMany(a => a.BillCashes)
                .HasForeignKey(b => b.ToAccountingManualId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(billCash);
        }
        public static void ConfigureBillCashDetail(EntityTypeBuilder<BillCashDetail> billCashDetail)
        {
            billCashDetail.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            billCashDetail.Property(d => d.AuthorizationNumber).HasMaxLength(SmallField);
            billCashDetail.Property(d => d.Notes).HasMaxLength(MidField);
            billCashDetail.Property(d => d.ExchangeRate).ForSqlServerHasColumnType(DecimalField);
            billCashDetail.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);
            billCashDetail.Property(d => d.BondNumber).HasMaxLength(SmallField);

            billCashDetail
                .HasOne(d => d.BillCash)
                .WithMany(b => b.BillCashDetails)
                .HasForeignKey(b => b.BillCashId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            billCashDetail.HasOne(d => d.FromAccountingManual)
                .WithMany(a => a.BillCashDetails)
                .HasForeignKey(d => d.FromAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            billCashDetail.HasOne(d => d.CostCenter)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(billCashDetail);
        }
        public static void ConfigureReceiptBond(EntityTypeBuilder<ReceiptBond> receiptBond)
        {
            receiptBond.Property(b => b.Receiver).IsRequired().HasMaxLength(SmallField);
            receiptBond.Property(b => b.BondNumber).IsRequired().HasMaxLength(SmallField);
            receiptBond.Property(e => e.Statement).HasMaxLength(MidField);

            receiptBond.HasOne(b => b.Entry)
                .WithOne()
                .HasForeignKey<ReceiptBond>(b => b.EntryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            receiptBond.HasMany(b => b.ReceiptBondDetails)
                .WithOne(d => d.ReceiptBond)
                .HasForeignKey(d => d.ReceiptBondId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            receiptBond.HasOne(b => b.FromAccountingManual)
                .WithMany(a => a.ReceiptBonds)
                .HasForeignKey(b => b.FromAccountingManualId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(receiptBond);
        }
        public static void ConfigureReceiptBondDetail(EntityTypeBuilder<ReceiptBondDetail> receiptBondDetail)
        {
            receiptBondDetail.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            receiptBondDetail.Property(d => d.AuthorizationNumber).HasMaxLength(SmallField);
            receiptBondDetail.Property(d => d.Notes).HasMaxLength(MidField);
            receiptBondDetail.Property(d => d.ExchangeRate).ForSqlServerHasColumnType(DecimalField);
            receiptBondDetail.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);
            receiptBondDetail.Property(d => d.BondNumber).HasMaxLength(SmallField);

            receiptBondDetail
                .HasOne(d => d.ReceiptBond)
                .WithMany(b => b.ReceiptBondDetails)
                .HasForeignKey(b => b.ReceiptBondId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            receiptBondDetail.HasOne(d => d.ToAccountingManual)
                .WithMany(a => a.ReceiptBondDetails)
                .HasForeignKey(d => d.ToAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            receiptBondDetail.HasOne(d => d.CostCenter)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(receiptBondDetail);
        }
        public static void ConfigureReceiptCash(EntityTypeBuilder<ReceiptCash> receiptCash)
        {
            receiptCash.ToTable("ReceiptCashes");

            receiptCash.Property(b => b.Receiver).IsRequired().HasMaxLength(SmallField);
            receiptCash.Property(e => e.Statement).HasMaxLength(MidField);

            receiptCash.HasOne(b => b.Entry)
                .WithOne()
                .HasForeignKey<ReceiptCash>(b => b.EntryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            receiptCash.HasMany(b => b.ReceiptCashDetails)
                .WithOne(d => d.ReceiptCash)
                .HasForeignKey(d => d.ReceiptCashId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            receiptCash.HasOne(b => b.FromAccountingManual)
                .WithMany(a => a.ReceiptCashes)
                .HasForeignKey(b => b.FromAccountingManualId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(receiptCash);
        }
        public static void ConfigureReceiptCashDetail(EntityTypeBuilder<ReceiptCashDetail> receiptCashDetail)
        {
            receiptCashDetail.Property(d => d.DocumentNumber).HasMaxLength(SmallField);
            receiptCashDetail.Property(d => d.AuthorizationNumber).HasMaxLength(SmallField);
            receiptCashDetail.Property(d => d.Notes).HasMaxLength(MidField);
            receiptCashDetail.Property(d => d.ExchangeRate).ForSqlServerHasColumnType(DecimalField);
            receiptCashDetail.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);
            receiptCashDetail.Property(d => d.BondNumber).HasMaxLength(SmallField);
            //======staco
            receiptCashDetail.Property(d => d.ThatAboutStaco).HasMaxLength(SmallField);
            receiptCashDetail.Property(d => d.AccountNumberListStaco).HasMaxLength(SmallField);
            receiptCashDetail.Property(d => d.AccountNumberStaco).HasMaxLength(SmallField);
            receiptCashDetail.Property(d => d.BankNameStaco).HasMaxLength(SmallField);
            receiptCashDetail.Property(d => d.BankSupplyNumberStaco).HasMaxLength(SmallField);
            receiptCashDetail.Property(d => d.BondNumberStaco).HasMaxLength(SmallField);
            receiptCashDetail.Property(d => d.OtherStaco).HasMaxLength(SmallField);
            //===========
            receiptCashDetail
                .HasOne(d => d.ReceiptCash)
                .WithMany(b => b.ReceiptCashDetails)
                .HasForeignKey(b => b.ReceiptCashId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            receiptCashDetail.HasOne(d => d.ToAccountingManual)
                .WithMany(a => a.ReceiptCashDetails)
                .HasForeignKey(d => d.ToAccountingManualId)
                .OnDelete(DeleteBehavior.Restrict);

            receiptCashDetail.HasOne(d => d.CostCenter)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(receiptCashDetail);
        }
        public static void ConfigureEstimatedBudget(EntityTypeBuilder<EstimatedBudget> estimatedBudget)
        {
            estimatedBudget.Property(d => d.Title).HasMaxLength(MidField);

            estimatedBudget
                .HasMany(d => d.EstimatedBudgetDetails)
                .WithOne(b => b.EstimatedBudget)
                .HasForeignKey(d => d.EstimatedBudgetId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            estimatedBudget.Property(e => e.Title).IsRequired().HasMaxLength(SmallField);

            SharedConfigurations(estimatedBudget);
        }
        public static void ConfigureEstimatedBudgetDetail(EntityTypeBuilder<EstimatedBudgetDetail> estimatedBudgetDetail)
        {
            estimatedBudgetDetail.Property(d => d.Field1).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field2).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field3).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field4).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field5).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field6).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field7).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field8).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field9).HasMaxLength(SmallField);
            estimatedBudgetDetail.Property(d => d.Field10).HasMaxLength(SmallField);

            estimatedBudgetDetail
                .HasOne(d => d.EstimatedBudget)
                .WithMany(b => b.EstimatedBudgetDetails)
                .HasForeignKey(d => d.EstimatedBudgetId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            estimatedBudgetDetail.HasOne(d => d.CostCenter1)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId1)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter2)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId2)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter3)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId3)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter4)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId4)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter5)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId5)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter6)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId6)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter7)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId7)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter8)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId8)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter9)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId9)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            estimatedBudgetDetail.HasOne(d => d.CostCenter10)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId10)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(estimatedBudgetDetail);
        }

        public static void ConfigureCashflowstatement(EntityTypeBuilder<Cashflowstatement> cashflowstatement)
        {
            cashflowstatement.Property(d => d.Title).HasMaxLength(MidField);

            cashflowstatement
                .HasMany(d => d.CashflowstatementDetails)
                .WithOne(b => b.Cashflowstatement)
                .HasForeignKey(d => d.CashflowstatementId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            cashflowstatement.Property(e => e.Title).IsRequired().HasMaxLength(SmallField);
            cashflowstatement.Property(e => e.CostCenterId).IsRequired().HasMaxLength(SmallField);


            SharedConfigurations(cashflowstatement);
        }
        public static void ConfigureCashflowstatementDetail(EntityTypeBuilder<CashflowstatementDetail> cashflowstatementDetail)
        {
            cashflowstatementDetail.Property(d => d.Field1).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field2).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field3).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field4).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field5).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field6).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field7).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field8).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field9).HasMaxLength(SmallField);
            cashflowstatementDetail.Property(d => d.Field10).HasMaxLength(SmallField);

            cashflowstatementDetail
                .HasOne(d => d.Cashflowstatement)
                .WithMany(b => b.CashflowstatementDetails)
                .HasForeignKey(d => d.CashflowstatementId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(cashflowstatementDetail);
            //cashflowstatementDetail
            //    .HasOne(d => d.CostCenterId1??0)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId1)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //cashflowstatementDetail.HasOne(d => d.CostCenter2)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId2)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //cashflowstatementDetail.HasOne(d => d.CostCenter3)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId3)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //cashflowstatementDetail.HasOne(d => d.CostCenter4)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId4)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //cashflowstatementDetail.HasOne(d => d.CostCenter5)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId5)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //cashflowstatementDetail.HasOne(d => d.CostCenter6)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId6)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //estimatedBudgetDetail.HasOne(d => d.CostCenter7)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId7)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //estimatedBudgetDetail.HasOne(d => d.CostCenter8)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId8)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //estimatedBudgetDetail.HasOne(d => d.CostCenter9)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId9)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            //estimatedBudgetDetail.HasOne(d => d.CostCenter10)
            //    .WithMany()
            //    .HasForeignKey(d => d.CostCenterId10)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

        }

        public static void ConfigureInfo(EntityTypeBuilder<Info> info)
        {
            info.HasKey(s => s.Name);
            info.Property(s => s.Value).HasMaxLength(MidField);
        }

        public static void ConfigureAssetGroup(EntityTypeBuilder<AssetGroup> assetGroup)
        {
            assetGroup.Property(a => a.Name).IsRequired().HasMaxLength(SmallField);

            assetGroup.HasOne(a => a.DebtAccount)
                .WithMany()
                .HasForeignKey(a => a.DebtAccountId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            assetGroup.HasOne(a => a.CreditAccount)
                .WithMany()
                .HasForeignKey(a => a.CreditAccountId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            assetGroup.HasMany(a => a.Assets)
                .WithOne(a => a.AssetGroup)
                .HasForeignKey(a => a.AssetGroupId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            assetGroup.HasMany(a => a.AssetGroupFields)
                .WithOne(a => a.AssetGroup)
                .HasForeignKey(a => a.AssetGroupId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(assetGroup);
        }

        public static void ConfigureAsset(EntityTypeBuilder<Asset> asset)
        {
            asset.Property(a => a.ShortDescription).IsRequired().HasMaxLength(SmallField);
            asset.Property(a => a.SuspentionNote).HasMaxLength(MidField);
            asset.Property(a => a.Cost).HasColumnType(DecimalField);
            asset.Property(a => a.PastTotalDepreciationValue).HasColumnType(DecimalField);

            asset.HasOne(a => a.AssetGroup)
                .WithMany(a => a.Assets)
                .HasForeignKey(a => a.AssetGroupId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            asset.HasOne(a => a.CostCenter)
                .WithMany()
                .HasForeignKey(a => a.CostCenterId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            asset.HasMany(a => a.AssetFields)
                .WithOne(a => a.Asset)
                .HasForeignKey(a => a.AssetId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(asset);
        }

        public static void ConfigureAssetGroupField(EntityTypeBuilder<AssetGroupField> assetGroupField)
        {
            assetGroupField.Property(a => a.Name).IsRequired().HasMaxLength(SmallField);
            assetGroupField.Property(a => a.Options).HasMaxLength(MidField);

            assetGroupField.HasOne(a => a.AssetGroup)
                .WithMany(a => a.AssetGroupFields)
                .HasForeignKey(a => a.AssetGroupId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(assetGroupField);
        }

        public static void ConfigureAssetField(EntityTypeBuilder<AssetField> assetField)
        {
            assetField.HasKey(a => new { a.AssetId, a.AssetGroupFieldId });
            assetField.Property(a => a.Value).HasMaxLength(MidField);

            assetField.HasOne(a => a.Asset)
                .WithMany(a => a.AssetFields)
                .HasForeignKey(a => a.AssetId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            assetField.HasOne(a => a.AssetGroupField)
                .WithMany()
                .HasForeignKey(a => a.AssetGroupFieldId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(assetField);
        }

        public static void ConfigureCustody(EntityTypeBuilder<Custody> custody)
        {
            custody.Property(e => e.Statement).HasMaxLength(MidField);

            custody.HasOne(c => c.Entry)
                .WithOne()
                .HasForeignKey<Custody>(c => c.EntryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            custody.HasOne(c => c.RelatedToAccount)
                .WithMany()
                .HasForeignKey(c => c.RelatedToAccountId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            custody.HasOne(c => c.ToAccountingManual)
                .WithMany(c => c.Custodies)
                .HasForeignKey(c => c.ToAccountingManualId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            custody.HasMany(c => c.CustodyDetails)
                .WithOne(c => c.Custody)
                .HasForeignKey(c => c.CustodyId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(custody);
        }

        public static void ConfigureCustodyDetail(EntityTypeBuilder<CustodyDetail> custodyDetail)
        {
            custodyDetail.Property(d => d.ExchangeRate)
                .HasColumnType(DecimalField);

            custodyDetail.Property(c => c.Value)
                .HasColumnType(DecimalField);

            custodyDetail.Property(d => d.DocumentNumber)
                .IsRequired(false)
                .HasMaxLength(SmallField);

            custodyDetail.Property(d => d.Notes)
                .IsRequired(false)
                .HasMaxLength(SmallField);

            custodyDetail.HasOne(d => d.CostCenter)
                .WithMany()
                .HasForeignKey(d => d.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            custodyDetail.HasOne(d => d.Custody)
                .WithMany(c => c.CustodyDetails)
                .HasForeignKey(d => d.CustodyId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            custodyDetail.HasOne(d => d.FromAccountingManual)
                .WithMany(d => d.CustodyDetails)
                .HasForeignKey(d => d.FromAccountingManualId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(custodyDetail);
        }

        public static void ConfigureFiscalYear(EntityTypeBuilder<FiscalYear> fiscalYear)
        {
            SharedConfigurations(fiscalYear);
        }

        public static void ConfigureGovernmentBill(EntityTypeBuilder<GovernmentBill> governmentBill)
        {
            governmentBill.Property(g => g.Receiver).IsRequired().HasMaxLength(SmallField);
            governmentBill.Property(g => g.Statement).IsRequired().HasMaxLength(MidField);
            governmentBill.Property(g => g.Value).HasColumnType(DecimalField);
            governmentBill.Property(g => g.ExtraValue).HasColumnType(DecimalField);
            governmentBill.Property(d => d.DebtBondNumber).HasMaxLength(SmallField);

            governmentBill.HasOne(g => g.Authorization)
                .WithMany()
                .IsRequired(false)
                .HasForeignKey(g => g.AuthorizationId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentBill.HasOne(g => g.CostCenter)
                .WithMany()
                .IsRequired()
                .HasForeignKey(g => g.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentBill.HasOne(g => g.Entry)
                .WithOne()
                .IsRequired(false)
                .HasForeignKey<GovernmentBill>(g => g.EntryId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentBill.HasOne(g => g.CreditAccount)
                .WithMany(a => a.GovernmentBillCredits)
                .IsRequired()
                .HasForeignKey(g => g.CreditAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentBill.HasOne(g => g.ExtraDebtAccount)
                .WithMany(a => a.GovernmentBillExtraDebts)
                .IsRequired(false)
                .HasForeignKey(g => g.ExtraDebtAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentBill.HasOne(g => g.DebtAccount)
                .WithMany(a => a.GovernmentBillDebts)
                .IsRequired()
                .HasForeignKey(g => g.DebtAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(governmentBill);
        }
        public static void ConfigureGovernmentBillDetail(EntityTypeBuilder<GovernmentBillDetail> governmentBillDetail)
        {
            governmentBillDetail.Property(g => g.Value).HasColumnType(DecimalField);

            governmentBillDetail.HasOne(g => g.GovernmentBill)
               .WithMany(g => g.GovernmentBillDetails)
               .IsRequired()
               .HasForeignKey(g => g.GovernmentBillId)
               .OnDelete(DeleteBehavior.Cascade);

            governmentBillDetail.HasOne(g => g.ExtraDebtAccount)
              .WithMany(a => a.GovernmentDebtsBillExtra)
              .IsRequired(false)
              .HasForeignKey(g => g.ExtraDebtAccountId)
              .OnDelete(DeleteBehavior.Restrict);

            governmentBillDetail.HasOne(g => g.Authorization)
                .WithMany()
                .IsRequired(false)
                .HasForeignKey(g => g.AuthorizationId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentBillDetail.HasOne(g => g.DebtAccount)
                .WithMany(a => a.GovernmentDebtsBill)
                .IsRequired()
                .HasForeignKey(g => g.DebtAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(governmentBillDetail);
        }


        public static void ConfigureBaseAuthorization(EntityTypeBuilder<BaseAuthorization> baseAuthorization)
        {
            baseAuthorization.HasMany(a => a.BaseAuthorizationDetails)
                .WithOne(d => d.BaseAuthorization)
                .IsRequired()
                .HasForeignKey(d => d.BaseAuthorizationId)
                .OnDelete(DeleteBehavior.Cascade);

            baseAuthorization.HasMany(a => a.Authorizations)
                .WithOne(a => a.BaseAuthorization)
                .IsRequired()
                .HasForeignKey(a => a.BaseAuthorizationId)
                .OnDelete(DeleteBehavior.Restrict);

            baseAuthorization.HasOne(a => a.BaseAccount)
                .WithMany()
                .IsRequired()
                .HasForeignKey(a => a.BaseAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(baseAuthorization);
        }
        public static void ConfigureBaseAuthorizationDetail(EntityTypeBuilder<BaseAuthorizationDetail> baseAuthorizationDetail)
        {
            baseAuthorizationDetail.Property(d => d.Value).HasColumnType(DecimalField);

            baseAuthorizationDetail.HasOne(d => d.BaseAuthorization)
                .WithMany(a => a.BaseAuthorizationDetails)
                .IsRequired()
                .HasForeignKey(d => d.BaseAuthorizationId)
                .OnDelete(DeleteBehavior.Cascade);

            baseAuthorizationDetail.HasMany(d => d.AuthorizationDetails)
                .WithOne(a => a.BaseAuthorizationDetail)
                .IsRequired()
                .HasForeignKey(d => d.BaseAuthorizationDetailId)
                .OnDelete(DeleteBehavior.Restrict);

            baseAuthorizationDetail.HasOne(d => d.Account)
                .WithMany()
                .IsRequired()
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(baseAuthorizationDetail);
        }

        public static void ConfigureAuthorization(EntityTypeBuilder<Authorization> authorization)
        {
            authorization.Property(a => a.Number).IsRequired().HasMaxLength(SmallField);

            authorization.HasOne(a => a.BaseAuthorization)
                .WithMany(a => a.Authorizations)
                .IsRequired()
                .HasForeignKey(a => a.BaseAuthorizationId)
                .OnDelete(DeleteBehavior.Restrict);

            authorization.HasMany(a => a.AuthorizationDetails)
                .WithOne(d => d.Authorization)
                .IsRequired()
                .HasForeignKey(d => d.AuthorizationId)
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(authorization);
        }
        public static void ConfigureAuthorizationDetail(EntityTypeBuilder<AuthorizationDetail> authorizationDetail)
        {
            authorizationDetail.Property(d => d.Value).HasColumnType(DecimalField);

            authorizationDetail.HasOne(d => d.Authorization)
                .WithMany(a => a.AuthorizationDetails)
                .IsRequired()
                .HasForeignKey(d => d.AuthorizationId)
                .OnDelete(DeleteBehavior.Cascade);

            authorizationDetail.HasOne(d => d.BaseAuthorizationDetail)
                .WithMany(d => d.AuthorizationDetails)
                .IsRequired()
                .HasForeignKey(d => d.BaseAuthorizationDetailId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(authorizationDetail);
        }
        public static void ConfigureGovernmentCustody(EntityTypeBuilder<GovernmentCustody> governmentCustody)
        {
            governmentCustody.Property(g => g.Receiver).HasMaxLength(MidField).IsRequired();
            governmentCustody.Property(g => g.Statement).HasMaxLength(MidField).IsRequired();

            governmentCustody.HasOne(g => g.CostCenter)
                .WithMany()
                .IsRequired()
                .HasForeignKey(g => g.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentCustody.HasOne(g => g.CreditAccount)
                .WithMany(a => a.GovernmentCreditCustodies)
                .IsRequired(false)
                .HasForeignKey(g => g.CreditAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentCustody.HasOne(g => g.CustodyAccount)
                .WithMany(a => a.GovernmentCustodies)
                .IsRequired()
                .HasForeignKey(g => g.CustodyAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            
            governmentCustody.HasOne(g => g.FakeAccount)
                .WithMany()
                .IsRequired(false)
                .HasForeignKey(g => g.FakeAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentCustody.HasOne(g => g.Entry)
                .WithOne()
                .IsRequired(false)
                .HasForeignKey<GovernmentCustody>(g => g.EntryId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentCustody.HasMany(g => g.GovernmentCustodyDetails)
                .WithOne(g => g.GovernmentCustody)
                .IsRequired()
                .HasForeignKey(g => g.GovernmentCustodyId)
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(governmentCustody);
        }

        public static void ConfigureGovernmentCustodyDetail(EntityTypeBuilder<GovernmentCustodyDetail> governmentCustodyDetail)
        {
            governmentCustodyDetail.Property(g => g.Note).HasMaxLength(MidField);
            governmentCustodyDetail.Property(g => g.Value).HasColumnType(DecimalField);
            governmentCustodyDetail.Property(d => d.BondNumber).HasMaxLength(SmallField);

            governmentCustodyDetail.HasOne(g => g.GovernmentCustody)
                .WithMany(g => g.GovernmentCustodyDetails)
                .IsRequired()
                .HasForeignKey(g => g.GovernmentCustodyId)
                .OnDelete(DeleteBehavior.Cascade);

            governmentCustodyDetail.HasOne(g => g.Authorization)
                .WithMany()
                .IsRequired(false)
                .HasForeignKey(g => g.AuthorizationId)
                .OnDelete(DeleteBehavior.Restrict);

            governmentCustodyDetail.HasOne(g => g.DebtAccount)
                .WithMany(a => a.GovernmentDebtCustodies)
                .IsRequired()
                .HasForeignKey(g => g.DebtAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(governmentCustodyDetail);
        }

        public static void ConfigureAuthorizationTransfer(EntityTypeBuilder<AuthorizationTransfer> authorizationTransfer)
        {
            authorizationTransfer.Property(a => a.Statement).IsRequired().HasMaxLength(MidField);
            authorizationTransfer.Property(a => a.Value).HasColumnType(DecimalField);

            //authorizationTransfer.HasOne(a => a.BaseAuthorization)
            //    .WithMany()
            //    .IsRequired()
            //    .HasForeignKey(a => a.BaseAuthorizationId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //authorizationTransfer.HasOne(a => a.AuthorizationDetailFrom)
            //    .WithMany()
            //    .IsRequired()
            //    .HasForeignKey(a => a.AuthorizationDetailFromId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //authorizationTransfer.HasOne(a => a.AuthorizationDetailTo)
            //    .WithMany()
            //    .IsRequired()
            //    .HasForeignKey(a => a.AuthorizationDetailToId)
            //    .OnDelete(DeleteBehavior.Restrict);

            authorizationTransfer.HasMany(g => g.AuthorizationTransferDetails)
               .WithOne(g => g.AuthorizationTransfer)
               .IsRequired()
               .HasForeignKey(g => g.AuthorizationTransferId)
               .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(authorizationTransfer);
        }
        public static void ConfigureAuthorizationTransferDetail(EntityTypeBuilder<AuthorizationTransferDetail> authorizationTransferDetail)
        {
            //authorizationTransferDetail.Property(a => a.Statement).IsRequired().HasMaxLength(MidField);
            authorizationTransferDetail.Property(a => a.Value).HasColumnType(DecimalField);

            authorizationTransferDetail.HasOne(a => a.BaseAuthorization)
                .WithMany()
                .IsRequired()
                .HasForeignKey(a => a.BaseAuthorizationId)
                .OnDelete(DeleteBehavior.Restrict);

            authorizationTransferDetail.HasOne(a => a.AuthorizationDetailFrom)
                .WithMany()
                .IsRequired()
                .HasForeignKey(a => a.AuthorizationDetailFromId)
                .OnDelete(DeleteBehavior.Restrict);

            authorizationTransferDetail.HasOne(a => a.AuthorizationDetailTo)
                .WithMany()
                .IsRequired()
                .HasForeignKey(a => a.AuthorizationDetailToId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(authorizationTransferDetail);
        }

        public static void ConfigureBillImage(EntityTypeBuilder<GovernmentBillImage> governmentBillImage)
        {
            governmentBillImage.ToTable("GovernmentBillImages");
            governmentBillImage.HasOne(i => i.GovernmentBill)
                .WithMany(i => i.GovernmentBillImages)
                .IsRequired()
                .HasForeignKey(i => i.GovernmentBillId)
                .OnDelete(DeleteBehavior.Cascade);

            governmentBillImage.Property(i => i.Image).IsRequired();
            SharedConfigurations(governmentBillImage);
        }

        public static void ConfigureCustodyImage(EntityTypeBuilder<GovernmentCustodyImage> governmentCustodyImage)
        {
            governmentCustodyImage.ToTable("GovernmentCustodyImages");
            governmentCustodyImage.HasOne(i => i.GovernmentCustody)
                .WithMany(i => i.GovernmentCustodyImages)
                .IsRequired()
                .HasForeignKey(i => i.GovernmentCustodyId)
                .OnDelete(DeleteBehavior.Cascade);

            governmentCustodyImage.Property(i => i.Image).IsRequired();
            SharedConfigurations(governmentCustodyImage);
        }
        public static void ConfigureEntryImage(EntityTypeBuilder<EntryImage> entryImage)
        {
            entryImage.ToTable("EntryImages");
            entryImage.HasOne(i => i.Entry)
                .WithMany(i => i.EntryImages)
                .IsRequired()
                .HasForeignKey(i => i.EntryId)
                .OnDelete(DeleteBehavior.Cascade);

            entryImage.Property(i => i.Image).IsRequired();
            SharedConfigurations(entryImage);
        }
        public static void ConfigureBankReconciliation(EntityTypeBuilder<BankReconciliation> bankReconciliation)
        {
            bankReconciliation.Property(b => b.FirstDurationBalance).HasColumnType(DecimalField);
            bankReconciliation.Property(b => b.LastDurationBalance).HasColumnType(DecimalField);

            bankReconciliation.HasOne(b => b.BankAccount)
                .WithMany()
                .IsRequired()
                .HasForeignKey(b => b.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(bankReconciliation);
        }
        public static void ConfigureBankReconciliationDetail(EntityTypeBuilder<BankReconciliationDetail> bankReconciliationDetail)
        {
            bankReconciliationDetail.Property(d => d.Value)
                .HasColumnType(DecimalField);

            bankReconciliationDetail.HasOne(d => d.BankReconciliation)
                .WithMany(d => d.BankReconciliationDetails)
                .IsRequired()
                .HasForeignKey(d => d.BankReconciliationId)
                .OnDelete(DeleteBehavior.Cascade);

            SharedConfigurations(bankReconciliationDetail);
        }

        public static void ConfigurePastSuspendedBond(EntityTypeBuilder<PastSuspendedBond> pastSuspendedBond)
        {
            pastSuspendedBond.Property(p => p.BondNumber)
                .IsRequired()
                .HasMaxLength(SmallField);

            pastSuspendedBond.Property(p => p.Note)
                .HasMaxLength(MidField);

            pastSuspendedBond.Property(p => p.Value)
                .HasColumnType(DecimalField);

            pastSuspendedBond.HasOne(p => p.BankAccount)
                .WithMany()
                .HasForeignKey(p => p.BankAccountId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(pastSuspendedBond);
        }
        public static void ConfigureCanceledBond(EntityTypeBuilder<CanceledBondes> canceledBond)
        {
            canceledBond.Property(c => c.BondNumber).IsRequired().HasMaxLength(SmallField);

            canceledBond.HasOne(c => c.AccountingManual)
                .WithMany()
                .HasForeignKey(c => c.AccountingManualId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(canceledBond);
        }
        public static void ConfigureCanceledBondTemp(EntityTypeBuilder<CanceledBondesTemp> canceledBondTemp)
        {
            canceledBondTemp.Property(c => c.BondNumber).IsRequired().HasMaxLength(SmallField);

            canceledBondTemp.HasOne(c => c.BankAccount)
                .WithMany()
                .HasForeignKey(c => c.BankAccountId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            canceledBondTemp.HasOne(c => c.ReceiverAccount)
               .WithMany()
               .HasForeignKey(c => c.ReceiverAccountId)
               .OnDelete(DeleteBehavior.Restrict);

            canceledBondTemp.HasOne(g => g.Entry)
                .WithOne()
                .IsRequired(false)
                .HasForeignKey<CanceledBondesTemp>(g => g.EntryId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(canceledBondTemp);
        }
        public static void ConfigureRevenue(EntityTypeBuilder<Revenue> revenue)
        {
            revenue.Property(d => d.Note).HasMaxLength(MidField);
            revenue.Property(e => e.Statement).HasMaxLength(MidField);
            revenue.Property(d => d.Value).ForSqlServerHasColumnType(DecimalField);

            revenue.HasOne(p => p.BankAccount)
               .WithMany()
               .HasForeignKey(p => p.BankAccountId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);

            revenue.HasOne(p => p.CreditAccount)
               .WithMany()
               .IsRequired(false)
               .HasForeignKey(p => p.CreditAccountId)
               .OnDelete(DeleteBehavior.Restrict);

            revenue.HasOne(g => g.CostCenter)
               .WithMany()
               .IsRequired(false)
               .HasForeignKey(g => g.CostCenterId)
               .OnDelete(DeleteBehavior.Restrict);

            revenue.HasOne(g => g.Entry)
                .WithOne()
                .IsRequired(false)
                .HasForeignKey<Revenue>(g => g.EntryId)
                .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(revenue);
        }
        public static void ConfigureExpensesWithoutNotice(EntityTypeBuilder<ExpensesWithoutNotice> expensesWithoutNotice)
        {
            expensesWithoutNotice.Property(d => d.Expenses).ForSqlServerHasColumnType(DecimalField);
            expensesWithoutNotice.Property(e => e.Deposits).ForSqlServerHasColumnType(DecimalField);
            expensesWithoutNotice.Property(d => d.MonthDate);
            expensesWithoutNotice.HasOne(p => p.BankAccount)
               .WithMany()
               .HasForeignKey(p => p.BankAccountId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);
            SharedConfigurations(expensesWithoutNotice);
        }

        public static void ConfigureSaleInvoice(EntityTypeBuilder<SaleInvoice> saleInvoice)

        {
            saleInvoice.HasOne(g => g.CostCenter)
              .WithMany()
              .IsRequired()
              .HasForeignKey(g => g.CostCenterId)
              .OnDelete(DeleteBehavior.Restrict);

               saleInvoice.HasOne(g => g.CreditAccount)
              .WithMany()
              .IsRequired()
              .HasForeignKey(g => g.CreditAccountId)
              .OnDelete(DeleteBehavior.Restrict);

            saleInvoice.HasOne(g => g.DebtAccount)
             .WithMany()
             .IsRequired()
             .HasForeignKey(g => g.DebtAccountId)
             .OnDelete(DeleteBehavior.Restrict);

            saleInvoice.HasOne(g => g.Entry)
               .WithOne()
               .IsRequired(false)
               .HasForeignKey<SaleInvoice>(g => g.EntryId)
               .OnDelete(DeleteBehavior.Restrict);

            SharedConfigurations(saleInvoice);
        }
    }
}