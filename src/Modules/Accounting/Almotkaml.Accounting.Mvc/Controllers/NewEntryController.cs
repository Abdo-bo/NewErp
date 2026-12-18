using Almotkaml.Accounting.Models;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class NewEntryController : BaseController
    {
        // GET: Entry
        public ActionResult Index()
        {
            var model = Accounting.NewEntry.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EntryIndexModel model, string deport, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            if (deport == null)
                return PartialView("_IndexForm", model);

            if (!Accounting.NewEntry.Deport(model))
                return AjaxAccountingState("_IndexForm", model);

            ModelState.Clear();
            return PartialView("_IndexForm", model);
        }

        // GET: Entry/Create
        public ActionResult Create()
        {
            var model = Accounting.NewEntry.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EntryFormModel model, string save, string deport, long? editDetailId, long? deleteDetailId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, deport, editDetailId, deleteDetailId);
        }

        private PartialViewResult ManageRequest(EntryFormModel model, string save, string deport, long? editDetailId, long? deleteDetailId)
        {
            Accounting.NewEntry.Refresh(model);

            if (editDetailId > 0)
                return EditDetail(model, editDetailId.Value);

            if (deleteDetailId > 0)
                return DeleteDetail(model, deleteDetailId.Value);

            if (save != null)
                return Save(model);

            if (deport != null)
                return Deport(model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult EditDetail(EntryFormModel model, long value)
        {
            model.DetailForm.EntryDetailId = value;
            ModelState.Clear();

            return !Accounting.NewEntry.SelectDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }
        private PartialViewResult DeleteDetail(EntryFormModel model, long value)
        {
            model.DetailForm.EntryDetailId = value;
            ModelState.Clear();

            return !Accounting.NewEntry.DeleteDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }

        private PartialViewResult Save(EntryFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.NewEntry.Save(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            CallRedirect(model.EntryId);
            return PartialView("_Form", model);
        }

        // GET: Entry/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.NewEntry.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EntryFormModel model, string save, string deport, string savedModel, long? editDetailId, long? deleteDetailId)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, deport, editDetailId, deleteDetailId);
        }

        // GET: Entry/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.NewEntry.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.NewEntry.Find(id);

            if (!Accounting.NewEntry.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Deport(EntryFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.NewEntry.Deport(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            return PartialView("_Form", model);
        }

        private void LoadModel(string savedModel, EntryFormModel model)
        {
            var loadedModel = LoadSavedModel<EntryFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.CanDeport = loadedModel.CanDeport;
            model.Confirm = loadedModel.Confirm;
            model.Number = loadedModel.Number;
            model.EntryId = loadedModel.EntryId;

            model.DetailForm.CostCenterList = loadedModel.DetailForm.CostCenterList;
            model.DetailForm.DetailGrid = loadedModel.DetailForm.DetailGrid;
            model.DetailForm.ManualForm.Grid = loadedModel.DetailForm.ManualForm.Grid;
        }
        private void LoadModel(string savedModel, EntryIndexModel model)
        {
            var loadedModel = LoadSavedModel<EntryIndexModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;
            model.CanCreate = loadedModel.CanCreate;
            model.CanDelete = loadedModel.CanDelete;
            model.CanEdit = loadedModel.CanEdit;

            model.EntryGrid = loadedModel.EntryGrid.Select(r => new EntryGridRow()
            {
                IsSelected = model.EntryGrid.FirstOrDefault(m => m.EntryId == r.EntryId)?.IsSelected ?? false,
                Number = r.Number,
                EntryId = r.EntryId,
                Credit = r.Credit,
                Debt = r.Debt,
                Date = r.Date,
                Statement = r.Statement,
                IsDeported = r.IsDeported
            })
            .ToList();
        }
    }
}