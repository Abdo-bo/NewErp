using Almotkaml.Accounting.Models;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ExternalEntryController : BaseController
    {
        // GET: EntryExternal
        public ActionResult Index()
        {
            var model = Accounting.ExternalEntry.Index();
            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ExternalEntryIndexModel model, string deport, long? reopen, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            if (reopen != null && reopen > 0)
                return Reopen(model, reopen.Value);

            if (deport == null)
                return PartialView("_IndexForm", model);

            if (!Accounting.ExternalEntry.Deport(model))
                return AjaxAccountingState("_IndexForm", model);

            ModelState.Clear();
            return PartialView("_IndexForm", model);
        }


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
        public ActionResult Edit(EntryFormModel model, string deport, string savedModel, string reopen)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, deport, reopen);
        }


        private PartialViewResult ManageRequest(EntryFormModel model, string deport, string reopen)
        {
            Accounting.NewEntry.Refresh(model);

            if (deport != null)
                return Deport(model);

            if (reopen != null)
                return Reopen(model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }


        private PartialViewResult Deport(EntryFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.NewEntry.Deport(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            return PartialView("_Form", model);
        }

        private PartialViewResult Reopen(EntryFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.NewEntry.Reopen(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            return PartialView("_Form", model);
        }

        public PartialViewResult Reopen(ExternalEntryIndexModel indexModel, long id)
        {
            var model = Accounting.NewEntry.Find(id);

            if (model == null)
                return AjaxAccountingState("_Form", new EntryFormModel());

            model.EntryId = id;

            if (!Accounting.NewEntry.Reopen(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();
            return PartialView("_IndexForm", indexModel);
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
            model.CanReopen = loadedModel.CanReopen;

            model.DetailForm.CostCenterList = loadedModel.DetailForm.CostCenterList;
            model.DetailForm.DetailGrid = loadedModel.DetailForm.DetailGrid;
            model.DetailForm.ManualForm.Grid = loadedModel.DetailForm.ManualForm.Grid;
        }

        private void LoadModel(string savedModel, ExternalEntryIndexModel model)
        {
            var loadedModel = LoadSavedModel<ExternalEntryIndexModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;

            model.ExternalEntryGrid = loadedModel.ExternalEntryGrid.Select(r => new ExternalEntryGridRow()
            {
                IsSelected = model.ExternalEntryGrid?.FirstOrDefault(m => m.EntryId == r.EntryId)?.IsSelected ?? false,
                EntryId = r.EntryId,
                Date = r.Date,
                Statement = r.Statement,
                IsDeported = r.IsDeported,
                Type = r.Type,
                Number = r.Number
            })
            .ToList();
        }
    }
}