using Almotkaml.Accounting.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class EarnsAndLossesController : BaseController
    {
        // GET: EarnsAndLosses
        public ActionResult Index()
        {
            var model = Accounting.EarnsAndLossesReport.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EarnsAndLossesReportModel model, string toExcel, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return Report(model, savedModel);
            //return AjaxNotWorking();

            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(EarnsAndLossesReportModel model, string search)
        {
            //LoadModel(model, savedModel);
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.EarnsAndLossesReport.View(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(EarnsAndLossesReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<EarnsAndLossesReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.EarnsAndLossesGrid = loadedModel.EarnsAndLossesGrid;
            model.AccountingLevelCheckList = loadedModel.AccountingLevelCheckList
                .Select(l => new AccountingLevelCheckListItem()
                {
                    Name = l.Name,
                    AccountingLevelId = l.AccountingLevelId,
                    IsSelected = model.AccountingLevelCheckList.FirstOrDefault(m => m.AccountingLevelId == l.AccountingLevelId)?.IsSelected ?? false
                })
                .ToList();
        }
        public ActionResult Report(EarnsAndLossesReportModel model, string savedModel)
           => ((ISettings)ViewBag.SettingsModel).GovernmentShapeBill ? DetailReportGov(model,savedModel) : DetailReport(model, savedModel);

        public ActionResult DetailReport(EarnsAndLossesReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EarnsAndLossesReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.EarnsAndLossesReport.View(model))
                return AccountingState(model);

            var datasources = new HashSet<EarnsAndLossesReportView>();

            decimal totalFirstDurationDebt = 0;
            decimal totalFirstDurationCredit = 0;
            decimal totalDebt = 0;
            decimal totalCredit = 0;
            decimal totalResultDebt = 0;
            decimal totalResultCredit = 0;

            foreach (var row in model.EarnsAndLossesGrid)
            {
                if (model.AccountingLevelCheckList
                    .Any(l => l.IsSelected && l.AccountingLevelId == row.LevelId))
                {
                    //if (digits == 0)
                    //    digits = row.Number.Length;

                    //if (row.Number.Length == digits)
                    //{
                    //    totalFirstDurationDebt += row.DebtFirstDurationBalance;
                    //    totalFirstDurationCredit += row.CreditFirstDurationBalance;
                    //    totalDebt += row.DebtBalance;
                    //    totalCredit += row.CreditBalance;
                    //    totalResultDebt += row.DebtResult;
                    //    totalResultCredit += row.CreditResult;
                    //}

                    datasources.Add(new EarnsAndLossesReportView()
                    {

                        LevelId = row.LevelId,
                        RevenueName = row.RevenueName,
                        ExpenseName = row.ExpenseName,
                        RevenueNumber = row.RevenueNumber,
                        ExpenseNumber = row.ExpenseNumber,
                        CreditBalanceExpense = row.CreditBalanceExpense,
                        CreditBalanceRevenues = row.CreditBalanceRevenues,
                        DebtBalanceRevenues = row.DebtBalanceRevenues,
                        DebtBalanceExpense = row.DebtBalanceExpense
                    });
                }
            }
            var levels = model.AccountingLevelCheckList.Where(e => e.IsSelected).Select(e => e.Name);
            var levelsName = string.Join("، ", levels);
            var LongName = Accounting.StartUp.CompanyInfo.LongName;

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("EarnsAndLossesReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("CompanyName", LongName),
                new ReportParameter("Title",
                    "حساب الأرباح والخسائر عن الفترة من التاريخ : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " +
                    dateTo.ToString("dd-MM-yyyy")),
                new ReportParameter("ReportParameter3", "حسب المستوى : " + levelsName),
                new ReportParameter("ReportParameter4", totalFirstDurationDebt.ToString("N")),
                new ReportParameter("ReportParameter5", totalFirstDurationCredit.ToString("N")),
                new ReportParameter("ReportParameter6", totalDebt.ToString("N")),
                new ReportParameter("ReportParameter7", totalCredit.ToString("N")),
                new ReportParameter("ReportParameter8", totalResultDebt.ToString("N")),
                new ReportParameter("ReportParameter9", totalResultCredit.ToString("N"))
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
        public ActionResult DetailReportGov(EarnsAndLossesReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "RevenuesAndExpensesReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.EarnsAndLossesReport.ViewGov(model))
                return AccountingState(model);

            var datasources = new HashSet<EarnsAndLossesReportView>();

            decimal totalFirstDurationDebt = 0;
            decimal totalFirstDurationCredit = 0;
            decimal totalDebt = 0;
            decimal totalCredit = 0;
            decimal totalResultDebt = 0;
            decimal totalResultCredit = 0;

            foreach (var row in model.RevenuesAndExpensesGrid)
            {
                if (model.AccountingLevelCheckList
                    .Any(l => l.IsSelected && l.AccountingLevelId == row.LevelId))
                {
                    //if (digits == 0)
                    //    digits = row.Number.Length;

                    //if (row.Number.Length == digits)
                    //{
                    //    totalFirstDurationDebt += row.DebtFirstDurationBalance;
                    //    totalFirstDurationCredit += row.CreditFirstDurationBalance;
                    //    totalDebt += row.DebtBalance;
                    //    totalCredit += row.CreditBalance;
                    //    totalResultDebt += row.DebtResult;
                    //    totalResultCredit += row.CreditResult;
                    //}

                    datasources.Add(new EarnsAndLossesReportView()
                    {

                        LevelId = row.LevelId??0,
                        RevenueName = row.RevenueName,
                        ExpenseName = row.ExpenseName,
                        RevenueNumber = row.RevenueNumber,
                        ExpenseNumber = row.ExpenseNumber,
                        CreditBalanceExpense = row.CreditBalanceExpense,
                        CreditBalanceRevenues = row.CreditBalanceRevenues,
                        DebtBalanceRevenues = row.DebtBalanceRevenues,
                        DebtBalanceExpense = row.DebtBalanceExpense
                    });
                }
            }
            var levels = model.AccountingLevelCheckList.Where(e => e.IsSelected).Select(e => e.Name);
            var levelsName = string.Join("، ", levels);
            var LongName = Accounting.StartUp.CompanyInfo.LongName;

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("EarnsAndLossesReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("CompanyName", LongName),
                new ReportParameter("Title",
                    "كشف سجل المصروفات والإيرادات : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " +
                    dateTo.ToString("dd-MM-yyyy")),
                new ReportParameter("ReportParameter3", "حسب المستوى : " + levelsName),
                new ReportParameter("ReportParameter4", totalFirstDurationDebt.ToString("N")),
                new ReportParameter("ReportParameter5", totalFirstDurationCredit.ToString("N")),
                new ReportParameter("ReportParameter6", totalDebt.ToString("N")),
                new ReportParameter("ReportParameter7", totalCredit.ToString("N")),
                new ReportParameter("ReportParameter8", totalResultDebt.ToString("N")),
                new ReportParameter("ReportParameter9", totalResultCredit.ToString("N"))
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
    }
}