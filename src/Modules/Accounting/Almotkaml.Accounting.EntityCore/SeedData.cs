using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.EntityCore.Entities;
using Almotkaml.Accounting.EntityCore.Resources;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore
{
    internal static class SeedData
    {
        private static AccountingDbContext Context { get; set; }

        public static void Load(AccountingDbContext context)
        {
            Context = context;
            SeedUserWithGroups();
            SeedLevels();
            SeedCompanyInfo();
            SeedYears();

            Context.SaveChanges();
        }

        private static void SeedUserWithGroups()
        {
            if (Context.Users.Any())
                return;

            var stringPermission = new Permission().ToSerializedObject().Replace("false", "true");

            var fullPermission = stringPermission.ToDeserializedObject<Permission>();

            var userGroup = ObjectCreator.Create<UserGroup>(typeof(UserGroup));
            userGroup.SetValue(g => g.Name, "Administrator");
            userGroup.SetValue(g => g.Permissions, fullPermission);

            var stringNotifications = new Notify().ToSerializedObject().Replace("false", "true");

            var fullNotifications = stringNotifications.ToDeserializedObject<Notify>();

            var user = ObjectCreator.Create<User>(typeof(User));
            user.SetValue(g => g.UserGroup, userGroup);
            user.SetValue(g => g.Notify, fullNotifications);
            user.SetValue(g => g.Password, "!QA2ws3ed");
            user.SetValue(g => g.Title, "Almotkaml");
            user.SetValue(g => g.UserName, "Admin");

            Context.Users.Add(user);
        }

        private static void SeedLevels()
        {
            if (Context.AccountingLevels.Any())
                return;

            var level = ObjectCreator.Create<AccountingLevel>(typeof(AccountingLevel));
            level.SetValue(l => l.Name, "باب");
            level.SetValue(l => l.Digits, (short)2);

            var level2 = ObjectCreator.Create<AccountingLevel>(typeof(AccountingLevel));
            level2.SetValue(l => l.Name, "بند");
            level2.SetValue(l => l.Digits, (short)4);

            var level3 = ObjectCreator.Create<AccountingLevel>(typeof(AccountingLevel));
            level3.SetValue(l => l.Name, "بند فرعي");
            level3.SetValue(l => l.Digits, (short)7);

            Context.AccountingLevels.Add(level);
            Context.AccountingLevels.Add(level2);
            Context.AccountingLevels.Add(level3);
        }

        private static void SeedCompanyInfo()
        {
            if (Context.Info.Any())
                return;

            Context.Info.Add(new Info()
            {
                Name = nameof(CompanyInfo.LongName),
                Value = Messages.DefaultLongName
            });

            Context.Info.Add(new Info()
            {
                Name = nameof(CompanyInfo.ShortName),
                Value = Messages.DefaultShortName
            });
        }

        private static void SeedYears()
        {
            if (Context.FiscalYears.Any())
                return;

            var fiscalYears = new HashSet<FiscalYear>();

            foreach (var result in Context.Entries.GroupBy(e => e.Date.Year).Select(e => e.Key))
                if (fiscalYears.All(f => f.Year != result))
                    fiscalYears.Add(new FiscalYear(result));

            foreach (var result in Context.BillBonds.GroupBy(e => e.Date.Year).Select(e => e.Key))
                if (fiscalYears.All(f => f.Year != result))
                    fiscalYears.Add(new FiscalYear(result));

            foreach (var result in Context.BillCashes.GroupBy(e => e.Date.Year).Select(e => e.Key))
                if (fiscalYears.All(f => f.Year != result))
                    fiscalYears.Add(new FiscalYear(result));

            foreach (var result in Context.ReceiptBonds.GroupBy(e => e.Date.Year).Select(e => e.Key))
                if (fiscalYears.All(f => f.Year != result))
                    fiscalYears.Add(new FiscalYear(result));

            foreach (var result in Context.ReceiptCashes.GroupBy(e => e.Date.Year).Select(e => e.Key))
                if (fiscalYears.All(f => f.Year != result))
                    fiscalYears.Add(new FiscalYear(result));

            foreach (var result in Context.Custodies.GroupBy(e => e.Date.Year).Select(e => e.Key))
                if (fiscalYears.All(f => f.Year != result))
                    fiscalYears.Add(new FiscalYear(result));

            foreach (var result in Context.AccountingManuals.GroupBy(e => e.Year).Select(e => e.Key))
                if (fiscalYears.All(f => f.Year != result))
                    fiscalYears.Add(new FiscalYear(result));

            if (!fiscalYears.Any())
                fiscalYears.Add(new FiscalYear(DateTime.Now.Year));

            Context.FiscalYears.AddRange(fiscalYears);
        }
    }
}
