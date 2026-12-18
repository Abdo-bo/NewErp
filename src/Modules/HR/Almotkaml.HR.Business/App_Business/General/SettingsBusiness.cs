using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using Almotkaml.HR.Resources;
using System.Resources;

namespace Almotkaml.HR.Business.App_Business.General
{
    public class SettingsBusiness : Business, ISettingsBusiness
    {
        public SettingsBusiness(HumanResource humanResource) : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Setting && permission;

        public SettingsModel Get()
        {
            if (!HavePermission())
                return Null<SettingsModel>(RequestState.NoPermission);

            var settings = UnitOfWork.Settings.Load();
           // var settingsRport = UnitOfWork.Settings.LoadReport();
            if (settings == null)
                throw new Exception("failed to load settings !");

            var premiumAllListItem = settings.PremiumAllListItem.ToDeserializedObject<List<PremiumAllListItem>>();
            var settingsReportsModel = new SettingsReportsModel();
            if (premiumAllListItem != null)
            {


                settingsReportsModel = new SettingsReportsModel()
                {
                    CanSubmit = ApplicationUser.Permissions.Setting,
                    StaticOrDynamic = settings.StaticOrDynamic,
                    PremiumCheckBounList = UnitOfWork.Premiums.GetPremiumsBoun().ToCheckList()
                    .Select(l => new PremiumCheckListItem()
                    {
                        Name = l.Name,
                        PremiumId = l.PremiumId,
                        IsSelected = premiumAllListItem.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                    }).ToList(),

                    PremiumCheckDiscountList = UnitOfWork.Premiums.GetPremiumsDiscount().ToCheckList()
                    .Select(l => new PremiumCheckListItem()
                    {
                        Name = l.Name,
                        PremiumId = l.PremiumId,
                        IsSelected = premiumAllListItem.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                    }).ToList(),

                    PremiumCheckISAdvanceList = UnitOfWork.Premiums.GetPremiumsISAdvance().ToCheckList()
                    .Select(l => new PremiumCheckListItem()
                    {
                        Name = l.Name,
                        PremiumId = l.PremiumId,
                        IsSelected = premiumAllListItem.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                    }).ToList(),

                    PremiumReportGrid = premiumAllListItem.ToList(),
                };
            }
            else
            {
                settingsReportsModel = new SettingsReportsModel()
                {
                    CanSubmit = ApplicationUser.Permissions.Setting,
                    PremiumCheckBounList = UnitOfWork.Premiums.GetPremiumsBoun().ToCheckList(),
                    PremiumCheckDiscountList = UnitOfWork.Premiums.GetPremiumsDiscount().ToCheckList(),
                    PremiumCheckISAdvanceList = UnitOfWork.Premiums.GetPremiumsISAdvance().ToCheckList(),
                };
            }
            return new SettingsModel()
            {
                Grouplife = settings.Grouplife,
                Number = settings.Number,
                NumberCheck = settings.NumberCheck,
                TextboxFrom = settings.TextboxFrom,
                TextboxTo = settings.TextboxTo,
                SafeShareAll = settings.SafeShareAll,
                SafeShareReduced = settings.SafeShareReduced,
                CanSubmit = ApplicationUser.Permissions.Setting,
                ChilderPermium = settings.ChilderPermium,
                ExtraWork = settings.ExtraWork,
                SickVacation = settings.SickVacation,
                SickLeave=settings.SickLeave,
                ExtraWorkVacation = settings.ExtraWorkVacation,
                SolidarityFund = settings.SolidarityFund,
                StampTax = settings.StampTax,
                CompanyShareReduced35Year = settings.CompanyShareReduced35Year,
                EmployeeShareWithoutReduced = settings.EmployeeShareWithoutReduced,
                CompanyShareAll = settings.CompanyShareAll,
                ExemptionTaxOne = settings.ExemptionTaxOne,
                CompanyShareReduced = settings.CompanyShareReduced,
                JihadTax = settings.JihadTax,
                EmployeeShareReduced = settings.EmployeeShareReduced,
                EmployeeShareAll = settings.EmployeeShareAll,
                CompanyShareWithoutReduced = settings.CompanyShareWithoutReduced,
                IncomeTaxOne = settings.IncomeTaxOne,
                IncomeTaxTwo = settings.IncomeTaxTwo,
                EmployeeShareReduced35Year = settings.EmployeeShareReduced35Year,
                ExemptionTaxTwo = settings.ExemptionTaxTwo,
                Date = settings.Date.FormatToString(),
                Saturday = settings.Saturday,
                Sunday = settings.Sunday,
                Monday = settings.Monday,
                Thursday = settings.Thursday,
                Wednesday = settings.Wednesday,
                Tuesday = settings.Tuesday,
                Friday = settings.Friday,
                VacationIncludesHolidays=settings.VacationIncludesHolidays,
                Subsistence =settings .Subsistence ,
            };
        }
        public SettingsFormModel GetSettings()
        {
            if (!HavePermission())
                return Null<SettingsFormModel>(RequestState.NoPermission);

            var settings = UnitOfWork.Settings.Load();
            // var settingsRport = UnitOfWork.Settings.LoadReport();
            if (settings == null)
                throw new Exception("failed to load settings !");

            var premiumAllListItem = settings.PremiumAllListItem.ToDeserializedObject<List<PremiumAllListItem>>();
            var premiumAllSalaryFormList = settings.PremiumAllSalaryFormListItem.ToDeserializedObject<List<PremiumAllSalaryFormListItem>>();
            var salaryBillItems=settings.SalaryBillItems.ToDeserializedObject<List<SalaryBillItems>>();
            var generalorSingleList = settings.GeneralorSingleListItems.ToDeserializedObject<List<GeneralorSingleListItems>>();
            //********************************************************************************************************
            var settingsModel = new SettingsModel();
            if (generalorSingleList != null && generalorSingleList.Count() > 0)
            {
                settingsModel.GeneralorSinglePremiumListItem = generalorSingleList.ToList(); //UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && d.IsTemporary == IsTemporary.IsNotTemporary && d.GeneralorSingle == GeneralorSingle.General).ToGSList();

            }
            else
            {
                settingsModel.GeneralorSinglePremiumListItem = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && d.IsTemporary == IsTemporary.IsNotTemporary && d.GeneralorSingle == GeneralorSingle.General).ToGSList2().ToList();
            }

