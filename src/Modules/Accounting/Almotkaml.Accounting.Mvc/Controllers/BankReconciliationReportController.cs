using Almotkaml.Accounting.Models;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class BankReconciliationReportController : BaseController
    {
        //GET: BankReconciliation
        public ActionResult Index()
        {
            var model = Accounting.BankReconciliationReport.Prepare();
            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(BankReconciliationReportModel model, ReconciliationGridRow model2, string search, string save, string savedModel,string cansel, string deleteExpensesId)
        {
            LoadModel(savedModel, model);
           
            if (Request.IsAjaxRequest())
                return AjaxIndex(model, search, save, cansel,deleteExpensesId);

            if (!ModelState.IsValid)
                return View(model);

            return Report(model);
        }

        private PartialViewResult AjaxIndex(BankReconciliationReportModel model, string search, string save,string cansel, string deleteExpensesId)
        {

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

             ModelState.Clear();
            
            if (search != null)
            {
                if (!Accounting.BankReconciliationReport.Search(model))
                    AjaxAccountingState("_Form", model);
            }

            if (save != null)
            {
                if (!Accounting.BankReconciliationReport.Submit(model))
                    AjaxAccountingState("_Form", model);
            }

            if (cansel != null)
            {
                //if (!Accounting.BankReconciliationReport.CanselBound(model))
                //    AjaxAccountingState("_Form", model);
            }
            if (deleteExpensesId != null)
            {
                if (!Accounting.BankReconciliationReport.Delete(model, IntValue(deleteExpensesId)))
                    AjaxAccountingState("_Form", model);
                CallRedirect();
            }
            Accounting.BankReconciliationReport.Refresh(model);
            return PartialView("_Form", model);
        }

        private void LoadModel(string savedModel, BankReconciliationReportModel model)
        {
            var loadedModel = LoadSavedModel<BankReconciliationReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.ManualForm.Grid = loadedModel.ManualForm.Grid;
            model.CanSubmit = loadedModel.CanSubmit;
            model.ReconciliationGrid = loadedModel.ReconciliationGrid.Select(g => new ReconciliationGridRow()
            {
                Date = g.Date,
                BondNumber = g.BondNumber,
                //Total = g.Total,
                ReceiptCashDetailId = g.ReceiptCashDetailId,
                ReceiptBondId = g.ReceiptBondId,
                BillBondId = g.BillBondId,
                BillCashDetailId = g.BillCashDetailId,
                BillBondDetailId = g.BillBondDetailId,
                ReceiptBondDetailId = g.ReceiptBondDetailId,
                GovernmentBillCreditId = g.GovernmentBillCreditId,
                GovernmentBillDebtId = g.GovernmentBillDebtId,
                GovernmentCustodyId = g.GovernmentCustodyId,
                GovernmentCustodyDetailId = g.GovernmentCustodyDetailId,
                PastSuspendedBondId = g.PastSuspendedBondId,
                Type = g.Type,
                IsReconciled = model.ReconciliationGrid?
                    .FirstOrDefault(d => d.BillBondId == g.BillBondId
                        && d.BillCashDetailId == g.BillCashDetailId
                        && d.ReceiptBondId == g.ReceiptBondId
                        && d.ReceiptCashDetailId == g.ReceiptCashDetailId
                        && d.BillBondDetailId == g.BillBondDetailId
                        && d.ReceiptBondDetailId == g.ReceiptBondDetailId
                        && d.GovernmentBillCreditId == g.GovernmentBillCreditId
                        && d.GovernmentBillDebtId == g.GovernmentBillDebtId
                        && d.GovernmentCustodyId == g.GovernmentCustodyId
                        && d.GovernmentCustodyDetailId == g.GovernmentCustodyDetailId
                        && d.PastSuspendedBondId == g.PastSuspendedBondId
                        )
                        ?.IsReconciled ?? false,
                Debt = g.Debt,
                Credit = g.Credit,
                Statement = g.Statement,
                Receiver = g.Receiver,
            }).ToArray();
            var grid = model.ReconciliationGrid.Where(d=> d.IsReconciled);
            //model.Statistics.DepositsAndExpensesWithoutNotice = loadedModel.Statistics.DepositsAndExpensesWithoutNotice;
        }

        /// add by ali alherbade 23-07-2019
        /// 
        public ActionResult CanseledIndex()
        {
            var model = Accounting.BankReconciliationReport.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult CanseledIndex(BankReconciliationReportModel model, string search, string save, string cansel, string savedModel)
        //{
        //    LoadModel(savedModel, model);

        //    if (Request.IsAjaxRequest())
        //        return AjaxIndex(model, search, save,cansel);

        //    if (!ModelState.IsValid)
        //        return View(model);

        //    return Report(model);
        //}

        ///

        public ActionResult Report(BankReconciliationReportModel model)
            => ((ISettings)ViewBag.SettingsModel).GovernmentShapeBill ? GovernmentReport(model) : NormalReport(model);

        private ActionResult NormalReport(BankReconciliationReportModel model)
        {
            var lr = new LocalReport();
            var path = Path.Combine(Server.MapPath("~/Reports"), "BankReconciliationReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.BankReconciliationReport.Report(model))
                return AjaxAccountingState("_Form", model);

            var datasources = new HashSet<BankReconciliationReport>();

            foreach (var grid in model.ReconciliationGrid)
            {
                datasources.Add(new BankReconciliationReport()
                {
                    DateTo = model.DateTo,
                    Date = grid.Date,
                    Debt = grid.Debt,
                    Credit = grid.Credit,
                    BankName = model.ManualForm.AccountingManualName,
                    BondNumber = grid.BondNumber

                });
            }


            ReportDataSource rdc = new ReportDataSource("BankReconciliationReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1", "تقرير مذكرة تسوية"),
                new ReportParameter("ReportParameter4", "11"),
                new ReportParameter("ReportParameter5", "11"),
                new ReportParameter("ReportParameter2",
                    model.Statistics.ExpensesWithoutNotice.ToString(CultureInfo.InvariantCulture)),
                new ReportParameter("ReportParameter3",
                    model.Statistics.DepositsWithoutNotice.ToString(CultureInfo.InvariantCulture)),
                new ReportParameter("ReportParameter6", model.ManualForm.AccountingManualName),
                new ReportParameter("ReportParameter7", model.DateTo)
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
        private ActionResult GovernmentReport(BankReconciliationReportModel model)
        {
            var lr = new LocalReport();
           
            var path = Path.Combine(Server.MapPath("~/Reports"), "BankReconciliationReportGov2.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
            //Accounting.BankReconciliationReport.Refresh(model);
            if (!Accounting.BankReconciliationReport.Report(model))
                return AjaxAccountingState("_Form", model);

            var datasources = new HashSet<BankReconciliationReport>();

            foreach (var row in model.ReconciliationGrid)
                datasources.Add(new BankReconciliationReport()
                {
                    DateTo = model.DateTo,
                    Date = row.Date,
                    Debt = row.Debt,
                    Credit = row.Credit,
                    BankName = model.ManualForm.AccountingManualName,
                    BondNumber = row.BondNumber,
                    Statement = row.Statement,
                    Receiver = row.Receiver
                });


            var rdc = new ReportDataSource("BankReconciliationReport", datasources);
            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("Date", model.DateTo),
                  new ReportParameter("DateFrom", model.DateFrom),
                new ReportParameter("Door", model.GrandAccountName),
                new ReportParameter("Value1", model.Statistics.BookBalance.ToLyd(DecimalPart.First)),
                new ReportParameter("Value2", model.Statistics.DepositsWithoutNotice.ToLyd(DecimalPart.First)),
                new ReportParameter("Value3", model.Statistics.OutstandingBonds.ToLyd(DecimalPart.First)),
                new ReportParameter("Value4", model.Statistics.OutstandingDeposits.ToLyd(DecimalPart.First)),
                new ReportParameter("Value5", model.Statistics.ExpensesWithoutNotice.ToLyd(DecimalPart.First)),
                new ReportParameter("Value6", model.Statistics.EndBalance.ToLyd(DecimalPart.First)),
                new ReportParameter("Value7", model.Statistics.AdjustedBalance.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham1", model.Statistics.BookBalance.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham2", model.Statistics.OutstandingDeposits.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham3", model.Statistics.OutstandingBonds.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham4", model.Statistics.DepositsWithoutNotice.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham5", model.Statistics.ExpensesWithoutNotice.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham6", model.Statistics.EndBalance.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham7", model.Statistics.AdjustedBalance.ToLyd(DecimalPart.Second)),
                new ReportParameter("Bank", model.ManualForm?.AccountingManualName),
                new ReportParameter("Branch", ""),
                new ReportParameter("AccountNumber", model.ManualForm?.AccountingManualName),
                new ReportParameter("Division", ((ICompanyInfo)ViewBag.CompanyInfoModel).DivisonInGovernment),
                new ReportParameter("CompanyName", ((ICompanyInfo)ViewBag.CompanyInfoModel).LongName)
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
        private PartialViewResult Delete(BankReconciliationReportModel model, int deleteId)
        {
            ModelState.Clear();
            model.Statistics.DepositsAndExpensesWithoutNotice.ExpensesWithoutNoticeId = deleteId;

            if (!Accounting.BankReconciliationReport.Delete(model,deleteId))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

    }
}