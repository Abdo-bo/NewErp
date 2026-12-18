using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class AssetGroupController : BaseController
    {
        // GET: AssetGroup
        public ActionResult Index()
        {
            var model = Accounting.AssetGroup.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // GET: AssetGroup/Create
        public ActionResult Create()
        {
            var model = Accounting.AssetGroup.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: AssetGroup/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AssetGroupFormModel model, string save, string saveField, int? editFieldId, int? deleteFieldId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, saveField, editFieldId, deleteFieldId);
        }

        private PartialViewResult ManageRequest(AssetGroupFormModel model, string save, string saveField, int? editFieldId, int? deleteFieldId)
        {
            Accounting.AssetGroup.Refresh(model);

            if (editFieldId > 0)
                return EditField(model, editFieldId.Value);

            if (deleteFieldId > 0)
                return DeleteField(model, deleteFieldId.Value);

            if (save != null)
                return Save(model);

            if (saveField != null)
                return SaveField(model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult EditField(AssetGroupFormModel model, int value)
        {
            model.FieldForm.AssetGroupFieldId = value;
            ModelState.Clear();

            return !Accounting.AssetGroup.SelectField(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }
        private PartialViewResult DeleteField(AssetGroupFormModel model, int value)
        {
            model.FieldForm.AssetGroupFieldId = value;
            ModelState.Clear();

            return !Accounting.AssetGroup.RemoveField(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }

        private PartialViewResult SaveField(AssetGroupFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.AssetGroup.SaveField(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult Save(AssetGroupFormModel model)
        {
            ClearModelState(typeof(AssetFieldForm), nameof(model.FieldForm));

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.AssetGroup.Save(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            CallRedirect(model.AssetGroupId);
            return PartialView("_Form", model);
        }

        // GET: AssetGroup/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.AssetGroup.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: AssetGroup/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AssetGroupFormModel model, string save, string saveField, string savedModel, int? editFieldId, int? deleteFieldId)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, saveField, editFieldId, deleteFieldId);
        }

        // GET: AssetGroup/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.AssetGroup.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: AssetGroup/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.AssetGroup.Find(id);

            if (!Accounting.AssetGroup.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private void LoadModel(string savedModel, AssetGroupFormModel model)
        {
            var loadedModel = LoadSavedModel<AssetGroupFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.AssetGroupId = loadedModel.AssetGroupId;
            model.CreditAccount.Grid = loadedModel.CreditAccount.Grid;
            model.DebtAccount.Grid = loadedModel.DebtAccount.Grid;
            model.FieldForm.Grid = loadedModel.FieldForm.Grid;
        }
    }
}