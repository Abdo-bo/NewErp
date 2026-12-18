using Almotkaml.HR.Domain.AccountingDomain;
using Almotkaml.HR.EntityCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Almotkaml.Accounting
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
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (_connectionString == null)
            {
                optionsBuilder.UseSqlServer("Server=.; Database=AlmotkamlAccountingOptics; Integrated security=false;User ID = sa; Password = !QA2ws3ed");
                return;
            }
            optionsBuilder.UseSqlServer(_connectionString);
        }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    ModelCreating(modelBuilder);
        //}

        protected virtual void ModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<CostCenter>();
            modelBuilder.Ignore<AccountingManual>();
            modelBuilder.Ignore<GovernmentBill>();
            modelBuilder.Ignore<GovernmentBillDetail>();
        }

        #region Tables
        public DbSet<AccountingManual> AccountingManuals { get; set; }
        public DbSet<GovernmentBill> GovernmentBills { get; set; }
        public DbSet<GovernmentBillDetail> GovernmentBillDetail { get; set; }
        public DbSet<CostCenter> CostCenters { get; set; }
        public DbSet<GovernmentCustody> GovernmentCustodies { get; set; }
        #endregion

        public override int SaveChanges()
        {
            ChangeTracker.DetectChanges();

   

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

            // Deleted Entries

            return base.SaveChanges();
        }

    }
}