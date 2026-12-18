using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class SaleInvoiceController : BaseController
    {
        // GET: Bill
        public ActionResult Index()
        {
            var model = Accounting.SaleInvoice.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // GET: Bill/Create
        public ActionResult Create()
        {
            var model = Accounting.SaleInvoice.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Bill/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SaleInvoiceFormModel model, string save, string close, long? editDetailId, long? deleteDetailId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, close, editDetailId, deleteDetailId);
        }

        private PartialViewResult ManageRequest(SaleInvoiceFormModel model, string save, string close, long? editDetailId, long? deleteDetailId)
        {
            Accounting.SaleInvoice.Refresh(model);

            //if (editDetailId > 0)
            //    return EditDetail(model, editDetailId.Value);

            //if (deleteDetailId > 0)
            //    return DeleteDetail(model, deleteDetailId.Value);

            if (save != "")
                return Save(model);

            if (close != null)
                return Close(model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult Save(SaleInvoiceFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.SaleInvoice.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.saleinvoiceId);
            ModelState.Clear();
            return PartialView("_Form", model);
        }

        // GET: Bill/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.SaleInvoice.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        private PartialViewResult Select(SaleInvoiceFormModel model, int id)
        {
            ModelState.Clear();
            model.saleinvoiceId = id;

            if (!Accounting.SaleInvoice.Select(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        // POST: Bill/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, SaleInvoiceFormModel model, string save, string close, string savedModel, long? editDetailId, long? deleteDetailId)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, close, editDetailId, deleteDetailId);
        }

        // GET: Bill/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.SaleInvoice.Find(id);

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
            var model = Accounting.SaleInvoice.Find(id);

            if (!Accounting.SaleInvoice.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Close(SaleInvoiceFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.SaleInvoice.Close(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            TempData["GoToExternalEntries"] = true;
            return PartialView("_Form", model);
        }

        public ActionResult Close(long id)
        {
            var model = Accounting.SaleInvoice.Find(id);

            if (model == null)
                return AccountingState();

            model.saleinvoiceId = id;

            if (!Accounting.SaleInvoice.Close(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }
        private void LoadModel(string savedModel, SaleInvoiceFormModel model)
        {
            var loadedModel = LoadSavedModel<SaleInvoiceFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.saleinvoiceId = loadedModel.saleinvoiceId;
            model.CostCenterList = loadedModel.CostCenterList;
            model.CanClose = loadedModel.CanClose;
            model.Confirm = loadedModel.Confirm;
            model.ToManualForm.Grid = loadedModel.ToManualForm.Grid;
            model.FromManualForm.Grid = loadedModel.FromManualForm.Grid;
            model.Number = loadedModel.Number;
            model.Exchangee_Rate = model.Exchangee_Rate;

            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;
            model.Note = model.Note;
            //model.DetailForm.BillDetailsGrid = loadedModel.DetailForm.BillDetailsGrid;
            //model.DetailForm.FromManualForm.Grid = loadedModel.DetailForm.FromManualForm.Grid;
            //model.DetailForm.HistoryGrid = loadedModel.DetailForm.HistoryGrid;
        }
    }
}
