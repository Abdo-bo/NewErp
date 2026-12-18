using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Accounting.Reports;
using Microsoft.Reporting.WebForms;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class LedgerController : BaseController
    {
        // GET: Ledger
        public ActionResult Index()
        {
            var model = Accounting.TrialBalanceReport.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(TrialBalanceReportModel model, string search, string toExcel, string savedModel)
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

        private PartialViewResult AjaxIndex(TrialBalanceReportModel model, string search)
        {
            Accounting.TrialBalanceReport.Refresh(model);
            //LoadModel(model, savedModel);
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.TrialBalanceReport.View(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(TrialBalanceReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<TrialBalanceReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.TrialBalanceGrid = loadedModel.TrialBalanceGrid;
            model.AccountingLevelCheckList = loadedModel.AccountingLevelCheckList
                .Select(l => new AccountingLevelCheckListItem()
                {
                    Name = l.Name,
                    AccountingLevelId = l.AccountingLevelId,
                    IsSelected = model.AccountingLevelCheckList.FirstOrDefault(m => m.AccountingLevelId == l.AccountingLevelId)?.IsSelected ?? false
                })
                .ToList();
            model.ManualForm.Grid = loadedModel.ManualForm.Grid;
        }

        public ActionResult DetailReport(TrialBalanceReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "LedgerReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.AccountStatementReport.Entries(model))
                return AccountingState(model);

            var datasources = new HashSet<CustodySettlementReport>();

            var digits = 0;
            //decimal totalFirstDurationDebt = 0;
            //decimal totalFirstDurationCredit = 0;
            //decimal totalDebt = 0;
            //decimal totalCredit = 0;
            decimal totalResultDebt = 0;
            decimal totalResultCredit = 0;

            foreach (var row in model.LedgerGrid)
            {
               // if (model.AccountingLevelCheckList
                //    .Any(l => l.IsSelected && l.AccountingLevelId == row.LevelId))
                //{
                //    if (digits == 0)
                //        digits = row.AccountingManualNumber.Length;

                //    if (row.AccountingManualNumber.Length == digits)
                //{
                    //totalFirstDurationDebt += row.DebtFirstDurationBalance;
                    //totalFirstDurationCredit += row.CreditFirstDurationBalance;
                    //totalDebt += row.DebtBalance;
                    //totalCredit += row.CreditBalance;
                //    totalResultDebt += row.TotalDebt;
                //    totalResultCredit += row.TotalCredit;
                //}

                //datasources.Add(new TrialBalanceReportView()
                //{
                datasources.Add(new CustodySettlementReport()
                   {
                        Date = row.Date,

                        Balanc = row.Balance,
                    CustodyName = row.AccountingManualName,
                    AccountingManualName = row.AccountingManualName,
                    AccountingManualNumber = row.AccountingManualNumber,
                    Description = row.Statement.Ellipsis(),
                        From = row.TotalCredit,//دائن
            
                        Tafqeet = new Maths.NumberToWord(model.LedgerGrid.Sum(r => r.Balance)).ConvertToArabic(),
                        To = row.TotalDebt,//مدين
                    
                        DateEntery = row.Date.ToString(),
                        Number = row.Number,
                    //------
                    //CreditBalance = row.CreditBalance,
                    //CreditFirstDurationBalance = row.CreditFirstDurationBalance,
                    //DebtBalance = row.DebtBalance,
                    //DebtFirstDurationBalance = row.DebtFirstDurationBalance,
                    //LevelId = row.LevelId,
                    //Name = row.Name,
                    //Number = row.Number,

                });
                //}
            }
            var levels = model.AccountingLevelCheckList.Where(e => e.IsSelected).Select(e => e.Name);
            var levelsName = string.Join("، ", levels);


            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("TetcherDocumentReport", new HashSet<TrialBalanceReportView>());
            ReportDataSource rdc1 = new ReportDataSource("LedgerDataset", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1", "دفتر الاستاذ"),
                new ReportParameter("ReportParameter2",
                    "من التاريخ : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " +
                    dateTo.ToString("dd-MM-yyyy")),
                //new ReportParameter("ReportParameter3", "حسب المستوى : " + levelsName),
                new ReportParameter("ReportParameter3", "حساب : " + model.ManualForm.Name),
                new ReportParameter("ReportParameter4", totalResultDebt.ToString("N")),
                new ReportParameter("ReportParameter5", totalResultCredit.ToString("N"))
            };

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            lr.DataSources.Add(rdc1);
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

        private void ToExcel(TrialBalanceReportModel model)
        {
            var dataTable = new DataTable("almotkaml");
            dataTable.Columns.Add("الرقم", typeof(string));
            dataTable.Columns.Add("الاسم", typeof(string));
            dataTable.Columns.Add("المدين", typeof(string));
            dataTable.Columns.Add("الدائن", typeof(string));

            Accounting.TrialBalanceReport.View(model);

            foreach (var row in model.TrialBalanceGrid)
            {
                if (model.AccountingLevelCheckList
                    .Any(l => l.IsSelected && l.AccountingLevelId == row.LevelId))
                {
                    dataTable.Rows.Add(
                        row.Number,
                        row.Name,
                        row.GetDebtResult(),
                        row.GetCreditResult());
                }
            }

            dataTable.Rows.Add();
            dataTable.Rows.Add("من تاريخ", "إلى تاريخ");
            dataTable.Rows.Add(model.DateFrom, model.DateTo);

            Response.WriteExcelWithNpoi(dataTable, "ميزان_المراجعة", "xlsx");
        }

    }
}