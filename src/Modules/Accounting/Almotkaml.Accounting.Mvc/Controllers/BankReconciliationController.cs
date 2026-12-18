using System.IO;
using System.Linq;
using Almotkaml.Accounting.Models;
using System.Web.Mvc;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Extensions;
using Microsoft.Reporting.WebForms;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class BankReconciliationController : BaseController
    {
        // GET: BankReconciliation
        public ActionResult Index(int? bankAccountId)
        {
            var model = bankAccountId == null
                ? Accounting.BankReconciliation.Index()
                : Accounting.BankReconciliation.Index(bankAccountId.Value);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // GET: BankReconciliation/Create
        public ActionResult Create()
        {
            var model = Accounting.BankReconciliation.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: BankReconciliation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BankReconciliationFormModel model, string save, string reconcil, int? removeRow, int? deleteDetailId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, reconcil, null, removeRow, deleteDetailId);
        }

        private PartialViewResult ManageRequest(BankReconciliationFormModel model, string save, string reconcil, string restore, int? removeRow, int? deleteDetailId)
        {
            if (removeRow != null)
                return RemoveRow(model, removeRow.Value);

            if (deleteDetailId > 0)
                return DeleteDetail(model, deleteDetailId.Value);

            if (save != null)
                return Save(model);

            if(reconcil != null)
                return Recheck(model);

            if(restore != null)
                return Restore(model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult Save(BankReconciliationFormModel model)
        {
            if(!ModelState.IsValid)
                return PartialView("_Form", model);

            ModelState.Clear();

            if (!Accounting.BankReconciliation.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.BankReconciliationId);

            return PartialView("_Form", model);
        }
        private PartialViewResult Recheck(BankReconciliationFormModel model)
        {
            if(!ModelState.IsValid)
                return PartialView("_Form", model);

            ModelState.Clear();

            if (!Accounting.BankReconciliation.Recheck(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.BankReconciliationId);

            return PartialView("_Form", model);
        }
        private PartialViewResult Restore(BankReconciliationFormModel model)
        {
            if(!ModelState.IsValid)
                return PartialView("_Form", model);

            ModelState.Clear();

            if (!Accounting.BankReconciliation.Restore(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);

            return PartialView("_Form", model);
        }

        private PartialViewResult RemoveRow(BankReconciliationFormModel model, int value)
        {
            ModelState.Clear();
            model.DetailGrid.RemoveAt(value);

            return PartialView("_Form", model);
        }

        private PartialViewResult DeleteDetail(BankReconciliationFormModel model, int value)
        {
            ModelState.Clear();

            if (!Accounting.BankReconciliation.DeleteDetail(value))
                return AjaxAccountingState("_Form", model);

            var row = model.DetailGrid.FirstOrDefault(r => r.BankReconciliationDetailId == value);

            model.DetailGrid.Remove(row);

            return PartialView("_Form", model);
        }


        // GET: BankReconciliation/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.BankReconciliation.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: BankReconciliation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BankReconciliationFormModel model, string save, string reconcil, string restore, int? removeRow, int? deleteDetailId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, reconcil, restore, removeRow, deleteDetailId);
        }

        // GET: BankReconciliation/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.BankReconciliation.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: BankReconciliation/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.BankReconciliation.Find(id);

            if (!Accounting.BankReconciliation.Delete(id))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private void LoadModel(string savedModel, BankReconciliationFormModel model)
        {
            var loadedModel = LoadSavedModel<BankReconciliationFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSave = loadedModel.CanSave;
            model.BankReconciliationId = loadedModel.BankReconciliationId;
            model.AccountingManualList = loadedModel.AccountingManualList;
        }

        public ActionResult GovernmentReport(int id)
        {
            var lr = new LocalReport();
            var path = Path.Combine(Server.MapPath("~/Reports"), "BankReconciliationReportGov.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.BankReconciliation.Report(id);

            if (model == null)
                return AccountingState();



            var rdc1 = new ReportDataSource("Bank", model.ReportForm.BankGrid.ToReport(model));
            var rdc2 = new ReportDataSource("DepositWithoutNotify", model.ReportForm.DepositsWithoutNotifyGrid.ToReport(model));
            var rdc3 = new ReportDataSource("ExcludedBonds", model.ReportForm.ExcludedBondsGrid.ToReport(model));
            var rdc4 = new ReportDataSource("ExcludedDeposits", model.ReportForm.ExcludedDepositsGrid.ToReport(model));
            var rdc5 = new ReportDataSource("ExpensesWithoutNotify", model.ReportForm.ExpensesWithoutNotifyGrid.ToReport(model));
            var rdc6 = new ReportDataSource("BankReconciliationReport", model.ReportForm.SystemGrid.ToReport(model));

            var sum1 = model.ReportForm.BankGrid.Sum(d => d.Value) * -1 + model.FirstBalance;
            var sum2 = model.ReportForm.DepositsWithoutNotifyGrid.Sum(d => d.Value);
            var sum3 = model.ReportForm.ExcludedBondsGrid.Sum(d => d.Value);
            var sum4 = model.ReportForm.ExcludedDepositsGrid.Sum(d => d.Value);
            var sum5 = model.ReportForm.ExpensesWithoutNotifyGrid.Sum(d => d.Value);
            var sum6 = model.ReportForm.SystemGrid.Sum(d => d.Value);

            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("Date", model.DateTo),
                new ReportParameter("Door", "ÇáËÇäí"),
                new ReportParameter("Value1", sum1.ToLyd(DecimalPart.First)),
                new ReportParameter("Value2", sum2.ToLyd(DecimalPart.First)),
                new ReportParameter("Value3", sum3.ToLyd(DecimalPart.First)),
                new ReportParameter("Value4", sum4.ToLyd(DecimalPart.First)),
                new ReportParameter("Value5", sum5.ToLyd(DecimalPart.First)),
                new ReportParameter("Value6", sum6.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham1", sum1.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham2", sum2.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham3", sum3.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham4", sum4.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham5", sum5.ToLyd(DecimalPart.Second)),
                new ReportParameter("Dirham6", sum6.ToLyd(DecimalPart.Second)),
                new ReportParameter("Bank", model.AccountingManualList.FirstOrDefault(a => a.AccountingManualId == model.BankAccountId)?.Name),
                new ReportParameter("Branch", ""),
                new ReportParameter("AccountNumber", model.AccountingManualList.FirstOrDefault(a => a.AccountingManualId == model.BankAccountId)?.Number),
                new ReportParameter("Division", ((ICompanyInfo)ViewBag.CompanyInfoModel).DivisonInGovernment),
                new ReportParameter("CompanyName", ((ICompanyInfo)ViewBag.CompanyInfoModel).LongName)
            };
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc1);
            lr.DataSources.Add(rdc2);
            lr.DataSources.Add(rdc3);
            lr.DataSources.Add(rdc4);
            lr.DataSources.Add(rdc5);
            lr.DataSources.Add(rdc6);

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