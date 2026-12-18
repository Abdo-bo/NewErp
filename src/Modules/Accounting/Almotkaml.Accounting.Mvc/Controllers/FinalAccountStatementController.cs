using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Accounting.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class FinalAccountStatementController : BaseController
    {
        // GET: TrialBalance
        public ActionResult Index()
        {
            var model = Accounting.FinalAccountStatementReport.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(FinalAccountReportModel model, string toExcel, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!string.IsNullOrWhiteSpace(toExcel))
            {
                ToExcel(model);
                return null;
            }

            if (!Request.IsAjaxRequest())
                return DetailReport(model, savedModel);
            //return AjaxNotWorking();

            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(FinalAccountReportModel model, string search)
        {
            //Accounting.FinalAccountStatementReport.Refresh(model);
            //LoadModel(model, savedModel);
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.FinalAccountStatementReport.View(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(FinalAccountReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<FinalAccountReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.FinalAccountGrid = loadedModel.FinalAccountGrid;
            model.BaseAccounts = loadedModel.BaseAccounts;
            model.BankAccountList = loadedModel.BankAccountList;
        }

        public ActionResult DetailReport(FinalAccountReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "FinalAccountReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.FinalAccountStatementReport.View(model))
                return AccountingState(model);

            var datasources = new HashSet<FinalAccountReport>();

            var LongName = Accounting.StartUp.CompanyInfo.LongName;
            var DivisonInGovernment = Accounting.StartUp.CompanyInfo.DivisonInGovernment;

            foreach (var row in model.FinalAccountGrid)
            {
                    datasources.Add(new FinalAccountReport()
                    {
                        Number = row.Number,
                        AccountName = row.AccountName,
                        DebtBalance = row.DebtBalance,
                        CridtBalance = row.CridtBalance,
                        BaseAccount = row.BaseAccount,
                        BaseAccountId= row.BaseAccountId,
            });
            }
            

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);

            ReportDataSource rdc = new ReportDataSource("FinalAccountDataset", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("DateFrom",dateFrom.ToString("yyyy-MM-dd")),
                new ReportParameter("DateTo",  dateTo.ToString("yyyy-MM-dd")),
                new ReportParameter("AccountManual", model.BankAccount),
                new ReportParameter("ParentAccount",model.BaseAccount),
                new ReportParameter("BankAccountFirstDebt", model.BankAccountFirstDebt.ToString("N")),
               // new ReportParameter("BankLastDurationBalance", totalCredit.ToString("N")),
                new ReportParameter("BankAccountFirstCredit", model.BankAccountFirstCredit.ToString("N")),
                //new ReportParameter("ThLastDurationBalance", totalResultCredit.ToString("N")),
                new ReportParameter("Division",DivisonInGovernment),
                new ReportParameter("CompanyName", LongName),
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


        private void ToExcel(FinalAccountReportModel model)
        {
            var dataTable = new DataTable("almotkaml");

            dataTable.Columns.Add("المصروفات", typeof(string));
            dataTable.Columns.Add("التبويب", typeof(string));
            dataTable.Columns.Add("البيان", typeof(string));
            dataTable.Columns.Add("الايرادات", typeof(string));

            Accounting.FinalAccountStatementReport.View(model);

            dataTable.Rows.Add(
                   "",
                   "",
                   "رصيد أول المدة",
                   "");

            dataTable.Rows.Add(
                   model.BankAccountFirstDebt,
                   "",
                   "المصرف",
                   model.BankAccountFirstCredit);

            dataTable.Rows.Add(
                   "",
                   "",
                   "الصندوق",
                   "");

            foreach (var row in model.FinalAccountGrid)
            {
                dataTable.Rows.Add(
                    row.DebtBalance,
                    row.Number,
                    row.AccountName,
                    row.CridtBalance); 
            }
            dataTable.Rows.Add(
                   "",
                   "",
                   "رصيد اخر المدة",
                   "");

            dataTable.Rows.Add(
                   model.BankAccountFirstCredit,
                   "",
                   "المصرف",
                   model.BankAccountFirstDebt);

            dataTable.Rows.Add(
                   "",
                   "",
                   "الصندوق",
                   "");
            dataTable.Rows.Add(
                  model.FinalAccountGrid.Sum(g=>g.DebtBalance),
                  "",
                  "",
                  model.FinalAccountGrid.Sum(g => g.CridtBalance));
            dataTable.Rows.Add();
            dataTable.Rows.Add("من تاريخ", "إلى تاريخ");
            dataTable.Rows.Add(model.DateFrom, model.DateTo);

            var xlsTitle = "الحساب الختامي"+"(" + model.BankAccount +" / "+ model.BaseAccount+ ")" ;
            Response.WriteExcelWithNpoi(dataTable, xlsTitle, "xlsx");
        }

    }
}