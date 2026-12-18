using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class AuthorizationsAccountStatementController : BaseController
    {
        // GET: AccountStatement
        public ActionResult Index()
        {
            var model = Accounting.AccountStatementReport.Authorizations();
            if (model == null)
                return AccountingState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AuthorizationReportModel model, string search, string toExcel, string savedModel)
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
        private PartialViewResult AjaxIndex(AuthorizationReportModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.AccountStatementReport.Authorizations(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(AuthorizationReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AuthorizationReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }

        public ActionResult DetailReport(AuthorizationReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AuthorizationReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.AccountStatementReport.Authorizations(model))
                return AjaxAccountingState("_Form", model);

            var datasources = new HashSet<AuthorizationReport>();

            foreach (var row in model.Grid)
            {

                datasources.Add(new AuthorizationReport()
                {
                    BondNumber = row.BondNumber,
                    Date = row.Date,
                    Statement = row.Statement,
                    Number = row.Number,
                    AuthorizationNumber = model.AuthorizationNumber,
                    CostCenterName = row.CostCenterName,
                    DocumentNumber = row.DocumentNumber,
                    Notes = row.Notes,
                    Credit = row.TotalCredit,
                    Debt = row.TotalDebt,
                    AccountingManualName = row.AccountingManualName,
                    AccountingManualNumber = row.AccountingManualNumber,
                    Balance = row.Balance,
                    BalanceTransfer = row.BalanceTransfer,
                    Value = row.Value,
                    ExchangeRate = row.ExchangeRate,
                });
            }

            var dateFrom = Convert.ToDateTime(model.DateFrom);
            var dateTo = Convert.ToDateTime(model.DateTo);
            var rdc = new ReportDataSource("AuthorizationReport", datasources);
            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1", " كشف حساب اللإعتماد"),
                new ReportParameter("ReportParameter2",
                    "من التاريخ : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " +
                    dateTo.ToString("dd-MM-yyyy")),
                new ReportParameter("ReportParameter3", model.AuthorizationNumber),
                new ReportParameter("ReportParameter4",
                    datasources.FirstOrDefault()?.BalanceTransfer.ToString(CultureInfo.InvariantCulture)),
                new ReportParameter("ReportParameter5",
                    datasources.LastOrDefault()?.Balance.ToString(CultureInfo.InvariantCulture))
            };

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

        private void ToExcel(AuthorizationReportModel model)
        {
            var dataTable = new DataTable("almotkaml");
            dataTable.Columns.Add("رقم الحركة", typeof(string));
            dataTable.Columns.Add("التاريخ", typeof(string));
            dataTable.Columns.Add("القيمة", typeof(string));
            dataTable.Columns.Add("سعر الصرف", typeof(string));
            dataTable.Columns.Add("مدين", typeof(string));
            dataTable.Columns.Add("دائن", typeof(string));
            dataTable.Columns.Add("البيان", typeof(string));
            dataTable.Columns.Add("رقم الصك", typeof(string));
            dataTable.Columns.Add("رقم المستند", typeof(string));
            dataTable.Columns.Add("مركز التكلفة", typeof(string));

            Accounting.AccountStatementReport.Authorizations(model);

            foreach (var row in model.Grid)
                dataTable.Rows.Add(
                    row.Number,
                    row.Date,
                    row.ValueLyd(),
                    row.ExchangeRateLyd(),
                    row.TotalDebtLyd(),
                    row.TotalCreditLyd(),
                    row.Statement,
                    row.BondNumber,
                    row.DocumentNumber,
                    row.CostCenterName);

            dataTable.Rows.Add();
            dataTable.Rows.Add("رقم التفويض", "من تاريخ", "إلى تاريخ");
            dataTable.Rows.Add(model.AuthorizationNumber, model.DateFrom, model.DateTo);

            Response.WriteExcelWithNpoi(dataTable, "كشف_حساب_تفويض", "xlsx");
        }
    }
}