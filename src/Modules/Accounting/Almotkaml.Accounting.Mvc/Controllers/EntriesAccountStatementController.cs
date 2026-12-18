using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Extensions;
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
    public class EntriesAccountStatementController : BaseController
    {
        // GET: EntryStatement
        public ActionResult Index()
        {
            var model = Accounting.AccountStatementReport.Entries();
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

            if (!Accounting.AccountStatementReport.Entries(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(AccountStatementReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AccountStatementReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
            model.ManualForm.Grid = loadedModel.ManualForm.Grid;
        }

        public ActionResult DetailReport(AccountStatementReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EntriesAccountStatement.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.AccountStatementReport.Entries(model))
                return AjaxAccountingState("_Form", model);

            var datasources = new HashSet<AccountStatementReport>();

            foreach (var row in model.Grid)
            {

                datasources.Add(new AccountStatementReport()
                {
                    BondNumber = row.BondNumber,
                    Date = row.Date,
                    Description = row.Statement.Ellipsis(),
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
                    BalanceTransfer = row.BalanceTransfer,
                });
            }

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("EntriesAccountStatement", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", " كشف حركة الحساب"));
            reportParameters.Add(new ReportParameter("ReportParameter2", "من التاريخ : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " + dateTo.ToString("dd-MM-yyyy")));
            reportParameters.Add(new ReportParameter("ReportParameter3", model.ManualForm.AccountingManualName));
            reportParameters.Add(new ReportParameter("ReportParameter4", model.ManualForm.AccountingManualNumber));
            reportParameters.Add(new ReportParameter("ReportParameter5", datasources.FirstOrDefault()?.BalanceTransfer.ToString(CultureInfo.InvariantCulture)));
            reportParameters.Add(new ReportParameter("ReportParameter6", datasources.LastOrDefault()?.Balance.ToString(CultureInfo.InvariantCulture)));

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
            dataTable.Columns.Add("مركز التكلفة", typeof(string));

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
                    row.Date.ToDateTime().Month + "-" + row.Number,
                    row.Date,
                    row.TotalDebtLyd(),
                    row.TotalCreditLyd(),
                    row.BalanceLyd(),
                    row.Statement,
                    row.DocumentNumber,
                    row.CostCenterName);
            }

            dataTable.Rows.Add();
            dataTable.Rows.Add("", "", sumDebt.ToLyd(), sumCredit.ToLyd(), sumBalance.ToLyd(), "", "", "");
            dataTable.Rows.Add();
            dataTable.Rows.Add("اسم الحساب", "من تاريخ", "إلى تاريخ");
            dataTable.Rows.Add(model.ManualForm.AccountingManualName, model.DateFrom, model.DateTo);

            Response.WriteExcelWithNpoi(dataTable, "كشف_حركة_حساب", "xlsx");
        }
    }
}