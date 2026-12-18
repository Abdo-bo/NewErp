using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class SettingController : BaseController
    {
        // GET: Settings
        public ActionResult Index()
        {
            var model = Accounting.Setting.Get();

            if (model == null)
                return AccountingState();

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SettingsModel model, string save, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, save);
        }

        private PartialViewResult AjaxIndex(SettingsModel model, string save)
        {
            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Setting.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();

            return PartialView("_Form", model);
        }

        private void LoadModel(SettingsModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SettingsModel>(savedModel);
            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.AccountingManualGrid = loadedModel.AccountingManualGrid;
        }
    }
}