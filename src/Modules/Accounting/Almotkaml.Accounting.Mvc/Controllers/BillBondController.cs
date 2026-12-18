using Almotkaml.Accounting.Models;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class BillBondController : BaseController
    {
        // GET: Bill
        public ActionResult Index()
        {
            var model = Accounting.BillBond.Index();

            return model == null ? AccountingState() : View(model);
        }

        // GET: Bill/Create
        public ActionResult Create()
        {
            var model = Accounting.BillBond.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Bill/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BillBondFormModel model, FormCollection form, string savedModel)
        {
            bool accountingManualChanged;
            LoadModel(savedModel, model, out accountingManualChanged);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, form, accountingManualChanged);
        }

        private PartialViewResult ManageRequest(BillBondFormModel model, FormCollection form, bool accountingManualChanged)
        {
            Accounting.BillBond.Refresh(model, accountingManualChanged);

            long? editDetailId = LongValue(form["editDetailId"]);
            long? deleteDetailId = LongValue(form["deleteDetailId"]);

            if (editDetailId > 0)
                return EditDetail(model, editDetailId.Value);

            if (deleteDetailId > 0)
                return DeleteDetail(model, deleteDetailId.Value);

            if (form["save"] != null)
                return Save(model);

            if (form["close"] != null)
                return Close(model);

            if (form["changeSequence"] != null)
                return ChangeSequence(model);

            //if (form["reopen"] != null)
            //    return Reopen(model);

            //if (form["deport"] != null)
            //    return Deport(model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }


        private PartialViewResult EditDetail(BillBondFormModel model, long value)
        {
            model.DetailForm.BillDetailId = value;
            ModelState.Clear();

            return !Accounting.BillBond.SelectDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }
        private PartialViewResult DeleteDetail(BillBondFormModel model, long value)
        {
            model.DetailForm.BillDetailId = value;
            ModelState.Clear();

            return !Accounting.BillBond.DeleteDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }

        private PartialViewResult Save(BillBondFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.BillBond.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.BillId);
            ModelState.Clear();
            return PartialView("_Form", model);
        }

        // GET: Bill/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.BillBond.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Bill/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BillBondFormModel model, FormCollection form, string savedModel)
        {
            bool accountingManualChanged;
            LoadModel(savedModel, model, out accountingManualChanged);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, form, accountingManualChanged);
        }

        // GET: Bill/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.BillBond.Find(id);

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
            var model = Accounting.BillBond.Find(id);

            if (!Accounting.BillBond.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Close(BillBondFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.BillBond.Close(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            TempData["GoToExternalEntries"] = true;
            return PartialView("_Form", model);
        }

        public ActionResult Close(long id)
        {
            var model = Accounting.BillBond.Find(id);

            if (model == null)
                return AccountingState();

            model.BillId = id;

            if (!Accounting.BillBond.Close(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult ChangeSequence(BillBondFormModel model)
        {
            var keyValuePairs = ModelState
                .Where(m => m.Key.Contains(nameof(model.DetailForm)))
                .ToList();

            ModelState[nameof(model.BondNumber)].Errors.Clear();

            foreach (var keyValuePair in keyValuePairs)
            {
                ModelState.Remove(keyValuePair);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.BillBond.UpdateBondSequence(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private void LoadModel(string savedModel, BillBondFormModel model, out bool accountingManualChanged)
        {
            accountingManualChanged = false;

            var loadedModel = LoadSavedModel<BillBondFormModel>(savedModel);

            if (loadedModel == null)
                return;

            if (model.ToAccountingManualId != loadedModel.ToAccountingManualId)
                accountingManualChanged = true;

            model.CanSubmit = loadedModel.CanSubmit;
            model.BillId = loadedModel.BillId;
            model.DetailForm.BillDetailsGrid = loadedModel.DetailForm.BillDetailsGrid;
            model.DetailForm.CostCenterList = loadedModel.DetailForm.CostCenterList;
            model.DetailForm.FromManualForm.Grid = loadedModel.DetailForm.FromManualForm.Grid;
            model.CanClose = loadedModel.CanClose;
            model.Confirm = loadedModel.Confirm;
            model.ToManualForm.Grid = loadedModel.ToManualForm.Grid;
            model.Number = loadedModel.Number;

            model.CanChangeBondSequence = loadedModel.CanChangeBondSequence;
            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;
            model.DetailForm.HistoryGrid = loadedModel.DetailForm.HistoryGrid;
        }
    }
}