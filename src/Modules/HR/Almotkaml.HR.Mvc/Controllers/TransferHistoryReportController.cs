using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class TransferHistoryReportController : BaseController
    {
        // GET: TransferHistoryReport
        public ActionResult Index()
        {
            var model = HumanResource.TransferHistoryReport.Prepare();

            if (model == null)
                return HumanResourceState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(TransferHistoryReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);

            HumanResource.TransferHistoryReport.Refresh(model);

            if (!Request.IsAjaxRequest())
                return Report(model, savedModel);
            //return AjaxNotWorking();

            return AjaxIndex(model);
        }

        private PartialViewResult AjaxIndex(TransferHistoryReportModel model)
        {
            //LoadModel(model, savedModel);
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(TransferHistoryReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<TransferHistoryReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.EmployeeGrid = loadedModel.EmployeeGrid;
        }

        public ActionResult Report(TransferHistoryReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "TransferHistoryReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.TransferHistoryReport.View(model))
                return HumanResourceState(model);

            var datasources = new HashSet<TransferHistoryReport>();

            foreach (var row in model.TransferHistoryReportGrid)
            {
                datasources.Add(new TransferHistoryReport()
                {
                    EmployeeName = row.EmployeeName,
                    DepartmentName = row.DepartmentName,
                    DivisionName = row.DivisionName,
                    Date = row.Date,
                    CenterName = row.CenterName,
                    PositionName=row.PositionName,
                    UnitName=row.UnitName,
                });
            }

            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("TransferHistory", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "التنقل الاداري للموظف"));
            reportParameters.Add(new ReportParameter("Department", Department));//القسم
            reportParameters.Add(new ReportParameter("CompanyName", LongName));// اسم الشركة
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية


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
    }
}