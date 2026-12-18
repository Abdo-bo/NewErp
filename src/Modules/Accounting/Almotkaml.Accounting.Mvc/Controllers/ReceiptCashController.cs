using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ReceiptCashController : BaseController
    {
        // GET: Receipt
        public ActionResult Index()
        {
            var model = Accounting.ReceiptCash.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // GET: Receipt/Create
        public ActionResult Create()
        {
            var model = Accounting.ReceiptCash.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Receipt/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ReceiptCashFormModel model, string save, string close, long? editDetailId, long? deleteDetailId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, close, editDetailId, deleteDetailId);
        }

        private PartialViewResult ManageRequest(ReceiptCashFormModel model, string save, string close, long? editDetailId, long? deleteDetailId)
        {
            Accounting.ReceiptCash.Refresh(model);

            if (editDetailId > 0)
                return EditDetail(model, editDetailId.Value);

            if (deleteDetailId > 0)
                return DeleteDetail(model, deleteDetailId.Value);

            if (save != null)
                return Save(model);

            if (close != null)
                return Close(model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult EditDetail(ReceiptCashFormModel model, long value)
        {
            model.DetailForm.ReceiptDetailId = value;
            ModelState.Clear();

            return !Accounting.ReceiptCash.SelectDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }
        private PartialViewResult DeleteDetail(ReceiptCashFormModel model, long value)
        {
            model.DetailForm.ReceiptDetailId = value;
            ModelState.Clear();

            return !Accounting.ReceiptCash.DeleteDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }

        private PartialViewResult Save(ReceiptCashFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.ReceiptCash.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.ReceiptId);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        // GET: Receipt/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.ReceiptCash.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Receipt/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ReceiptCashFormModel model, string save, string close, string savedModel, long? editDetailId, long? deleteDetailId)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, close, editDetailId, deleteDetailId);
        }

        // GET: Receipt/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.ReceiptCash.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Receipt/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.ReceiptCash.Find(id);

            if (!Accounting.ReceiptCash.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Close(ReceiptCashFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.ReceiptCash.Close(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            TempData["GoToExternalEntries"] = true;
            return PartialView("_Form", model);
        }

        public ActionResult Close(long id)
        {
            var model = Accounting.ReceiptCash.Find(id);

            if (model == null)
                return AccountingState();

            model.ReceiptId = id;

            if (!Accounting.ReceiptCash.Close(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }
        private void LoadModel(string savedModel, ReceiptCashFormModel model)
        {
            var loadedModel = LoadSavedModel<ReceiptCashFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.ReceiptId = loadedModel.ReceiptId;
            model.DetailForm.ReceiptDetailsGrid = loadedModel.DetailForm.ReceiptDetailsGrid;
            model.DetailForm.CostCenterList = loadedModel.DetailForm.CostCenterList;
            model.DetailForm.ToManualForm.Grid = loadedModel.DetailForm.ToManualForm.Grid;
            model.CanClose = loadedModel.CanClose;
            model.Confirm = loadedModel.Confirm;
            model.FromManualForm.Grid = loadedModel.FromManualForm.Grid;
            model.Number = loadedModel.Number;
            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;
            model.DetailForm.HistoryGrid = loadedModel.DetailForm.HistoryGrid;
        }
    }
}