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
    [Migration("20170401094114_AddEntryDetails")]
    partial class AddEntryDetails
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

                    b.Property<decimal>("Balance");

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

                    b.HasKey("AccountingManualId");

                    b.HasIndex("AccountingLevelId");

                    b.HasIndex("ParentId");

                    b.ToTable("AccountingManuals");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Activity", b =>
                {
                    b.Property<long>("ActivityId")
                        .ValueGeneratedOnAdd();

                    b.Property<int?>("AccountingManualId");

                    b.Property<int?>("CostCenterId");

                    b.Property<DateTime>("DateTime");

                    b.Property<long?>("EntryId");

                    b.Property<int>("FiredBy_UserId");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<int?>("UserGroupId");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("ActivityId");

                    b.HasIndex("AccountingManualId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("EntryId");

                    b.HasIndex("FiredBy_UserId");

                    b.HasIndex("UserGroupId");

                    b.ToTable("Activities");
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

                    b.HasKey("CostCenterId");

                    b.ToTable("CostCenters");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Entry", b =>
                {
                    b.Property<long>("EntryId")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("Date");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(1000);

                    b.Property<bool>("IsDeported");

                    b.Property<int>("Number");

                    b.Property<int>("Type");

                    b.HasKey("EntryId");

                    b.ToTable("Entries");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EntryDetail", b =>
                {
                    b.Property<long>("EntryDetailId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AccountingManualId");

                    b.Property<int?>("CostCenterId");

                    b.Property<string>("CostCenterName")
                        .HasMaxLength(128);

                    b.Property<decimal>("Credit");

                    b.Property<decimal>("Debt");

                    b.Property<string>("DocumentNumber")
                        .IsRequired()
                        .HasMaxLength(128);

                    b.Property<long>("EntryId");

                    b.Property<string>("Notes")
                        .HasMaxLength(1000);

                    b.HasKey("EntryDetailId");

                    b.HasIndex("AccountingManualId");

                    b.HasIndex("CostCenterId");

                    b.HasIndex("EntryId");

                    b.ToTable("EntryDetails");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Notification", b =>
                {
                    b.Property<long>("NotificationId")
                        .ValueGeneratedOnAdd();

                    b.Property<long>("ActivityId");

                    b.Property<bool>("IsRead");

                    b.Property<int>("Receiver_UserId");

                    b.Property<int>("_CreatedBy");

                    b.Property<DateTime>("_DateCreated");

                    b.Property<DateTime>("_DateModified");

                    b.Property<int>("_ModifiedBy");

                    b.HasKey("NotificationId");

                    b.HasIndex("ActivityId");

                    b.HasIndex("Receiver_UserId");

                    b.ToTable("Notifications");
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

            modelBuilder.Entity("Almotkaml.Accounting.EntityCore.Setting", b =>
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
                        .WithMany()
                        .HasForeignKey("ParentId");
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.Activity", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual")
                        .WithMany("Activities")
                        .HasForeignKey("AccountingManualId")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter")
                        .WithMany("Activities")
                        .HasForeignKey("CostCenterId")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.HasOne("Almotkaml.Accounting.Domain.Entry")
                        .WithMany("Activities")
                        .HasForeignKey("EntryId")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.HasOne("Almotkaml.Accounting.Domain.User", "FiredBy_User")
                        .WithMany("Activities")
                        .HasForeignKey("FiredBy_UserId");

                    b.HasOne("Almotkaml.Accounting.Domain.UserGroup")
                        .WithMany("Activities")
                        .HasForeignKey("UserGroupId")
                        .OnDelete(DeleteBehavior.SetNull);
                });

            modelBuilder.Entity("Almotkaml.Accounting.Domain.EntryDetail", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.AccountingManual", "AccountingManual")
                        .WithMany()
                        .HasForeignKey("AccountingManualId");

                    b.HasOne("Almotkaml.Accounting.Domain.CostCenter", "CostCenter")
                        .WithMany("EntryDetails")
                        .HasForeignKey("CostCenterId");

                    b.HasOne("Almotkaml.Accounting.Domain.Entry", "Entry")
                        .WithMany("EntryDetails")
                        .HasForeignKey("EntryId")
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

            modelBuilder.Entity("Almotkaml.Accounting.Domain.User", b =>
                {
                    b.HasOne("Almotkaml.Accounting.Domain.UserGroup", "UserGroup")
                        .WithMany("Users")
                        .HasForeignKey("UserGroupId");
                });
        }
    }
}
