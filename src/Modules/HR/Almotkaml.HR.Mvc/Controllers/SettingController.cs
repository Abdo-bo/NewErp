using Almotkaml.HR.Models;
using System.Linq;
using System.Resources;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class SettingController : BaseController
    {
        // GET: Settings
        public ActionResult Index()
        {
            var model = HumanResource.Setting.GetSettings();

            if (model == null)
                return HumanResourceState();
           
            SaveModel(model);
           
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult IndexSetting(SettingsModel model, string save, string savedModel)
        {
            if (model.TextboxFrom != "" && model.TextboxFrom != null && model.NumberCheck != "" && model.NumberCheck != null)
            {
                ModelState.Clear();
                if (ModelState.IsValid)
                {
                    if (model.Number == 0)
                    {
                        model.Number = 1;
                    }
                    var sum = int.Parse(model.TextboxFrom) + (int.Parse(model.NumberCheck) * model.Number);
                    model.TextboxTo = sum.ToString();
                }
            }
           
            LoadModel(model, savedModel);
            //HumanResource.Setting.Refresh(model.SettingsReportsModel);
            //LoadModel(model.SettingsReportsModel, savedModel);
            //model.SettingsReportsModel = model.SettingsReportsModel;

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndexSetting(model, save);
        }

        private PartialViewResult AjaxIndexSetting(SettingsModel model, string save)
        {
            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_FormSettings", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_FormSettings", model);


            if (!HumanResource.Setting.Save(model))
                return AjaxHumanResourceState("_FormSettings", model);

            CallRedirect();

            return PartialView("_FormSettings", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult IndexReport(SettingsReportsModel model, string save, string savedModel, FormCollection form)
        {
            if (form["buildReport"] != null)
            {
                if (model.Row > 3 || model.Col > 12)
                {
                    CallRedirect();
                    return AjaxHumanResourceState("_FormReports", model);
                    //return PartialView("_FormReports", model);
                }

                
            }
            if (form["rebuildReport"] != null)
            {
                LoadModel(model, savedModel);
                HumanResource.Setting.Prepare(model);
                if (!HumanResource.Setting.SaveReport(model))
                    return AjaxHumanResourceState("_FormReports", model);

                CallRedirect();
                return PartialView("_FormReports", model);
            }
            var model2 = HumanResource.Setting.GetAll();            
          
            LoadModel(model, savedModel);
            HumanResource.Setting.Refresh(model);
            //model2.SettingsReportsModel = model;


            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndexReport(model, save);
        }

        private PartialViewResult AjaxIndexReport(SettingsReportsModel model, string save)
        {
            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_FormReports", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_FormReports", model);

            model.IsSaveReport = true;
            if (!HumanResource.Setting.SaveReport(model))
                return AjaxHumanResourceState("_FormReports", model);

            //if (!HumanResource.Setting.SaveReport(model))
            //    return AjaxHumanResourceState("_FormReports", model);

            CallRedirect();

            return PartialView("_FormReports", model);
        }

        private void LoadModel(SettingsModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SettingsModel>(savedModel);
            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;

        }
        private void LoadModel(SettingsReportsModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SettingsReportsModel>(savedModel);
            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.PremiumCheckBounList = loadedModel.PremiumCheckBounList
            .Select(x => new PremiumCheckListItem()
            {
                Name = x.Name,
                PremiumId = x.PremiumId,
                DiscountOrBoun=DiscountOrBoun.Boun,
                ISAdvancePremmium=ISAdvancePremmium.ISNotAdvance,
                IsSelected = model.PremiumCheckBounList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.IsSelected ?? false
            }).ToList();
            model.PremiumCheckDiscountList = loadedModel.PremiumCheckDiscountList
            .Select(x => new PremiumCheckListItem()
            {
                Name = x.Name,
                PremiumId = x.PremiumId,
                DiscountOrBoun = DiscountOrBoun.Discount,
                ISAdvancePremmium = ISAdvancePremmium.ISNotAdvance,
                IsSelected = model.PremiumCheckDiscountList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.IsSelected ?? false
            }).ToList();
            model.PremiumCheckISAdvanceList = loadedModel.PremiumCheckISAdvanceList
            .Select(x => new PremiumCheckListItem()
            {
                Name = x.Name,
                PremiumId = x.PremiumId,
                ISAdvancePremmium = ISAdvancePremmium.ISAdvance,
                IsSelected = model.PremiumCheckISAdvanceList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.IsSelected ?? false
            }).ToList();
            //**********************************************************
            model.LocationList = loadedModel.LocationList;
            model.PremiumCheckBounSalaryFormList = loadedModel.PremiumCheckBounSalaryFormList
            .Select(x => new PremiumCheckListItem()
            {
                Name = x.Name,
                PremiumId = x.PremiumId,
                DiscountOrBoun = DiscountOrBoun.Boun,
                ISAdvancePremmium = ISAdvancePremmium.ISNotAdvance,
                Location = model.PremiumCheckBounSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.Location==null?x.Location??0: model.PremiumCheckBounSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.Location??0,
                LocationXY= model.LocationList.Where(m=>m.Location == model.PremiumCheckBounSalaryFormList.FirstOrDefault(m1 => m1.PremiumId == x.PremiumId)?.Location).FirstOrDefault()?.LocationXY ?? "" ,
                IsSelected = model.PremiumCheckBounSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.IsSelected ?? false
            }).ToList();
            model.PremiumCheckDiscountSalaryFormList = loadedModel.PremiumCheckDiscountSalaryFormList
            .Select(x => new PremiumCheckListItem()
            {
                Name = x.Name,
                PremiumId = x.PremiumId,
                DiscountOrBoun = DiscountOrBoun.Discount,
                ISAdvancePremmium = ISAdvancePremmium.ISNotAdvance,
                Location = model.PremiumCheckDiscountSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.Location==null?x.Location??0 : model.PremiumCheckDiscountSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.Location ?? 0,
                LocationXY = model.LocationList.Where(m => m.Location == model.PremiumCheckDiscountSalaryFormList.FirstOrDefault(m1 => m1.PremiumId == x.PremiumId)?.Location).FirstOrDefault()?.LocationXY ?? "",
                IsSelected = model.PremiumCheckDiscountSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.IsSelected ?? false
            }).ToList();
            model.PremiumCheckISAdvanceSalaryFormList = loadedModel.PremiumCheckISAdvanceSalaryFormList
            .Select(x => new PremiumCheckListItem()
            {
                Name = x.Name,
                PremiumId = x.PremiumId,
                ISAdvancePremmium = ISAdvancePremmium.ISAdvance,
                Location = model.PremiumCheckISAdvanceSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.Location== null ? x.Location ?? 0 : model.PremiumCheckISAdvanceSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.Location ?? 0 ,
                LocationXY = model.LocationList.Where(m => m.Location == model.PremiumCheckISAdvanceSalaryFormList.FirstOrDefault(m1 => m1.PremiumId == x.PremiumId)?.Location).FirstOrDefault()?.LocationXY ?? "",
                IsSelected = model.PremiumCheckISAdvanceSalaryFormList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.IsSelected ?? false
            }).ToList();
            model.SalaryFormReportList = loadedModel.SalaryFormReportList
           .Select(x => new SalaryFormReportListItem()
           {
               ID=x.ID,
               Name = x.Name,
               SalaryForm=x.SalaryForm,
               Location = model.SalaryFormReportList.FirstOrDefault(m => m.ID == x.ID)?.Location==null?x.Location ?? 0: model.SalaryFormReportList.FirstOrDefault(m => m.ID == x.ID)?.Location??0,
               LocationXY = model.LocationList.Where(m => m.Location == model.SalaryFormReportList.FirstOrDefault(m1 => m1.ID == x.ID)?.Location).FirstOrDefault()?.LocationXY ?? "",
               IsSelected = model.SalaryFormReportList.FirstOrDefault(m => m.ID == x.ID)?.IsSelected ?? false
           }).ToList();
          
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult IndexAccounting(SettingsAccountingModel model, string save, string savedModel, FormCollection form)
        {


            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();
            return AjaxIndexAccounting(model, save);
        }

        private PartialViewResult AjaxIndexAccounting(SettingsAccountingModel model, string save)
        {
            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_FormAccounting", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_FormAccounting", model);


            if (!HumanResource.Setting.SaveAccounting(model))
                return AjaxHumanResourceState("_FormAccounting", model);


            CallRedirect();

            return PartialView("_FormAccounting", model);
        }
        private void LoadModel(SettingsAccountingModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SettingsAccountingModel>(savedModel);
            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.AccountingManualGrid = loadedModel.AccountingManualGrid;
            model.CostCenterList = loadedModel.CostCenterList;
            model.AccountingManualList = loadedModel.AccountingManualList;
            model.PremiumAccountsGrid = loadedModel.PremiumAccountsGrid;

            model.AccountsSettingsList = loadedModel.AccountsSettingsList
                        .Select(x => new AccountsSettingsListItem()
                        {
                           ID = x.ID,
                           Name = x.Name,
                           SalaryBill = x.SalaryBill,

                            AccountingManualId = (x.ID==0 && x.PremiumId!=0) ? (model.AccountsSettingsList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.AccountingManualId == null
                           ? x.AccountingManualId ?? 0
                           : model.AccountsSettingsList.FirstOrDefault(m => m.PremiumId == x.PremiumId)?.AccountingManualId ?? 0)
                            : (model.AccountsSettingsList.FirstOrDefault(m => m.ID == x.ID)?.AccountingManualId == null 
                           ? x.AccountingManualId ?? 0 
                           : model.AccountsSettingsList.FirstOrDefault(m => m.ID == x.ID)?.AccountingManualId ?? 0),

                            AccountName = (x.ID == 0 && x.PremiumId != 0) 
                            ? (model.AccountingManualList.Where(m => m.AccountingManualId == model.AccountsSettingsList.FirstOrDefault(m1 => m1.PremiumId == x.PremiumId)?.AccountingManualId).FirstOrDefault()?.ManualName ?? "")
                            : (model.AccountingManualList.Where(m => m.AccountingManualId == model.AccountsSettingsList.FirstOrDefault(m1 => m1.ID == x.ID)?.AccountingManualId).FirstOrDefault()?.ManualName ?? ""),
                           PremiumId=x.PremiumId,
                        }).ToList();
        }
    }
}