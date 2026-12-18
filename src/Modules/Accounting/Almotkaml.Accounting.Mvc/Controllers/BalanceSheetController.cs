using Almotkaml.Accounting.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class BalanceSheetController : BaseController
    {
        // GET: EarnsAndLosses
        public ActionResult Index()
        {
            var model = Accounting.BalanceSheetReport.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(BalanceSheetModel model, string toExcel, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return DetailReport(model, savedModel);
            //return AjaxNotWorking();

            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(BalanceSheetModel model, string search)
        {
            //LoadModel(model, savedModel);
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.BalanceSheetReport.View(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(BalanceSheetModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<BalanceSheetModel>(savedModel);

            if (loadedModel == null)
                return;

            model.BalanceSheetGrid = loadedModel.BalanceSheetGrid;
            model.AccountingLevelCheckList = loadedModel.AccountingLevelCheckList
                .Select(l => new AccountingLevelCheckListItem()
                {
                    Name = l.Name,
                    AccountingLevelId = l.AccountingLevelId,
                    IsSelected = model.AccountingLevelCheckList.FirstOrDefault(m => m.AccountingLevelId == l.AccountingLevelId)?.IsSelected ?? false
                })
                .ToList();
        }

        public ActionResult DetailReport(BalanceSheetModel model, string savedModel)
        {
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "BalanceSheetReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.BalanceSheetReport.View(model))
                return AccountingState(model);

            var datasources = new HashSet<BalanceSheetReportView>();

            decimal totalFirstDurationDebt = 0;
            decimal totalFirstDurationCredit = 0;
            decimal totalDebt = 0;
            decimal totalCredit = 0;
            decimal totalResultDebt = 0;
            decimal totalResultCredit = 0;

            foreach (var row in model.BalanceSheetGrid)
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

                    datasources.Add(new BalanceSheetReportView()
                    {

                        LevelId = row.LevelId,
                        AssetsName = row.AssetsName,
                        LiabilitiesName = row.LiabilitiesName,
                        AssetsNumber = row.AssetsNumber,
                        LiabilitiesNumber = row.LiabilitiesNumber,
                        CreditBalanceAssets = row.CreditBalanceAssets,
                        CreditBalanceLiabilities = row.CreditBalanceLiabilities,
                        DebtBalanceAssets = row.DebtBalanceAssets,
                        DebtBalanceLiabilities = row.DebtBalanceLiabilities
                    });
                }
            }
            var levels = model.AccountingLevelCheckList.Where(e => e.IsSelected).Select(e => e.Name);
            var levelsName = string.Join("، ", levels);
            var LongName = Accounting.StartUp.CompanyInfo.LongName;

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("BalanceSheetDataSet", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("CompanyName", LongName),
                new ReportParameter("Title",
                    "قائمة المركز المالي عن الفترة من التاريخ : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " +
                    dateTo.ToString("dd-MM-yyyy")),
                //new ReportParameter("ReportParameter3", "حسب المستوى : " + levelsName),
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