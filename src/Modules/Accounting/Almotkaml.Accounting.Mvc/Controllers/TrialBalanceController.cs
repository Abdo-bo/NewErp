using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class TrialBalanceController : BaseController
    {
        // GET: TrialBalance
        public ActionResult Index()
        {
            var model = Accounting.TrialBalanceReport.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(TrialBalanceReportModel model, string toExcel, string search, string savedModel)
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
            model.ManualForm.Grid = loadedModel.ManualForm.Grid;
            model.AccountingLevelCheckList = loadedModel.AccountingLevelCheckList
                .Select(l => new AccountingLevelCheckListItem()
                {
                    Name = l.Name,
                    AccountingLevelId = l.AccountingLevelId,
                    IsSelected = model.AccountingLevelCheckList.FirstOrDefault(m => m.AccountingLevelId == l.AccountingLevelId)?.IsSelected ?? false
                })
                .ToList();
        }

        public ActionResult DetailReport(TrialBalanceReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "TrialBalanceReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.TrialBalanceReport.View(model))
                return AccountingState(model);

            var datasources = new HashSet<TrialBalanceReportView>();

            var digits = 0;
            decimal totalFirstDurationDebt = 0;
            decimal totalFirstDurationCredit = 0;
            decimal totalDebt = 0;
            decimal totalCredit = 0;
            decimal totalResultDebt = 0;
            decimal totalResultCredit = 0;

            var LongName = Accounting.StartUp.CompanyInfo.LongName;
            var DivisonInGovernment = Accounting.StartUp.CompanyInfo.DivisonInGovernment;

            foreach (var row in model.TrialBalanceGrid)
            {
                if (model.AccountingLevelCheckList
                    .Any(l => l.IsSelected && l.AccountingLevelId == row.LevelId))
                {
                    if (digits == 0)
                        digits = row.Number.Length;

                    if (row.Number.Length == digits)
                    {
                        totalFirstDurationDebt += row.DebtFirstDurationBalance;
                        totalFirstDurationCredit += row.CreditFirstDurationBalance;
                        totalDebt += row.DebtBalance;
                        totalCredit += row.CreditBalance;
                        totalResultDebt += row.DebtResult;
                        totalResultCredit += row.CreditResult;
                    }

                    datasources.Add(new TrialBalanceReportView()
                    {
                        CreditBalance = row.CreditBalance,
                        CreditFirstDurationBalance = row.CreditFirstDurationBalance,
                        DebtBalance = row.DebtBalance,
                        DebtFirstDurationBalance = row.DebtFirstDurationBalance,
                        LevelId = row.LevelId,
                        Name = row.Name,
                        Number = row.Number,
                    });
                }
            }
            var levels = model.AccountingLevelCheckList.Where(e => e.IsSelected).Select(e => e.Name);
            var levelsName = string.Join("، ", levels);


            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("TrialBalanceReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1", "ميزان المراجعة"),
                new ReportParameter("ReportParameter2",
                    "من التاريخ : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " +
                    dateTo.ToString("dd-MM-yyyy")),
                new ReportParameter("ReportParameter3", "حسب المستوى : " + levelsName),
                new ReportParameter("ReportParameter4", totalFirstDurationDebt.ToString("N")),
                new ReportParameter("ReportParameter5", totalFirstDurationCredit.ToString("N")),
                new ReportParameter("ReportParameter6", totalDebt.ToString("N")),
                new ReportParameter("ReportParameter7", totalCredit.ToString("N")),
                new ReportParameter("ReportParameter8", totalResultDebt.ToString("N")),
                new ReportParameter("ReportParameter9", totalResultCredit.ToString("N")),
                  new ReportParameter("ReportType", ((int)model.ReportType).ToString()),
                 new ReportParameter("Division",DivisonInGovernment),
                new ReportParameter("Branch", LongName),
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


        private void ToExcel(TrialBalanceReportModel model)
        {
            var dataTable = new DataTable("almotkaml");
            dataTable.Columns.Add("الرقم", typeof(string));
            dataTable.Columns.Add("الاسم", typeof(string));
            dataTable.Columns.Add("مدين أول المدة", typeof(string));
            dataTable.Columns.Add("دائن أول المدة", typeof(string));
            dataTable.Columns.Add("رصيد المدين", typeof(string));
            dataTable.Columns.Add("رصيد الدائن", typeof(string));
            dataTable.Columns.Add("نتيجة المدين", typeof(string));
            dataTable.Columns.Add("نتيجة الدائن", typeof(string));

            Accounting.TrialBalanceReport.View(model);

            foreach (var row in model.TrialBalanceGrid)
            {
                if (model.AccountingLevelCheckList
                    .Any(l => l.IsSelected && l.AccountingLevelId == row.LevelId))
                {
                    dataTable.Rows.Add(
                        row.Number,
                        row.Name,
                        row.GetDebtFirstDurationBalance(),
                        row.GetCreditFirstDurationBalance(),
                        row.GetDebtBalance(),
                        row.GetCreditBalance(),
                        row.GetDebtResult(),
                        row.GetCreditResult());
                }
            }

            dataTable.Rows.Add();
            dataTable.Rows.Add("من تاريخ", "إلى تاريخ");
            dataTable.Rows.Add(model.DateFrom, model.DateTo);

            Response.WriteExcelWithNpoi(dataTable, "دفتر_الأستاذ", "xlsx");
        }

    }
}