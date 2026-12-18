using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.General
{
    public sealed class SettingsBusiness : Business, ISettingsBusiness
    {
        internal SettingsBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Setting && permission;

        public SettingsModel Get()
        {
            if (!HavePermission())
                return Null<SettingsModel>(RequestState.NoPermission);

            var settings = UnitOfWork.Settings.Load();

            if (settings == null)
                throw new Exception("failed to load settings !");

            return new SettingsModel()
            {
                CanSubmit = ApplicationUser.Permissions.Setting_Update,
                AccountingManualGrid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                Treasuries = settings.Treasuries,
                Banks = settings.Banks,
                EarnsAndLosses = settings.EarnsAndLosses,
                Expenses = settings.Expenses,
                PastYearsEarnsAndLosses = settings.PastYearsEarnsAndLosses,
                Revenues = settings.Revenues,
                Assets = settings.Assets,
                Liabilities = settings.Liabilities,
                GovernmentShapeBill = settings.GovernmentShapeBill,
                SingleAnalyticalLevel = settings.SingleAnalyticalLevel,
                Custodies = settings.Custodies,
                BillTaxRate = settings.BillTaxRate,
                TaxAccount = settings.TaxAccount,
                StampTax =settings.StampTax,
                StampTaxAccount = settings.StampTaxAccount,
            };
        }

        public bool Save(SettingsModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Setting_Update))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (model.EarnsAndLosses > 0 &&
                    !UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.EarnsAndLosses, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.PastYearsEarnsAndLosses, Messages.EarnsLossesAnalytical);

            if (model.PastYearsEarnsAndLosses > 0 &&
                    !UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.PastYearsEarnsAndLosses, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.PastYearsEarnsAndLosses, Messages.PastEarnsLossesAnalytical);

            var settings = new Settings()
            {
                Treasuries = model.Treasuries,
                Banks = model.Banks,
                PastYearsEarnsAndLosses = model.PastYearsEarnsAndLosses,
                EarnsAndLosses = model.EarnsAndLosses,
                Expenses = model.Expenses,
                Revenues = model.Revenues,
                Assets = model.Assets,
                Liabilities = model.Liabilities,
                GovernmentShapeBill = model.GovernmentShapeBill,
                SingleAnalyticalLevel = model.SingleAnalyticalLevel,
                Custodies = model.Custodies,
                TaxAccount = model.TaxAccount,
                BillTaxRate = model.BillTaxRate,
                StampTax = model.StampTax,
                StampTaxAccount = model.StampTaxAccount,
            };

            UnitOfWork.Settings.Save(settings);

            UnitOfWork.Complete(n => n.Setting_Update);

            return SuccessEdit();
        }
    }
}