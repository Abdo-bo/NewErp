using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Almotkaml.HR.Resources;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class PromotionsController : BaseController
    {
        //GET: Degree
        public virtual ActionResult Index()
        {
            var model = HumanResource.Promotion.Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        public ActionResult Index(PromotionModel model, string save, string savedModel, FormCollection form)
        {

            var model2 = HumanResource.Promotion.Prepare();
            HumanResource.Promotion.Refresh(model);

            if (model == null)
                return HumanResourceState();

            if (form["printPromotionreport"] != null)
            {              
                    return Report(model2);
            }


            return PartialView(model);

        }

        public virtual ActionResult Edit(int id)
        {
            var model = new PromotionModel();
            HumanResource.Promotion.Refresh( model);

            if (model == null)
                return HumanResourceState();

            SaveModel(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PromotionModel model, string savedModel, FormCollection form)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();
            return AjaxEdit(id, model, form);
        }
        private ActionResult AjaxEdit(int id, PromotionModel model, FormCollection form)
        {

            HumanResource.Promotion.Refresh(model,id);
            if (form["editJobInfoId"] != null)
            {
                //ModelState.Clear();
                //model.EmployeeId = id;
                if (!HumanResource.Promotion.Create (model))
                    return PartialView("_FormEditPromotion", model);
            }
         
            if (form["PromotionJobInfoId"] != null)
            {
                //ModelState.Clear();
                model.EmployeeId = id;
            }


            if (form["printPromotionreport"] != null)
            {
                if (!Request.IsAjaxRequest())
                    return Report(model);
                //if (!HumanResource.AlimonyReport.View(model))
                //return Report(model,"");

                //return PartialView("_IndexPromotion", model);
            }
            
            CallRedirect();

            return PartialView("_FormEditPromotion", model);

            //////////////////////////////////////


        }
        private void LoadModel(PromotionModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<PromotionModel>(savedModel);

            if (loadedModel == null)
                return;

            model.JobList = loadedModel.JobList;
            model.NewJobId = loadedModel.NewJobId;
            model.PromotionGrid  = loadedModel.PromotionGrid;
            model.CanSubmit = loadedModel.CanSubmit;
            model.CanPromotion = loadedModel.CanPromotion;
            model.CanSettlement = loadedModel.CanSettlement;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
        }    
        private PartialViewResult Submit(PromotionModel model, int? editEmployeeId)
        {
            ModelState.Clear();
            model.EmployeeId = editEmployeeId ?? 0;

            //if (!HumanResource.Degree.Submit(model, 2))
            //    return AjaxHumanResourceState("_Form", model);

            model = HumanResource.Promotion.Prepare();

            return PartialView("_Form", model);
        }
        public virtual ActionResult EditPromotion(int id)
        {
            var model = new PromotionModel();
            HumanResource.Promotion.Refresh(model,id);

            if (model == null)
                return HumanResourceState();

            SaveModel(model);

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPromotion(int id, PromotionModel model, string savedModel, FormCollection form)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();
            return AjaxEdit(id, model, form);
        }
        private PartialViewResult AjaxEdit(int id, PromotionModel model, string save, FormCollection form)
        {
            //HumanResource.Promotion.Refresh(id, model);

            if (form["editJobInfoId"] != null)
            {
                //ModelState.Clear();
                model.EmployeeId = id;


                if (!HumanResource.Promotion.Edit( model))
                    return AjaxHumanResourceState("_FormEditPromotion", model);

            }

            if (form["PromotionJobInfoId"] != null)
            {
                //ModelState.Clear();
                model.EmployeeId = id;


                //if (!HumanResource.Degree.Submit(model, 2))
                //    return AjaxHumanResourceState("_JobInfoDegreeModelForm", model);

            }

            return PartialView("_JobInfoDegreeModelForm", model);



        }
        /////////تسوية وضع //////////
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult IndexSettlement(PromotionModel model, string save, string savedModel, FormCollection form)
        {
            LoadModel(model, savedModel);

            HumanResource.Promotion.RefreshSettlement(model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();
            return AjaxIndexSettlement(model, save, form);
        }
        private PartialViewResult AjaxIndexSettlement(PromotionModel model, string save, FormCollection form)
        {


            var editSettlementId = IntValue(form["editSettlementId"]);
            var deleteSettlementId = IntValue(form["deletePromotionId"]);


            // Select
            if (editSettlementId > 0)
                return SelectSettlement(model, editSettlementId);

            // Delete
            if (deleteSettlementId > 0)
                return DeleteSettlement(model, deleteSettlementId);

            // Insert
            if (form["save"] == null) return PartialView("_FormSettlement", model);

            if (!ModelState.IsValid)
                return PartialView("_FormSettlement", model);

            if (model.PromotionId == 0)
            {
                if (!HumanResource.Promotion.CreateSettlement(model))
                    return AjaxHumanResourceState("_FormSettlement", model);
            }

            if (model.PromotionId > 0)
            {
                if (!HumanResource.Promotion.EditSettlement(model))
                    return AjaxHumanResourceState("_FormSettlement", model);
            }

            ModelState.Clear();
            //CallRedirect();
            return PartialView("_FormSettlement", model);
        }
        private PartialViewResult SelectSettlement(PromotionModel model, int editSettlementId)
        {
            ModelState.Clear();
            model.PromotionId = editSettlementId;

            if (!HumanResource.Promotion.SelectSettlement(model))
                return AjaxHumanResourceState("_FormSettlement", model);

            return PartialView("_FormSettlement", model);
        }
        private PartialViewResult DeleteSettlement(PromotionModel model, int deleteAbsenceId)
        {
            ModelState.Clear();
            model.PromotionId = deleteAbsenceId;

            if (!HumanResource.Promotion.DeleteSettlement(model))
                return AjaxHumanResourceState("_FormSettlement", model);

            return PartialView("_FormSettlement", model);
        }

        /////////ترقية إستنائية  ////////////
        private void LoadModel(ExtraordinaryPromotionModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<ExtraordinaryPromotionModel>(savedModel);

            if (loadedModel == null)
                return;

            model.JobList = loadedModel.JobList;
            model.NewJobId = loadedModel.NewJobId;
            model.PromotionGrid = loadedModel.PromotionGrid;
            model.CanSubmit = loadedModel.CanSubmit;
            model.CanPromotion = loadedModel.CanPromotion;
            model.CanSettlement = loadedModel.CanSettlement;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult IndexExtraordinary(ExtraordinaryPromotionModel model, string save, string savedModel, FormCollection form)
        {
            LoadModel(model, savedModel);

            HumanResource.Promotion.RefreshExtraordinary(model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();
            return AjaxIndexExtraordinary(model, save, form);
        }
        private PartialViewResult AjaxIndexExtraordinary(ExtraordinaryPromotionModel model, string save, FormCollection form)
        {


            var editExtraordinaryId = IntValue(form["editExtraordinaryId"]);
            var deleteExtraordinaryId = IntValue(form["deletePromotionId"]);


            // Select
            if (editExtraordinaryId > 0)
                return SelectExtraordinary(model, editExtraordinaryId);

            // Delete
            if (deleteExtraordinaryId > 0)
                return DeleteExtraordinary(model, deleteExtraordinaryId);

            // Insert
            if (form["save"] == null) return PartialView("_FormExtraordinaryPromotion", model);

            if (!ModelState.IsValid)
                return PartialView("_FormExtraordinaryPromotion", model);

            if (model.PromotionId == 0)
            {
                if (!HumanResource.Promotion.CreateExtraordinary(model))
                    return AjaxHumanResourceState("_FormExtraordinaryPromotion", model);
            }

            if (model.PromotionId > 0)
            {
                if (!HumanResource.Promotion.EditExtraordinary(model))
                    return AjaxHumanResourceState("_FormExtraordinaryPromotion", model);
            }

            ModelState.Clear();
            //CallRedirect();
            return PartialView("_FormExtraordinaryPromotion", model);
        }
        private PartialViewResult SelectExtraordinary(ExtraordinaryPromotionModel model, int editSettlementId)
        {
            ModelState.Clear();
            model.PromotionId = editSettlementId;

            if (!HumanResource.Promotion.SelectExtraordinary(model))
                return AjaxHumanResourceState("_FormExtraordinaryPromotion", model);

            return PartialView("_FormExtraordinaryPromotion", model);
        }
        private PartialViewResult DeleteExtraordinary(ExtraordinaryPromotionModel model, int deleteExtraordinaryId)
        {
            ModelState.Clear();
            model.PromotionId = deleteExtraordinaryId;

            if (!HumanResource.Promotion.DeleteExtraordinary(model))
                return AjaxHumanResourceState("FormExtraordinaryPromotion", model);

            return PartialView("_FormExtraordinaryPromotion", model);
        }
        ////////////////  كشف المرشحين للترقية    /////////////// 
        public ActionResult Report(PromotionModel model)
        {

        LocalReport lr = new LocalReport();
        string path = Path.Combine(Server.MapPath("~/Reports"), "EmployeePromotion.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            //if (!HumanResource.CashAllowanceReport.View(model))
            //    return AjaxHumanResourceState("_Form", model);
             model = HumanResource.Promotion.Prepare();
            var datasources = new HashSet<EmployeePromotion>();

            foreach (var row in model.PromotionGrid)
            {
                datasources.Add(new EmployeePromotion()
                {

                    EmployeeName =row.EmployeeName ,
                    DegreeNow =row .Degree ,
                    DateDegreeNow =row .DecisionDate,
                    DueDegree = row.DueDegree,
                    DueDateDegree = row.DueDecisionDate
                });
            }
            //            var _tafkeet = datasources.Sum(e => e.CashAllowanceValue);
           //var SalartMonth = model.Year + " - " + model.Month;
             var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
             var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
             var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
             var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
             var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
             var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم


            ReportDataSource rdc = new ReportDataSource("EmployeePromotion", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            //reportParameters.Add(new ReportParameter("Date", SalartMonth));
            //reportParameters.Add(new ReportParameter("Tafkeet", new Maths.NumberToWord(Math.Round(_tafkeet, 3, MidpointRounding.AwayFromZero)).ConvertToArabic()));
            ////reportParameters.Add(new ReportParameter("Month", model.Year + "-" + model.Month));//
            //reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            //reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            //reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            //reportParameters.Add(new ReportParameter("References", References));// المراجع
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            string mimeType;
             string encoding;
            string filenameextention;
                         string deviceinfo =
             "<DeviceInfo>" +
                "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
            "</DeviceInfo>";
             Warning[] warnings;
            string[] stream;
              byte[] renderedBytes;
           renderedBytes = lr.Render(
                "PDF",
                deviceinfo,
                out mimeType,
                out encoding,
                out filenameextention,
                out stream,
                out warnings);

            return File(renderedBytes, mimeType);
            
        }
    }
}