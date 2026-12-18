using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class AccountingLevelController : BaseController
    {
        public ActionResult Index()
        {
            var model = Accounting.AccountingLevel.Prepare();

            if (model == null)
                return AccountingState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AccountingLevelModel model, string savedModel, short? editAccountingLevelId, short? deleteAccountingLevelId)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, editAccountingLevelId, deleteAccountingLevelId);
        }

        private PartialViewResult AjaxIndex(AccountingLevelModel model, short? editAccountingLevelId, short? deleteAccountingLevelId)
        {
            // Select
            if (editAccountingLevelId != null && editAccountingLevelId > 0)
                return Select(model, editAccountingLevelId.Value);

            // Delete
            if (deleteAccountingLevelId != null && deleteAccountingLevelId > 0)
                return Delete(model, deleteAccountingLevelId.Value);

            // Insert
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (model.AccountingLevelId == 0)
            {
                if (!Accounting.AccountingLevel.Create(model))
                    return AjaxAccountingState("_Form", model);
            }
            else
            {
                if (!Accounting.AccountingLevel.Edit(model))
                    return AjaxAccountingState("_Form", model);
            }

            ModelState.Clear();
            CallRedirect();
            return PartialView("_Form", model);
        }

        private PartialViewResult Select(AccountingLevelModel model, short accountingLevelId)
        {
            ModelState.Clear();
            model.AccountingLevelId = accountingLevelId;

            if (!Accounting.AccountingLevel.Select(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(AccountingLevelModel model, short deleteAccountingLevelId)
        {
            ModelState.Clear();
            model.AccountingLevelId = deleteAccountingLevelId;

            if (!Accounting.AccountingLevel.Delete(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();
            return PartialView("_Form", model);
        }

        private void LoadModel(AccountingLevelModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AccountingLevelModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.AccountingLevelId = loadedModel.AccountingLevelId;
            model.Grid = loadedModel.Grid;
            model.Confirm = loadedModel.Confirm;
        }
    }
}