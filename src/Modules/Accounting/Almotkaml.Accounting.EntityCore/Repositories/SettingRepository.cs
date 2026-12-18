using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.EntityCore.Entities;
using Almotkaml.Accounting.Repository;
using Almotkaml.Extensions;
using System;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class SettingRepository : ISettingRepository
    {
        internal SettingRepository(AccountingDbContext context, UnitOfWork unitOfWork)
        {
            Context = context;
        }
        private AccountingDbContext Context { get; }

        public Settings Load()
        {
            var domainSettings = new Settings();

            foreach (var dbSetting in Context.Settings.ToList())
            {
                var type = domainSettings.GetType().GetProperty(dbSetting.Name).PropertyType;

                var value = Convert.ChangeType(dbSetting.Value, type);

                domainSettings.SetValue(dbSetting.Name, value);
            }
            return domainSettings;
        }

        public void Save(Settings settings)
        {
            var dbSettings = Context.Settings.ToList();

            foreach (var domainSettingProperty in settings.GetType().GetProperties())
            {
                var dbSetting = dbSettings.FirstOrDefault(s => s.Name == domainSettingProperty.Name);

                var domainValue = domainSettingProperty.GetValue(settings)?.ToString();

                if (dbSetting != null)
                    dbSetting.Value = domainValue;
                else
                    Context.Settings.Add(new Setting()
                    {
                        Name = domainSettingProperty.Name,
                        Value = domainValue
                    });
            }
        }
    }
}