using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Extensions;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class GovernmentAuthorizationsAccountStatementController : BaseController
    {
        // GET: AccountStatement
        public ActionResult Index()
        {
            var model = Accounting.AccountStatementReport.GovernmentAuthorizations();
            if (model == null)
                return AccountingState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(GovernmentAuthorizationReportModel model, string search, string toExcel, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!string.IsNullOrWhiteSpace(toExcel))
            {
                ToExcel(model);
                return null;
            }

            if (!Request.IsAjaxRequest())
                return DetailReport(model);

            return AjaxIndex(model, search);
        }
        private PartialViewResult AjaxIndex(GovernmentAuthorizationReportModel model, string search)
        {
            Accounting.AccountStatementReport.Refresh(model);

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!Accounting.AccountStatementReport.GovernmentAuthorizations(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(GovernmentAuthorizationReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<GovernmentAuthorizationReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.ManualForm.SingleAnalyticalLevel = loadedModel.ManualForm.SingleAnalyticalLevel;
            model.ManualForm.Grid = loadedModel.ManualForm.Grid;
            model.ReportGrid = loadedModel.ReportGrid;
            model.AuthorizationList = loadedModel.AuthorizationList;
            model.BaseAccountsList = loadedModel.BaseAccountsList;
        }

        public ActionResult DetailReport(GovernmentAuthorizationReportModel model)
        {
            var lr = new LocalReport();
            var path = Path.Combine(Server.MapPath("~/Reports"), "GovernmentAuthorizationReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.AccountStatementReport.GovernmentAuthorizations(model))
                return AjaxAccountingState("_Form", model);

            var datasources = new HashSet<GovernmentAuthorizationReport>();

            foreach (var row in model.ReportGrid)
            {

                datasources.Add(new GovernmentAuthorizationReport()
                {
                    Date = row.Date,
                    Statement = row.Statement,
                    DocumentNumber = row.DocumentNumber,
                    Balance = row.Balance,
                    Value = row.Value,
                    AuthorizationNumber = row.AuthorizationNumber,
                    OtherAuthorizationNumber = row.OtherAuthorizationNumber,
                    OtherAccountName = row.OtherAccountName,
                    AccountNumber = row.AccountNumber,
                    AccountName = row.AccountName,
                    OtherAccountNumber = row.OtherAccountNumber
                });
            }

            var rdc = new ReportDataSource("AuthorizationReport", datasources);
            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1", " كشف حساب التفويضات"),
                new ReportParameter("ReportParameter2", $"من التاريخ : {model.DateFrom} حتى التاريخ : {model.DateTo}"),
            };

            if (model.SingleAccountAuthorizationRequested)
            {
                reportParameters
                    .Add(new ReportParameter("ReportParameter3", $"الرصيد المنقول : {model.FirstBalance.ToLyd()}"));

                reportParameters
                    .Add(new ReportParameter("TotalValue", model.ReportGrid.Sum(r => r.Value).ToLyd()));

                reportParameters
                    .Add(new ReportParameter("TotalValue", model.ReportGrid.LastOrDefault()?.Balance.ToLyd()));

            }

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

        private void ToExcel(GovernmentAuthorizationReportModel model)
        {
            var dataTable = new DataTable("almotkaml");

            var otherAccountExisted = model.ReportGrid
                .Any(r => !string.IsNullOrWhiteSpace(r.OtherAccountName));

            dataTable.Columns.Add("رقم الحركة", typeof(string));
            dataTable.Columns.Add("التاريخ", typeof(string));
            dataTable.Columns.Add("رقم التفويض", typeof(string));
            dataTable.Columns.Add("البند", typeof(string));
            dataTable.Columns.Add("البيان", typeof(string));
            dataTable.Columns.Add("القيمة", typeof(string));
            dataTable.Columns.Add("الرصيد", typeof(string));
            if (otherAccountExisted)
            {
                dataTable.Columns.Add("نقل تفويض", typeof(string));
                dataTable.Columns.Add("نقل بند", typeof(string));
            }

            Accounting.AccountStatementReport.GovernmentAuthorizations(model);

            decimal totalValue = 0;
            decimal lastBalance = 0;

            foreach (var row in model.ReportGrid)
            {
                string otherAuthorization = null;
                string otherAccountName = null;
                if (row.IsFirstPart && !string.IsNullOrWhiteSpace(row.OtherAccountName))
                {
                    otherAuthorization = $"نقل إلى التفويض : {row.OtherAuthorizationNumber}";
                    otherAccountName = $"نقل إلى البند : {row.OtherAccountName}";
                }
                else if (!string.IsNullOrWhiteSpace(row.OtherAccountName))
                {
                    otherAuthorization = $"نقل من التفويض : {row.OtherAuthorizationNumber}";
                    otherAccountName = $"نقل من البند : {row.OtherAccountName}";
                }
                totalValue += row.Value;
                lastBalance = row.Balance;

                var paramObjects = new List<object>
                {
                    row.DocumentNumber,
                    row.Date,
                    row.AuthorizationNumber,
                    row.AccountName,
                    row.Statement,
                    row.Value.ToLyd(),
                    row.Balance.ToLyd()
                };

                if (otherAccountExisted)
                {
                    paramObjects.Add(otherAuthorization);
                    paramObjects.Add(otherAccountName);
                }

                dataTable.Rows.Add(paramObjects.ToArray());
            }

            dataTable.Rows.Add();
            dataTable.Rows.Add("", "", "", "", "", totalValue, lastBalance);
            dataTable.Rows.Add();
            dataTable.Rows.Add("رقم التفويض", "اسم الحساب", "من تاريخ", "إلى تاريخ");
            dataTable.Rows.Add(model.AuthorizationList
                .FirstOrDefault(a => a.AuthorizationId == model.AuthorizationId)
                ?.AuthorizationNumber
                , model.ManualForm.AccountingManualName, model.DateFrom, model.DateTo);

            Response.WriteExcelWithNpoi(dataTable, "كشف_حساب_التفويض", "xlsx");
        }

    }
}