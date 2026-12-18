using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.EntityCore.Entities;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class SettingRepository : ISettingRepository
    {
        internal SettingRepository(HrDbContext context)
        {
            Context = context;
        }
        private HrDbContext Context { get; }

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
        public PremiumAllListItem LoadReport()
        {
            var settingReport = Context.Settings.Select(p => EF.Property<string>(p,
                    ("PremiumAllListItem")).ToDeserializedObject<PremiumAllListItem>())?
              .ToList();

            if (settingReport == null)
                return null;

            var domainReportSettings = new PremiumAllListItem();

            foreach (var dbSetting in settingReport)
            {
                var type = domainReportSettings.GetType().GetProperty(dbSetting.Name).PropertyType;

                var value = Convert.ChangeType(dbSetting.Value, type);

                domainReportSettings.SetValue(dbSetting.Name, value);
            }
            return domainReportSettings;
        }

        public void Save(Settings settings)
        {
            var dbSettings = Context.Settings.ToList();

            foreach (var domainSettingProperty in settings.GetType().GetProperties())
            {
                var dbSetting = dbSettings.FirstOrDefault(s => s.Name == domainSettingProperty.Name);

                var domainValue = domainSettingProperty.GetValue(settings)?.ToString();

                //if (domainSettingProperty.Name == "PremiumAllListItem")
                //    domainValue = domainSettingProperty.GetValue(settings)?.ToSerializedObject();

                //if (dbSetting?.Name == "PremiumAllListItem")
                //    dbSetting.Value = domainValue;

                if (dbSetting != null)
                    dbSetting.Value = domainValue;
                else
                {
                    //if (domainSettingProperty.Name == "PremiumAllListItem")
                    //    domainValue = domainValue.ToSerializedObject();
                    Context.Settings.Add(new Setting()
                    {
                        Name = domainSettingProperty.Name,
                         Value = domainValue
                    });
                }
            }
        }
        public void SaveReport(PremiumAllListItem settingsReport)
        {
            var settingReport =  Context.Settings.Select(p => EF.Property<string>(p,
                      ("PremiumAllListItem")).ToDeserializedObject<PremiumAllListItem>())
               .ToList();
            
          
             foreach (var domainSettingProperty in settingsReport.GetType().GetProperties())
            {
                var dbSetting = settingReport.FirstOrDefault(s => s.Name == domainSettingProperty.Name);

                var domainValue = domainSettingProperty.GetValue(settingsReport)?.ToString();

                //if (dbSetting != null)
                //    dbSetting.Value = domainValue;
                //else
                //    Context.Settings.Add(new PremiumAllListItem()
                //    {
                //        Name = domainSettingProperty.Name,
                //        Value = domainValue
                //    });
            }
        }
    }
}