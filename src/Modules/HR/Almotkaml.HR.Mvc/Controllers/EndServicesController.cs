using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class EndServicesController : BaseController
    {
        // GET: EndServices
        public ActionResult Index(FormCollection form)
        {
            var model = HumanResource.EndServices.Index();

            if (model == null)
                return HumanResourceState();

            var EndServicesId = LongValue(form["endServicesId"]);
            if (EndServicesId > 0 && !HumanResource.EndServices.GetLastSalariesReport(model, Convert.ToInt32(EndServicesId), model.DateFrom, model.DateTo))
                return AjaxHumanResourceState("_Index", model);



            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EndServicesIndexModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);

            model.EndServicesId = IntValue(form["endServicesId"]); 

            //if (!Request.IsAjaxRequest())
            //    return LastSalariesReport(model);

            //var EndServicesId = LongValue(form["endServicesId"]);
            //if (EndServicesId > 0 && !HumanResource.EndServices.GetLastSalariesReport(model, Convert.ToInt32(EndServicesId), model.DateFrom, model.DateTo))
            //    return AjaxHumanResourceState("_Index", model);

            return AjaxIndex(model, form);
            //return AjaxNotWorking();
        }

        private PartialViewResult AjaxIndex(EndServicesIndexModel model, FormCollection form)
        {
            var EndServicesId = LongValue(form["endServicesId"]);
            if (EndServicesId > 0 && !HumanResource.EndServices.GetLastSalariesReport(model, Convert.ToInt32(EndServicesId), model.DateFrom, model.DateTo))
                return AjaxHumanResourceState("_Index", model);

            //model = HumanResource.EndServices .Index();
            return PartialView("_IndexForm", model);
        }

        // GET: EndServices/Create
        public ActionResult Create()
        {
            var model = HumanResource.EndServices.Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);

            return View(model);
        }

        // POST: EndServices/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EndServicesFormModel model, string save, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxCreate(model, save);
        }

        public PartialViewResult AjaxCreate(EndServicesFormModel model, string save)
        {
            HumanResource.EndServices.Refresh(model);

            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.EndServices.Create(model))
                return AjaxHumanResourceState("_Form", model);

            CallRedirect();

            return PartialView("_Form", model);
        }

        // GET: EndServices/Edit/5
        public ActionResult Edit(int id)
        {
            var model = HumanResource.EndServices.Find(id);

            if (model == null)
                return HumanResourceState();

            SaveModel(model);

            return View(model);
        }

        // POST: EndServices/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, EndServicesFormModel model, string save, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxEdit(id, model, save);
        }

        private PartialViewResult AjaxEdit(int id, EndServicesFormModel model, string save)
        {
            HumanResource.EndServices.Refresh(model);

            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.EndServices.Edit(id, model))
                return AjaxHumanResourceState("_Form", model);

            CallRedirect();

            return PartialView("_Form", model);
        }

        // GET: EndServices/Delete/5
        public ActionResult Delete(int id)
        {
            var model = HumanResource.EndServices.Find(id);

            if (model == null)
                return HumanResourceState();

            return View(model);
        }

        // POST: EndServices/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = HumanResource.EndServices.Find(id);
            if (!HumanResource.EndServices.Delete(id, model))
                return HumanResourceState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private void LoadModel(EndServicesFormModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<EndServicesFormModel>(savedModel);
            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.EmployeeGrid = loadedModel.EmployeeGrid;


        }

        private void LoadModel(EndServicesIndexModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<EndServicesIndexModel>(savedModel);
            if (loadedModel == null)
                return;

            //model.CanSubmit = loadedModel.CanSubmit;
            //model.EmployeeGrid = loadedModel.EmployeeGrid;


        }
        //public ActionResult SalaryEndServicesReport(EndServicesIndexModel model, FormCollection form, int? endServicesId, DateTime dateFrom, DateTime dateTo, string savedModel)
        //{

        //    model.EndServicesId = endServicesId ?? 0;
        //    model.DateFrom = dateFrom;
        //    model.DateTo = dateTo;
        //    return LastSalariesReport(model);
        //}
        [HttpPost]
        public JsonResult SalaryEndServices(EndServicesIndexModel model, int? endServicesId, DateTime dateFrom, DateTime dateTo)
        {
            model.EndServicesId = endServicesId ?? 0;
            model.DateFrom = dateFrom;
            model.DateTo = dateTo;
            return Json(new { success = true, responseText = " Sucessfully." }, JsonRequestBehavior.AllowGet);
        }
        //public ActionResult LastSalariesReport(EndServicesIndexModel model)//, int id,DateTime dataf, DateTime datat)
        //{

            //LocalReport lr = new LocalReport();
            //string path = Path.Combine(Server.MapPath("~/Reports"), "LastSalaries.rdlc");
            //if (System.IO.File.Exists(path))
            //{
            //    lr.ReportPath = path;
            //}
            //else
            //{
            //    return RedirectToAction(nameof(Index));
            //}
            //var dataFrom = model.DateFrom;
            //var datato = model.DateTo;
            ////var d = HumanResource.Vacation.VacationReport(model, id);
            //if (!HumanResource.EndServices.GetLastSalariesReport(model, model.EndServicesId ?? 0, dataFrom, datato))
            //    return AjaxHumanResourceState("_Form", model);

            //var datasources = new HashSet<LastSalariesReport >();

            //var LastSalariesReport1 = model.LastSalariesReport;
            //foreach (var row in LastSalariesReport1)
            //{
            //    datasources.Add(new LastSalariesReport ()
            //    {

            //        EmployeeName = row.EmployeeName,
            //        MonthDate = row.MonthDate.ToString("yyyy-MM"),
            //        BasicSalary = row.BasicSalary,
            //        ExtraWork = row.ExtraWork,
            //        Reward = row.Reward,
            //        TotalSalary = row.TotalSalary,

            //        CenterName = row.CenterName,

            //    });
            //}

            //ReportDataSource rdc = new ReportDataSource("LastSalaries", datasources);
            //ReportParameterCollection reportParameters = new ReportParameterCollection();

            //lr.SetParameters(reportParameters);
            //lr.DataSources.Add(rdc);
            //string mimeType;
            //string encoding;
            //string filenameextention;
            //string deviceinfo =
            //    "<DeviceInfo>" +
            //    "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
            //    "</DeviceInfo>";
            //Warning[] warnings;
            //string[] stream;
            //byte[] renderedBytes;
            //renderedBytes = lr.Render(
            //    "PDF",
            //    deviceinfo,
            //    out mimeType,
            //    out encoding,
            //    out filenameextention,
            //    out stream,
            //    out warnings);

            //return File(renderedBytes, mimeType);
        //}
        //public ActionResult EmployeeEndServicesReport(EndServicesIndexModel model, FormCollection form, int? endServicesId, DateTime dateFrom, DateTime dateTo)
        //{
        //    //LoadModel(model, form["savedModel"]);

        //    model.EndServicesId = endServicesId ?? 0;
        //    //return LastSalariesReport(model);
        //}
    }
}