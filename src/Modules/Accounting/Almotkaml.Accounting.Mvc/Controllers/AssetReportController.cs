

using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Accounting.Reports;
using Almotkaml.Extensions;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class AssetReportController : BaseController
    {
        // GET: AssetReport
        public ActionResult Index()
        {
            var model = Accounting.AssetReport.Index();

            return model == null
                ? AccountingState()
                : View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AssetReportModel model, string search, string createEntry, string savedModel, string toExcel)
        {
            LoadModel(savedModel, model);
            if (!string.IsNullOrWhiteSpace(toExcel))
            {
                ToExcel(model);
                return null;
            }
            if (!Request.IsAjaxRequest())
                return DetailReport(model, savedModel);

            return AjaxEdit(model, search, createEntry);
        }

        private PartialViewResult AjaxEdit(AssetReportModel model, string search, string createEntry)
        {
            if (search != null)
            {
                if (!ModelState.IsValid)
                    return PartialView("_Form", model);

                if (!Accounting.AssetReport.Search(model))
                    return AjaxAccountingState("_Form", model);
            }

            if (createEntry != null)
            {
                if (!ModelState.IsValid)
                    return PartialView("_Form", model);

                if (!Accounting.AssetReport.CreateEntry(model))
                    return AjaxAccountingState("_Form", model);

                TempData["Id"] = model.DepreciationEntryId;
            }

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        public ActionResult DetailReport(AssetReportModel model, string savedModel)
        {
            LoadModel(savedModel, model);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "DepreciationSchedule.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.AssetReport.Search(model))
                return AccountingState(model);

            var datasources = new HashSet<AssetReport>();

            foreach (var row in model.Grid)
            {
                foreach (var item in row.Grid)
                {
                    var newRow = new AssetReport();

                    datasources.Add(new AssetReport()
                    {
                        AssetName = item.ShortDescription,
                        PurchaseDate = item.PurchaseDate,
                        DepreciationRate = item.DepreciationRate,
                        cost = item.Cost,
                        PastTotalDepreciationValue = item.PastTotalDepreciationValue,
                        DepreciationValue = item.DepreciationValue,
                        TotalDepreciationValue = item.TotalDepreciationValue,
                        TotalRemaining = item.TotalRemaining,
                    });

                    datasources.Add(newRow);
                }
            }

            var LongName = Accounting.StartUp.CompanyInfo.LongName;
            //var date = model.Date();
            ReportDataSource rdc = new ReportDataSource("AssetDataset", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("CompanyName", LongName));
            reportParameters.Add(new ReportParameter("Title", "كشف استهلاك الأصول الثابتة في : " + model.Date() + ""));
            reportParameters.Add(new ReportParameter("Date", model.Date()));


            lr.DataSources.Add(rdc);
            lr.SetParameters(reportParameters);
            string mimeType;
            string encoding;
            string filenameextention;
            string deviceinfo =
                "<DeviceInfo>" +
                "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                "</DeviceInfo>";
            Warning[] warnings;
            string[] stream;
            var renderedBytes = lr.Render(
                "PDF",
                deviceinfo,
                out mimeType,
                out encoding,
                out filenameextention,
                out stream,
                out warnings);

            return File(renderedBytes, mimeType);
        }

        private void LoadModel(string savedModel, AssetReportModel model)
        {
            var loadedModel = LoadSavedModel<AssetReportModel>(savedModel);

            if (loadedModel == null)
                return;


            model.Grid = loadedModel.Grid;
            model.AssetGroupList = loadedModel.AssetGroupList;
            model.CanCreateEntry = loadedModel.CanCreateEntry;
            model.Year = loadedModel.Year;
        }
        private void ToExcel(AssetReportModel model)
        {
            var _date = model.Date();
            var dataTable = new DataTable("almotkaml");
            dataTable.Columns.Add("ر م", typeof(string));
            dataTable.Columns.Add("اسم الصنف", typeof(string));
            dataTable.Columns.Add("تاريخ الشراء", typeof(string));
            dataTable.Columns.Add("معدل الاستهلاك", typeof(string));
            dataTable.Columns.Add("التكلفة", typeof(string));
            dataTable.Columns.Add("مجمع الاستهلاك 01/ 01", typeof(string));
            dataTable.Columns.Add("قسط الاستهلاك " + _date, typeof(string));
            dataTable.Columns.Add("مجمع الاستهلاك " + _date, typeof(string));
            dataTable.Columns.Add("القيمة الدفترية " + "", typeof(string));

            Accounting.AssetReport.Search(model);
            var i = 0;
            foreach (var row in model.Grid)
            {
                foreach (var item in row.Grid)
                {
                    dataTable.Rows.Add(
                        i += 1,
                        item.ShortDescription,
                        item.PurchaseDate,
                        item.DepreciationRate,
                        item.Cost.ToLyd(),
                        item.PastTotalDepreciationValue.ToLyd(),
                        item.DepreciationValue,
                        item.TotalDepreciationValue.ToLyd(),
                        item.TotalRemaining.ToLyd()
                       );
                }
            }

            dataTable.Rows.Add();
            dataTable.Rows.Add("كشف استهلاك الأصول الثابتة في");
            dataTable.Rows.Add(_date);

            Response.WriteExcelWithNpoi(dataTable, " استهلاك الأصول الثابتة ", "xlsx");
        }
    }
}