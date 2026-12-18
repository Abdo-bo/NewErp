using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Extensions;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class CostCentersAccountStatementController : BaseController
    {
        // GET: CostCenterAccountStatemen
        public ActionResult Index()
        {
            var model = Accounting.AccountStatementReport.CostCenters();
            if (model == null)
                return AccountingState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AccountStatementReportModel model, string search, string toExcel, string savedModel)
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
        private PartialViewResult AjaxIndex(AccountStatementReportModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.AccountStatementReport.CostCenters(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(AccountStatementReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AccountStatementReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
            model.CostCenterGrid = loadedModel.CostCenterGrid;
        }

        public ActionResult DetailReport(AccountStatementReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CostCenterReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.AccountStatementReport.CostCenters(model))
                return AjaxAccountingState("_Form", model);

            var datasources = new HashSet<AccountStatementReport>();

            foreach (var row in model.Grid)
            {

                datasources.Add(new AccountStatementReport()
                {
                    BondNumber = row.BondNumber,
                    Date = row.Date,
                    Description = row.Statement,
                    Number = row.Number,
                    AuthorizationNumber = row.AuthorizationNumber,
                    CostCenterName = row.CostCenterName,
                    DocumentNumber = row.DocumentNumber,
                    Notes = row.Notes,
                    Credit = row.TotalCredit,
                    Debt = row.TotalDebt,
                    AccountingManualName = row.AccountingManualName,
                    AccountingManualNumber = row.AccountingManualNumber,
                    Balance = row.Balance,
                    BalanceTransfer = row.BalanceTransfer
                });
            }

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("CostCenterReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1", " تقرير مراكز التكلفة"),
                new ReportParameter("ReportParameter2",
                    "من التاريخ : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " +
                    dateTo.ToString("dd-MM-yyyy")),
                new ReportParameter("ReportParameter3", model.CostCenterName),
                new ReportParameter("ReportParameter4", datasources.FirstOrDefault()?.CostCenterName)
            };
            //reportParameters.Add(new ReportParameter("ReportParameter5",datasources.FirstOrDefault()?.BalanceTransfer.ToString()));
            //reportParameters.Add(new ReportParameter("ReportParameter6",datasources.LastOrDefault()?.Balance.ToString()));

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

        private void ToExcel(AccountStatementReportModel model)
        {
            var dataTable = new DataTable("almotkaml");
            dataTable.Columns.Add("رقم الحركة", typeof(string));
            dataTable.Columns.Add("التاريخ", typeof(string));
            dataTable.Columns.Add("مدين", typeof(string));
            dataTable.Columns.Add("دائن", typeof(string));
            dataTable.Columns.Add("الرصيد", typeof(string));
            dataTable.Columns.Add("البيان", typeof(string));
            dataTable.Columns.Add("رقم المستند", typeof(string));

            Accounting.AccountStatementReport.Entries(model);

            decimal sumDebt = 0;
            decimal sumCredit = 0;
            decimal sumBalance = 0;
            foreach (var row in model.Grid)
            {
                sumDebt += row.TotalDebt;
                sumCredit += row.TotalCredit;
                sumBalance += row.Balance;

                dataTable.Rows.Add(
                    row.Number,
                    row.Date,
                    row.TotalDebtLyd(),
                    row.TotalCreditLyd(),
                    row.BalanceLyd(),
                    row.Statement,
                    row.DocumentNumber);
            }

            dataTable.Rows.Add();
            dataTable.Rows.Add("", "", sumDebt.ToLyd(), sumCredit.ToLyd(), sumBalance.ToLyd(), "", "");
            dataTable.Rows.Add();
            dataTable.Rows.Add("مركز التكلفة", "من تاريخ", "إلى تاريخ");
            dataTable.Rows.Add(model.CostCenterName, model.DateFrom, model.DateTo);

            Response.WriteExcelWithNpoi(dataTable, "تقرير_مراكز_التكلفة", "xlsx");
        }

    }
}