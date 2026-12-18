using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class BillCashController : BaseController
    {
        // GET: Bill
        public ActionResult Index()
        {
            var model = Accounting.BillCash.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // GET: Bill/Create
        public ActionResult Create()
        {
            var model = Accounting.BillCash.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Bill/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BillCashFormModel model, string save, string close, long? editDetailId, long? deleteDetailId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, close, editDetailId, deleteDetailId);
        }

        private PartialViewResult ManageRequest(BillCashFormModel model, string save, string close, long? editDetailId, long? deleteDetailId)
        {
            Accounting.BillCash.Refresh(model);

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

        private PartialViewResult EditDetail(BillCashFormModel model, long value)
        {
            model.DetailForm.BillDetailId = value;
            ModelState.Clear();

            return !Accounting.BillCash.SelectDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }
        private PartialViewResult DeleteDetail(BillCashFormModel model, long value)
        {
            model.DetailForm.BillDetailId = value;
            ModelState.Clear();

            return !Accounting.BillCash.DeleteDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }

        private PartialViewResult Save(BillCashFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.BillCash.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.BillId);
            ModelState.Clear();
            return PartialView("_Form", model);
        }

        // GET: Bill/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.BillCash.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Bill/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, BillCashFormModel model, string save, string close, string savedModel, long? editDetailId, long? deleteDetailId)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, close, editDetailId, deleteDetailId);
        }

        // GET: Bill/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.BillCash.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Bill/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.BillCash.Find(id);

            if (!Accounting.BillCash.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Close(BillCashFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.BillCash.Close(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            TempData["GoToExternalEntries"] = true;
            return PartialView("_Form", model);
        }

        public ActionResult Close(long id)
        {
            var model = Accounting.BillCash.Find(id);

            if (model == null)
                return AccountingState();

            model.BillId = id;

            if (!Accounting.BillCash.Close(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }
        private void LoadModel(string savedModel, BillCashFormModel model)
        {
            var loadedModel = LoadSavedModel<BillCashFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.BillId = loadedModel.BillId;
            model.DetailForm.BillDetailsGrid = loadedModel.DetailForm.BillDetailsGrid;
            model.DetailForm.CostCenterList = loadedModel.DetailForm.CostCenterList;
            model.DetailForm.FromManualForm.Grid = loadedModel.DetailForm.FromManualForm.Grid;
            model.CanClose = loadedModel.CanClose;
            model.Confirm = loadedModel.Confirm;
            model.ToManualForm.Grid = loadedModel.ToManualForm.Grid;
            model.Number = loadedModel.Number;

            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;
            model.DetailForm.HistoryGrid = loadedModel.DetailForm.HistoryGrid;
        }
    }
}