            //********************************************************************************************************
            var settingsReportsModel = new SettingsReportsModel();
            if (premiumAllListItem != null && premiumAllListItem.Count() > 0)
            {
                settingsReportsModel.CanSubmit = ApplicationUser.Permissions.Setting;

                settingsReportsModel.PremiumCheckBounList = UnitOfWork.Premiums.GetPremiumsBoun().ToCheckList()
                    .Select(l => new PremiumCheckListItem()
                    {
                        Name = l.Name,
                        PremiumId = l.PremiumId,
                        IsSelected = premiumAllListItem.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                    }).ToList();

                settingsReportsModel.PremiumCheckDiscountList = UnitOfWork.Premiums.GetPremiumsDiscount().ToCheckList()
                    .Select(l => new PremiumCheckListItem()
                    {
                        Name = l.Name,
                        PremiumId = l.PremiumId,
                        IsSelected = premiumAllListItem.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                    }).ToList();

                settingsReportsModel.PremiumCheckISAdvanceList = UnitOfWork.Premiums.GetPremiumsISAdvance().ToCheckList()
                .Select(l => new PremiumCheckListItem()
                {
                    Name = l.Name,
                    PremiumId = l.PremiumId,
                    IsSelected = premiumAllListItem.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                }).ToList();

                settingsReportsModel.PremiumReportGrid = premiumAllListItem.ToList();
                   
                
            }
            else
            {
                settingsReportsModel.CanSubmit = ApplicationUser.Permissions.Setting;
                settingsReportsModel.PremiumCheckBounList = UnitOfWork.Premiums.GetPremiumsBoun().ToCheckList();
                settingsReportsModel.PremiumCheckDiscountList = UnitOfWork.Premiums.GetPremiumsDiscount().ToCheckList();
                settingsReportsModel.PremiumCheckISAdvanceList = UnitOfWork.Premiums.GetPremiumsISAdvance().ToCheckList();
                   
                
            }
            if (premiumAllSalaryFormList != null && premiumAllSalaryFormList.Count() > 0)
            {
                settingsReportsModel.CanSubmit = ApplicationUser.Permissions.Setting;
                settingsReportsModel.Col = settings.Col;
                settingsReportsModel.Row = settings.Row;
                settingsReportsModel.StaticOrDynamic = settings.StaticOrDynamic;
                settingsReportsModel.LocationList = GetLocationList(settingsReportsModel); //GetLocationList(settings.Col, settings.Row);
                settingsReportsModel.PremiumCheckBounSalaryFormList = UnitOfWork.Premiums.GetPremiumsBoun().ToCheckList()
                  .Select(l => new PremiumCheckListItem()
                  {
                      Name = l.Name,
                      PremiumId = l.PremiumId,
                      Location = premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.Location ?? 0,
                      LocationXY = GetLocationXY(premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.Location??0, settingsReportsModel.Row, settingsReportsModel.Col),//premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.LocationXY ?? "",
                      IsSelected = premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                  }).ToList();

                settingsReportsModel.PremiumCheckDiscountSalaryFormList = UnitOfWork.Premiums.GetPremiumsDiscount().ToCheckList()
                  .Select(l => new PremiumCheckListItem()
                  {
                      Name = l.Name,
                      PremiumId = l.PremiumId,
                      Location = premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.Location ?? 0,
                      LocationXY = GetLocationXY(premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.Location ?? 0, settingsReportsModel.Row, settingsReportsModel.Col),// premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.LocationXY ?? "",
                      IsSelected = premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                  }).ToList();

                settingsReportsModel.PremiumCheckISAdvanceSalaryFormList = UnitOfWork.Premiums.GetPremiumsISAdvance().ToCheckList()
                  .Select(l => new PremiumCheckListItem()
                  {
                      Name = l.Name,
                      PremiumId = l.PremiumId,
                      Location = premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.Location ?? 0,
                      LocationXY = GetLocationXY(premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.Location ?? 0, settingsReportsModel.Row, settingsReportsModel.Col),// premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.LocationXY ?? "",
                      IsSelected = premiumAllSalaryFormList.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.IsSelected ?? false
                  }).ToList();

                settingsReportsModel.SalaryFormReportList = Enum.GetValues(typeof(SalaryFormReportList)).Cast<SalaryFormReportList>().ToList()
                 .Select(l => new SalaryFormReportListItem()
                 {                     
                     ID= l.SalaryForm.GetHashCode(),
                     Name = l.Name,
                     SalaryForm=l.SalaryForm,
                     Location = premiumAllSalaryFormList.FirstOrDefault(m => m.SalaryForm == l.SalaryForm)?.Location ?? 0,
                     LocationXY = GetLocationXY(premiumAllSalaryFormList.FirstOrDefault(m => m.SalaryForm == l.SalaryForm)?.Location ?? 0, settingsReportsModel.Row, settingsReportsModel.Col),//premiumAllSalaryFormList.FirstOrDefault(m => m.SalaryForm == l.SalaryForm)?.LocationXY ?? "",
                     IsSelected = premiumAllSalaryFormList.FirstOrDefault(m => m.SalaryForm == l.SalaryForm)?.IsSelected ?? false
                 }).ToList();

                settingsReportsModel.PremiumReportSalaryFormGrid = premiumAllSalaryFormList.OrderBy(p => p.Location).ToList();
                
            }
            else
            {
               
                var ls = Enum.GetValues(typeof(SalaryFormReportList)).Cast<SalaryFormReportList>().ToList();
                var salaryFormReport = new Collection<SalaryFormReportListItem>();
                foreach (var ls2 in ls)
                {
                   var dto = new SalaryFormReportListItem()
                    {
                        ID = ls2.ID,
                        Name = typeof(SalaryFormReportList).DisplayFieldName(ls2.SalaryForm.ToString()),
                       SalaryForm =ls2.SalaryForm,
                        IsSelected=false,
                    };
                    salaryFormReport.Add(dto);
                }
                settingsReportsModel.CanSubmit = ApplicationUser.Permissions.Setting;
                settingsReportsModel.StaticOrDynamic = settings.StaticOrDynamic;
                settingsReportsModel.LocationList = GetLocationList(settingsReportsModel); //GetLocationList(settings.Col, settings.Row);
                settingsReportsModel.PremiumCheckBounSalaryFormList = UnitOfWork.Premiums.GetPremiumsBoun().ToCheckList();
                settingsReportsModel.PremiumCheckDiscountSalaryFormList = UnitOfWork.Premiums.GetPremiumsDiscount().ToCheckList();
                settingsReportsModel.PremiumCheckISAdvanceSalaryFormList = UnitOfWork.Premiums.GetPremiumsISAdvance().ToCheckList();
                settingsReportsModel.SalaryFormReportList = salaryFormReport.ToList();
            }
            //*********************************************************************
            var settingsAccountingModel = new SettingsAccountingModel();
            settingsAccountingModel.AccountingManualGrid = UnitOfWork.AccountingManuals.GetAccountingManual().ToGrid();
            settingsAccountingModel.CostCenterList = UnitOfWork.Centers.GetCostCenters().CostToList();
            settingsAccountingModel.CanSubmit = ApplicationUser.Permissions.Setting;
            settingsAccountingModel.AccountingManualList = GetAccountingList(settingsAccountingModel);
            settingsAccountingModel.PremiumAccountsGrid = UnitOfWork.Premiums.GetPremiumsWithAccount().PAToGrid();
            settingsAccountingModel.Banks = settings.Banks;
            settingsAccountingModel.CostCenter = settings.CostCenter;
            if (salaryBillItems != null && salaryBillItems.Count() > 0)
            {
                var accountsSettingsList = new List<AccountsSettingsListItem>();
                var accountsListItem = Enum.GetValues(typeof(SalariesItems)).Cast<SalariesItems>().ToListSalaryBill()
                 .Select(l => new AccountsListItem()               
               {
                     ID=l.SalaryBill.GetHashCode(),
                     Name=l.Name,
                     SalaryBill=l.SalaryBill,
                     AccountingManualId = salaryBillItems.FirstOrDefault(m => m.SalaryBill == l.SalaryBill)?.AccountingManualId??0,
                     AccountName = salaryBillItems.FirstOrDefault(m => m.SalaryBill == l.SalaryBill)?.AccountName??"",
                 }).ToList();



                        accountsSettingsList.AddRange(
                       accountsListItem.Select(
                           l => new AccountsSettingsListItem()
                           {
                               ID = l.SalaryBill.GetHashCode(),
                               Name = l.Name,
                               SalaryBill = l.SalaryBill,
                               AccountingManualId =l.AccountingManualId,
                               AccountName = l.AccountName,
                               PremiumId=0,

                           })
                        );
                     accountsSettingsList.AddRange(
                     settingsAccountingModel.PremiumAccountsGrid.Select(
                      l => new AccountsSettingsListItem()
                      {
                          ID = 0,
                          PremiumId =l.PremiumId,                  
                          Name = l.Name,
                          AccountingManualId = l.AccountingManualId,//salaryBillItems.FirstOrDefault(m => m.PremiumId == l.PremiumId)?.AccountingManualId ?? 0,
                          AccountName = settingsAccountingModel.AccountingManualList?.FirstOrDefault(a => a.AccountingManualId == l.AccountingManualId)?.ManualName ?? "",

                      })
                      );
                settingsAccountingModel.AccountsSettingsList = accountsSettingsList.ToList();
            }
            else
            { 
                    var acc = Enum.GetValues(typeof(SalariesItems)).Cast<SalariesItems>().ToList();
                    var accountsList = new Collection<AccountsSettingsListItem>();
                    foreach (var acc2 in acc)
                    {
                        var dto = new AccountsSettingsListItem()
                        {
                            AccountingManualId =acc2.AccountingManualId,
                            AccountName=acc2.ManualName,
                            ID = acc2.ID,
                            Name = typeof(SalariesItems).DisplayFieldName(acc2.SalaryForm.ToString()),
                            SalaryBill = acc2.SalaryForm,
                        };
                        accountsList.Add(dto);
                    }
                foreach (var pr in settingsAccountingModel.PremiumAccountsGrid)
                {
                    var dto = new AccountsSettingsListItem()
                    {
                        PremiumId= pr.PremiumId,
                        ID= 0,
                        AccountingManualId = pr.AccountingManualId,
                        AccountName = settingsAccountingModel.AccountingManualList?.FirstOrDefault(a => a.AccountingManualId == pr.AccountingManualId)?.ManualName ?? "",// pr.ManualName,
                        Name = pr.Name,
                    };
                    accountsList.Add(dto);
                }
                settingsAccountingModel.AccountsSettingsList = accountsList.ToList();



            }
            //*********************************************************************
            return new SettingsFormModel()
            {
                CanSubmit= ApplicationUser.Permissions.Setting,
                SettingsModel =
                {
                Grouplife = settings.Grouplife,
                Number = settings.Number,
                NumberCheck = settings.NumberCheck,
                TextboxFrom = settings.TextboxFrom,
                TextboxTo = settings.TextboxTo,
                SafeShareAll = settings.SafeShareAll,
                SafeShareReduced = settings.SafeShareReduced,
                CanSubmit = ApplicationUser.Permissions.Setting,
                ChilderPermium = settings.ChilderPermium,
                ExtraWork = settings.ExtraWork,
                SickVacation = settings.SickVacation,
                SickLeave=settings.SickLeave,
                ExtraWorkVacation = settings.ExtraWorkVacation,
                SolidarityFund = settings.SolidarityFund,
                StampTax = settings.StampTax,
                CompanyShareReduced35Year = settings.CompanyShareReduced35Year,
                EmployeeShareWithoutReduced = settings.EmployeeShareWithoutReduced,
                CompanyShareAll = settings.CompanyShareAll,
                ExemptionTaxOne = settings.ExemptionTaxOne,
                CompanyShareReduced = settings.CompanyShareReduced,
                JihadTax = settings.JihadTax,
                EmployeeShareReduced = settings.EmployeeShareReduced,
                EmployeeShareAll = settings.EmployeeShareAll,
                CompanyShareWithoutReduced = settings.CompanyShareWithoutReduced,
                IncomeTaxOne = settings.IncomeTaxOne,
                IncomeTaxTwo = settings.IncomeTaxTwo,
                EmployeeShareReduced35Year = settings.EmployeeShareReduced35Year,
                ExemptionTaxTwo = settings.ExemptionTaxTwo,
                Date = settings.Date.FormatToString(),
                Saturday = settings.Saturday,
                Sunday = settings.Sunday,
                Monday = settings.Monday,
                Thursday = settings.Thursday,
                Wednesday = settings.Wednesday,
                Tuesday = settings.Tuesday,
                Friday = settings.Friday,
                VacationIncludesHolidays=settings.VacationIncludesHolidays,
                Subsistence =settings .Subsistence ,
                //GeneralorSinglePremium = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && d.IsTemporary == IsTemporary.IsNotTemporary && d.GeneralorSingle == GeneralorSingle.General).ToGSList(),
                //GeneralorSinglePremiumListItem = generalorSingleList.ToList(),
        },
                SettingsReportsModel = settingsReportsModel,
                SettingsAccountingModel = settingsAccountingModel,
            };
        }       
        public SettingsModel GetAll()
        {
            if (!HavePermission())
                return Null<SettingsModel>(RequestState.NoPermission);

            var settings = UnitOfWork.Settings.Load();
            // var settingsRport = UnitOfWork.Settings.LoadReport();
            if (settings == null)
                throw new Exception("failed to load settings !");

            return new SettingsModel()
            {
                Grouplife = settings.Grouplife,
                Number = settings.Number,
                NumberCheck = settings.NumberCheck,
                TextboxFrom = settings.TextboxFrom,
                TextboxTo = settings.TextboxTo,
                SafeShareAll = settings.SafeShareAll,
                SafeShareReduced = settings.SafeShareReduced,
                CanSubmit = ApplicationUser.Permissions.Setting,
                ChilderPermium = settings.ChilderPermium,
                ExtraWork = settings.ExtraWork,
                SickVacation = settings.SickVacation,
                SickLeave = settings.SickLeave,
                ExtraWorkVacation = settings.ExtraWorkVacation,
                SolidarityFund = settings.SolidarityFund,
                StampTax = settings.StampTax,
                CompanyShareReduced35Year = settings.CompanyShareReduced35Year,
                EmployeeShareWithoutReduced = settings.EmployeeShareWithoutReduced,
                CompanyShareAll = settings.CompanyShareAll,
                ExemptionTaxOne = settings.ExemptionTaxOne,
                CompanyShareReduced = settings.CompanyShareReduced,
                JihadTax = settings.JihadTax,
                EmployeeShareReduced = settings.EmployeeShareReduced,
                EmployeeShareAll = settings.EmployeeShareAll,
                CompanyShareWithoutReduced = settings.CompanyShareWithoutReduced,
                IncomeTaxOne = settings.IncomeTaxOne,
                IncomeTaxTwo = settings.IncomeTaxTwo,
                EmployeeShareReduced35Year = settings.EmployeeShareReduced35Year,
                ExemptionTaxTwo = settings.ExemptionTaxTwo,
                Date = settings.Date.FormatToString(),
                Saturday = settings.Saturday,
                Sunday = settings.Sunday,
                Monday = settings.Monday,
                Thursday = settings.Thursday,
                Wednesday = settings.Wednesday,
                Tuesday = settings.Tuesday,
                Friday = settings.Friday,
                VacationIncludesHolidays = settings.VacationIncludesHolidays,
                Subsistence =settings .Subsistence ,                
            };
        }
        public void Refresh(SettingsModel model)
        {

        }
        public void Prepare(SettingsReportsModel model) 
        {
            //********************************************************************************************
            var domainPremiumAllListItem = new Collection<PremiumAllListItem>();
            foreach (var prem in model.PremiumCheckBounList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    DiscountOrBoun = prem.DiscountOrBoun,
                    IsSelected = prem.IsSelected,

                };
                domainPremiumAllListItem.Add(dto);
            }
            foreach (var prem in model.PremiumCheckDiscountList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    DiscountOrBoun = prem.DiscountOrBoun,
                    IsSelected = prem.IsSelected,
                };
                domainPremiumAllListItem.Add(dto);
            }
            foreach (var prem in model.PremiumCheckISAdvanceList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    ISAdvancePremmium = prem.ISAdvancePremmium,
                    IsSelected = prem.IsSelected,
                };
                domainPremiumAllListItem.Add(dto);
            }
            model.PremiumReportGrid = domainPremiumAllListItem.ToList();
            //****************************************************************************************
            var ls = Enum.GetValues(typeof(SalaryFormReportList)).Cast<SalaryFormReportList>().ToList();
            var salaryFormReport = new Collection<SalaryFormReportListItem>();
            foreach (var ls2 in ls)
            {
                var dto = new SalaryFormReportListItem()
                {
                    ID = ls2.ID,
                    Name = typeof(SalaryFormReportList).DisplayFieldName(ls2.SalaryForm.ToString()),
                    SalaryForm = ls2.SalaryForm,
                    IsSelected = false,
                };
                salaryFormReport.Add(dto);
            }
            model.Col = 0;
            model.Row = 0;
            model.PremiumCheckBounSalaryFormList = UnitOfWork.Premiums.GetPremiumsBoun().ToCheckList();
            model.PremiumCheckDiscountSalaryFormList = UnitOfWork.Premiums.GetPremiumsDiscount().ToCheckList();
            model.PremiumCheckISAdvanceSalaryFormList = UnitOfWork.Premiums.GetPremiumsISAdvance().ToCheckList();
            model.SalaryFormReportList = salaryFormReport.ToList();

        }
        public void Refresh(SettingsReportsModel model)
        {
            var domainPremiumAllListItem = new Collection<PremiumAllListItem>();
            foreach (var prem in model.PremiumCheckBounList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllListItem()
                {
                    PremiumId=prem.PremiumId,
                    Name=prem.Name,
                    Value=prem.Value,
                    DiscountOrBoun=prem.DiscountOrBoun,
                    IsSelected= prem.IsSelected,

                };
                domainPremiumAllListItem.Add(dto);
            }
            foreach (var prem in model.PremiumCheckDiscountList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    DiscountOrBoun = prem.DiscountOrBoun,
                    IsSelected = prem.IsSelected,
                };
                domainPremiumAllListItem.Add(dto);
            }
            foreach (var prem in model.PremiumCheckISAdvanceList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    ISAdvancePremmium = prem.ISAdvancePremmium,
                    IsSelected = prem.IsSelected,
                };
                domainPremiumAllListItem.Add(dto);
            }
            model.PremiumReportGrid = domainPremiumAllListItem.ToList();
            //****************************************************************************************
            model.LocationList = GetLocationList(model);
            var domainPremiumSalaryFormList = new Collection<PremiumAllSalaryFormListItem>();
            foreach (var prem in model.PremiumCheckBounSalaryFormList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllSalaryFormListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    DiscountOrBoun = prem.DiscountOrBoun,
                    IsSelected = prem.IsSelected,
                    Location = prem.Location,
                    LocationXY=prem.LocationXY,
                };
                domainPremiumSalaryFormList.Add(dto);
            }
            foreach (var prem in model.PremiumCheckDiscountSalaryFormList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllSalaryFormListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    DiscountOrBoun = prem.DiscountOrBoun,
                    IsSelected = prem.IsSelected,
                    Location = prem.Location,
                    LocationXY = prem.LocationXY,
                };
                domainPremiumSalaryFormList.Add(dto);
            }
            foreach (var prem in model.PremiumCheckISAdvanceSalaryFormList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllSalaryFormListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    ISAdvancePremmium = prem.ISAdvancePremmium,
                    IsSelected = prem.IsSelected,
                    Location = prem.Location,
                    LocationXY = prem.LocationXY,
                };
                domainPremiumSalaryFormList.Add(dto);
            }
            foreach (var prem in model.SalaryFormReportList.Where(p => p.IsSelected))
            {

                var dto = new PremiumAllSalaryFormListItem()
                {
                    Name = prem.Name,
                    IsSelected = prem.IsSelected,
                    Location =prem.Location,
                    LocationXY = prem.LocationXY,
                    SalaryForm =prem.SalaryForm,
                };
                domainPremiumSalaryFormList.Add(dto);
            }
          
            model.PremiumReportSalaryFormGrid = domainPremiumSalaryFormList.OrderBy(p => p.Location).ToList();
      
        }
        public bool Save(SettingsModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Setting_Update))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var settingsOld = UnitOfWork.Settings.Load();
            var settings = new Settings(settingsOld.Grouplife, model.SickVacation, model.SickLeave, model.ExtraWork, model.ExtraWorkVacation,
                model.SolidarityFund, model.EmployeeShareAll, model.EmployeeShareReduced,
                model.EmployeeShareWithoutReduced, model.EmployeeShareReduced35Year, model.CompanyShareAll,
                model.CompanyShareReduced, model.CompanyShareWithoutReduced, model.CompanyShareReduced35Year
                , model.JihadTax, model.ExemptionTaxOne, model.ExemptionTaxTwo, model.StampTax, model.ChilderPermium
                , model.IncomeTaxOne, model.IncomeTaxTwo, model.Date.ToDateTime(), model.Saturday, model.Sunday, model.Monday
                , model.Thursday, model.Wednesday, model.Tuesday, model.Friday, model.SafeShareAll, model.SafeShareReduced
                , model.TextboxFrom, model.TextboxTo, model.Number
                , model.NumberCheck, model.VacationIncludesHolidays,model .Subsistence ,model.BackUpPath, settingsOld.StaticOrDynamic
                , settingsOld.PremiumAllListItem, settingsOld.PremiumAllSalaryFormListItem, settingsOld.Col, settingsOld.Row
                , settingsOld.Banks, settingsOld.CostCenter,settingsOld.SalaryBillItems);

            UnitOfWork.Settings.Save(settings);

            UnitOfWork.Complete(n => n.Setting_Update ,"قام بالإضافة على الإعدادات ");

            return SuccessEdit();
        }
        public bool SaveReport(SettingsReportsModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Setting_Update))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;


           
            var settingsOld = UnitOfWork.Settings.Load();           

            var settings = new Settings(settingsOld.Grouplife, settingsOld.SickVacation, settingsOld.SickLeave, settingsOld.ExtraWork, settingsOld.ExtraWorkVacation,
                settingsOld.SolidarityFund, settingsOld.EmployeeShareAll, settingsOld.EmployeeShareReduced,
                settingsOld.EmployeeShareWithoutReduced, settingsOld.EmployeeShareReduced35Year, settingsOld.CompanyShareAll,
                settingsOld.CompanyShareReduced, settingsOld.CompanyShareWithoutReduced, settingsOld.CompanyShareReduced35Year
                , settingsOld.JihadTax, settingsOld.ExemptionTaxOne, settingsOld.ExemptionTaxTwo, settingsOld.StampTax, settingsOld.ChilderPermium
                , settingsOld.IncomeTaxOne, settingsOld.IncomeTaxTwo, settingsOld.Date, settingsOld.Saturday, settingsOld.Sunday, settingsOld.Monday
                , settingsOld.Thursday, settingsOld.Wednesday, settingsOld.Tuesday, settingsOld.Friday, settingsOld.SafeShareAll, settingsOld.SafeShareReduced
                , settingsOld.TextboxFrom, settingsOld.TextboxTo, settingsOld.Number
                , settingsOld.NumberCheck, settingsOld.VacationIncludesHolidays,settingsOld .Subsistence, settingsOld.BackUpPath,model.StaticOrDynamic
                , settingsOld.PremiumAllListItem, settingsOld.PremiumAllSalaryFormListItem,model.Col,model.Row
                , settingsOld.Banks, settingsOld.CostCenter, settingsOld.SalaryBillItems);


            //********************************************************************************************
            var domainPremiumAllListItem = new List<PremiumAllListItem>();
                foreach (var prem in model.PremiumReportGrid)
                {

                    var dto = new PremiumAllListItem()
                    {
                        PremiumId = prem.PremiumId,
                        Name = prem.Name,
                        Value = prem.Value,
                        DiscountOrBoun = prem.DiscountOrBoun,
                        ISAdvancePremmium = prem.ISAdvancePremmium,
                        IsSelected = prem.IsSelected,

                    };
                    domainPremiumAllListItem.Add(dto);
                }
                model.PremiumReportGrid = domainPremiumAllListItem.ToList();
                settings.PremiumAllListItem = domainPremiumAllListItem.ToSerializedObject();
            //********************************************************************************************
            var domainPremiumSalaryFormList = new List<PremiumAllSalaryFormListItem>();
            foreach (var prem in model.PremiumReportSalaryFormGrid)
            {

                var dto = new PremiumAllSalaryFormListItem()
                {
                    PremiumId = prem.PremiumId,
                    Name = prem.Name,
                    Value = prem.Value,
                    DiscountOrBoun = prem.DiscountOrBoun,
                    ISAdvancePremmium = prem.ISAdvancePremmium,
                    IsSelected = prem.IsSelected,
                    Location=prem.Location,
                    LocationXY = prem.LocationXY,
                    SalaryForm =prem.SalaryForm,
                };
                domainPremiumSalaryFormList.Add(dto);
            }
            model.PremiumReportSalaryFormGrid = domainPremiumSalaryFormList.OrderBy(p => p.Location).ToList();
            settings.PremiumAllSalaryFormListItem = domainPremiumSalaryFormList.OrderBy(p => p.Location).ToSerializedObject();
            //*****************************************************************************************************


            UnitOfWork.Settings.Save(settings);

            UnitOfWork.Complete(n => n.Setting_Update ,"قام بتحديث الإعدادات ");

            return SuccessEdit();
        }
        public bool SaveAccounting(SettingsAccountingModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Setting_Update))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var settingsOld = UnitOfWork.Settings.Load();
            var settings = new Settings(settingsOld.Grouplife, settingsOld.SickVacation, settingsOld.SickLeave, settingsOld.ExtraWork, settingsOld.ExtraWorkVacation,
                settingsOld.SolidarityFund, settingsOld.EmployeeShareAll, settingsOld.EmployeeShareReduced,
                settingsOld.EmployeeShareWithoutReduced, settingsOld.EmployeeShareReduced35Year, settingsOld.CompanyShareAll,
                settingsOld.CompanyShareReduced, settingsOld.CompanyShareWithoutReduced, settingsOld.CompanyShareReduced35Year
                , settingsOld.JihadTax, settingsOld.ExemptionTaxOne, settingsOld.ExemptionTaxTwo, settingsOld.StampTax, settingsOld.ChilderPermium
                , settingsOld.IncomeTaxOne, settingsOld.IncomeTaxTwo, settingsOld.Date, settingsOld.Saturday, settingsOld.Sunday, settingsOld.Monday
                , settingsOld.Thursday, settingsOld.Wednesday, settingsOld.Tuesday, settingsOld.Friday, settingsOld.SafeShareAll, settingsOld.SafeShareReduced
                , settingsOld.TextboxFrom, settingsOld.TextboxTo, settingsOld.Number
                , settingsOld.NumberCheck, settingsOld.VacationIncludesHolidays, settingsOld.Subsistence, settingsOld.BackUpPath, settingsOld.StaticOrDynamic
                , settingsOld.PremiumAllListItem, settingsOld.PremiumAllSalaryFormListItem, settingsOld.Col, settingsOld.Row
                , model.Banks, model.CostCenter,settingsOld.SalaryBillItems);

            var salaryBillItems = new List<SalaryBillItems>();
            var  accountsListItem = new List<AccountsSettingsListItem>();
            foreach (var acc in model.AccountsSettingsList)
            {

                var dto = new SalaryBillItems()
                {
                    ID=acc.ID,
                    Name=acc.Name,
                   AccountingManualId= acc.AccountingManualId,
                  AccountName= model.AccountingManualList?.FirstOrDefault(a=>a.AccountingManualId==acc.AccountingManualId)?.ManualName??"",
                  SalaryBill=acc.SalaryBill,
                  PremiumId=acc.PremiumId,
                };
                salaryBillItems.Add(dto);
                var dto2 = new AccountsSettingsListItem()
                {
                    ID = acc.ID,
                    Name = acc.Name,
                    AccountingManualId = acc.AccountingManualId,
                    AccountName = model.AccountingManualList?.FirstOrDefault(a => a.AccountingManualId == acc.AccountingManualId)?.ManualName ?? "",
                    SalaryBill = acc.SalaryBill,
                    PremiumId = acc.PremiumId,
                };
                accountsListItem.Add(dto2);
            }
            model.AccountsBillList = salaryBillItems.ToList();
            model.AccountsSettingsList = accountsListItem.ToList();
            settings.SalaryBillItems = salaryBillItems.ToSerializedObject();


            UnitOfWork.Settings.Save(settings);

            UnitOfWork.Complete(n => n.Setting_Update, "قام بالإضافة على الإعدادات ");

            return SuccessEdit();
        }
        public void Refresh(SettingsAccountingModel model)
        {
            model.CostCenterList = UnitOfWork.Centers.GetCostCenters().CostToList();
            model.AccountingManualGrid = UnitOfWork.AccountingManuals.GetAccountingManual().ToGrid();
            model.AccountingManualList = GetAccountingList(model);
            model.PremiumAccountsGrid = UnitOfWork.Premiums.GetAll().PAToGrid();
            //*********************************************************
            var accountsListItem = new Collection<AccountsSettingsListItem>();
            foreach (var acc in model.AccountsSettingsList)
            {

                var dto = new AccountsSettingsListItem()
                {
                    ID=acc.ID,
                    Name=acc.Name,
                    AccountingManualId= acc.AccountingManualId,
                    AccountName=acc.AccountName,
                    SalaryBill=acc.SalaryBill,
                };
                accountsListItem.Add(dto);
            }
            model.AccountsSettingsList = accountsListItem.ToList();
        }
        public void Prepare(SettingsAccountingModel model)
        {
            model.CanSubmit = ApplicationUser.Permissions.Setting;
            model.AccountingManualGrid = UnitOfWork.AccountingManuals.GetAccountingManual().ToGrid();
            model.PremiumAccountsGrid = UnitOfWork.Premiums.GetAll().PAToGrid();
        }
        public IList<LocationListItem> GetLocationList(SettingsReportsModel model)
        {
            var locationList = new List<LocationListItem>();
            int count = 0;
            for (var i = 1; i <= model.Row; i++)
            {
                for (var j = 1; j <= model.Col; j++)
                {
                    string item = j.ToString() + "-" + i.ToString();
                    locationList.Add(new LocationListItem() { Location = ++count, LocationXY = item, Col =model.Col, Row =model.Row });
                }
            }

            return locationList;
        }
        public string GetLocationXY(int loca,int row,int col)
        {
          
            int count = 0;
            string item="";
            for (var i = 1; i <= row; i++)
            {
                for (var j = 1; j <= col; j++)
                {
                    item = j.ToString() + "-" + i.ToString();
                    ++count;
                    if (count==loca) return item;
                }
            }

            return "";
        }
        public IList<AccountingManualListItem> GetAccountingList(SettingsAccountingModel model)
        {
            var accountingList = new List<AccountingManualListItem>();
            var grid = model.AccountingManualGrid.ToList();
            foreach (var a in grid)
            {
                accountingList.Add(new AccountingManualListItem()
                {
                    AccountingManualId = a?.AccountingManualId ?? 0,
                    ManualName = a.ManualName + "--" + a.Number,
                });
            }
            return accountingList;
        }
    }
}