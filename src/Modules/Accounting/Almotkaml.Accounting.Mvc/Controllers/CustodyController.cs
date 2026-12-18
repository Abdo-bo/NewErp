using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class CustodyController : BaseController
    {
        // GET: Custody
        public ActionResult Index()
        {
            var model = Accounting.Custody.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // GET: Custody/Create
        public ActionResult Create()
        {
            var model = Accounting.Custody.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Custody/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CustodyFormModel model, string save, string close, long? editDetailId, long? deleteDetailId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, close, editDetailId, deleteDetailId);
        }

        private PartialViewResult ManageRequest(CustodyFormModel model, string save, string close, long? editDetailId, long? deleteDetailId)
        {
            Accounting.Custody.Refresh(model);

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

        private PartialViewResult EditDetail(CustodyFormModel model, long value)
        {
            model.DetailForm.CustodyDetailId = value;
            ModelState.Clear();

            return !Accounting.Custody.SelectDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }
        private PartialViewResult DeleteDetail(CustodyFormModel model, long value)
        {
            model.DetailForm.CustodyDetailId = value;
            ModelState.Clear();

            return !Accounting.Custody.DeleteDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }

        private PartialViewResult Save(CustodyFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Custody.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.CustodyId);
            ModelState.Clear();
            return PartialView("_Form", model);
        }

        // GET: Custody/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.Custody.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Custody/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CustodyFormModel model, string save, string close, string savedModel, long? editDetailId, long? deleteDetailId)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, close, editDetailId, deleteDetailId);
        }

        // GET: Custody/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.Custody.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Custody/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.Custody.Find(id);

            if (!Accounting.Custody.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Close(CustodyFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.Custody.Close(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            TempData["GoToExternalEntries"] = true;
            return PartialView("_Form", model);
        }

        public ActionResult Close(long id)
        {
            var model = Accounting.Custody.Find(id);

            if (model == null)
                return AccountingState();

            model.CustodyId = id;

            if (!Accounting.Custody.Close(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }
        private void LoadModel(string savedModel, CustodyFormModel model)
        {
            var loadedModel = LoadSavedModel<CustodyFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.CustodyId = loadedModel.CustodyId;
            model.DetailForm.CustodyDetailsGrid = loadedModel.DetailForm.CustodyDetailsGrid;
            model.DetailForm.CostCenterList = loadedModel.DetailForm.CostCenterList;
            model.DetailForm.FromManualForm.Grid = loadedModel.DetailForm.FromManualForm.Grid;
            model.CanClose = loadedModel.CanClose;
            model.Confirm = loadedModel.Confirm;
            model.ToManualForm.Grid = loadedModel.ToManualForm.Grid;
            model.Number = loadedModel.Number;

            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;
            model.DetailForm.HistoryGrid = loadedModel.DetailForm.HistoryGrid;

            model.RelatedManualForm.Grid = loadedModel.RelatedManualForm.Grid;
        }
    }
}
