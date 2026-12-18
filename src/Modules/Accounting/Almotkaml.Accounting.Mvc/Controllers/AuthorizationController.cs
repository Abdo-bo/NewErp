using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class AuthorizationController : BaseController
    {
        // GET: Authorizations
        public ActionResult Index()
        {
            var model = Accounting.Authorization.View();

            if (model == null)
                return AccountingState();

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AuthorizationModel model, string save, string addColumn, int? removeColumn, int? delete, int? deleteBase, string savedModel)
        {
            bool baseAccountChanged;
            LoadModel(model, savedModel, out baseAccountChanged);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, save, addColumn, removeColumn, delete, deleteBase, baseAccountChanged);
        }

        private PartialViewResult AjaxIndex(AuthorizationModel model, string save, string addColumn, int? removeColumn, int? delete, int? deleteBase, bool baseAccountChanged)
        {
            if (baseAccountChanged)
            {
                ModelState.Clear();
                if (!Accounting.Authorization.ChangeBaseAccount(model))
                    return AjaxAccountingState("_Form", model);
            }

            if (addColumn != null)
            {
                ModelState.Clear();
                if (!Accounting.Authorization.AddColumn(model))
                    return AjaxAccountingState("_Form", model);
            }

            if (removeColumn != null || delete != null || deleteBase != null)
            {
                model.BaseAuthorizationRemove = deleteBase != null && deleteBase > 0;
                model.AuthorizationIdToBeRemoved = delete.GetValueOrDefault();
                model.IndexToBeRemoved = removeColumn.GetValueOrDefault();
                ModelState.Clear();
                if (!Accounting.Authorization.RemoveColumn(model))
                    return AjaxAccountingState("_Form", model);
            }

            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Authorization.Save(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(AuthorizationModel model, string savedModel, out bool baseAccountChanged)
        {
            baseAccountChanged = false;
            var loadedModel = LoadSavedModel<AuthorizationModel>(savedModel);
            if (loadedModel == null)
                return;

            baseAccountChanged = model.BaseAccountId != loadedModel.BaseAccountId;
            model.BaseAccounts = loadedModel.BaseAccounts;
            model.CanDelete = loadedModel.CanDelete;
            model.CanSave = loadedModel.CanSave;
            model.Year = loadedModel.Year;
            model.CanChangeBaseAccount = loadedModel.CanChangeBaseAccount;
            model.Confirm = loadedModel.Confirm;
        }
    }
}