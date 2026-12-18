using Almotkaml.Accounting.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Collections.ObjectModel;


namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class CashflowstatementController : BaseController
    {
        // GET: EarnsAndLosses
        public ActionResult Index()
        {
            var model = Accounting.CashflowstatementReport.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }
     

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(CashflowstatementModel model, string toExcel, string save, string savedModel,string addRow)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())

                return AjaxNotWorking();

            return AjaxIndex(model, save, addRow);
        }

        private PartialViewResult AjaxIndex(CashflowstatementModel model, string save, string addRow)
        {
            if (addRow != null)
                return AddRow(model);

            if (save != null)
                return Save(model);

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            //if (!Accounting.CashflowstatementReport.View(model))
            //    return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        public ActionResult Print(int id)
        {
            var model = Accounting.CashflowstatementReport.Find(id);


            return Report(model.CashflowstatementReportModel);

        }

        private PartialViewResult Save(CashflowstatementModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.CashflowstatementReport.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.CashflowstatementId);
            ModelState.Clear();
            return PartialView("_Form", model);
        }

        public ActionResult Report(CashflowstatementReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CashflowstatementReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.CashflowstatementReport.View(model))
                return AjaxAccountingState("_Form", model);
            var datasources = new Collection<CashflowstatementReports>();
            foreach (var row in model.Grid)
            {
                datasources.Add(new CashflowstatementReports()
                {
                    Field4 = row.Field4,
                    Field3 = row.Field3,
                    Field2 = row.Field2,
                    Field1 = row.Field1,
                    Date = row.Date
                });
            }

            bool param1 = false;
            bool param2 = false;
            bool param3 = false;
            bool param4 = false;
            string Date = DateTime.Now.ToString();

            foreach (var i in model.Grid)
            {
                if (i.Field1 != null)
                    param1 = true;

                if (i.Field2 != null)
                    param2 = true;

                if (i.Field3 != null)
                    param3 = true;

                if (i.Field4 != null)
                    param4 = true;
              
            }
            ReportDataSource rdc = new ReportDataSource("EstimatedBudget", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Titel", model.Title));
            reportParameters.Add(new ReportParameter("ReportParameter1", param1.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter2", param2.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter3", param3.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter4", param4.ToString()));
            reportParameters.Add(new ReportParameter("date", Date));
           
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

        private PartialViewResult AddRow(CashflowstatementModel model)
        {
            ModelState.Clear();

            if (!Accounting.CashflowstatementReport.AddRow(model))

                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        private void LoadModel(CashflowstatementModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<CashflowstatementModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CostCenterList = loadedModel.CostCenterList;
            model.DateTo = loadedModel.DateTo;
            model.CashflowstatementGrid = loadedModel.CashflowstatementGrid;
            model.AccountingLevelCheckList = loadedModel.AccountingLevelCheckList
                .Select(l => new AccountingLevelCheckListItem()
                {
                    Name = l.Name,
                    AccountingLevelId = l.AccountingLevelId,
                    IsSelected = model.AccountingLevelCheckList.FirstOrDefault(m => m.AccountingLevelId == l.AccountingLevelId)?.IsSelected ?? false
                })
                .ToList();
        }
    }
}