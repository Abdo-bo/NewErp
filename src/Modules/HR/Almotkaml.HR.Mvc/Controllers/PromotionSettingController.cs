using Almotkaml.HR.Models;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class PromotionSettingController : BaseController
    {
        // GET: VacationType
        public ActionResult Index()
        {
            var model = HumanResource.PromotionSetting .Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(PromotionSettingModel model, string savedModel, FormCollection form)
        {
            LoadModel(model, savedModel);

            HumanResource.PromotionSetting .Refresh(model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, form);
        }

        private PartialViewResult AjaxIndex(PromotionSettingModel model, FormCollection form)
        {
            var editPromotionSettingId = IntValue(form["editPromotionSettingId"]);
            var deletePromotionSettingId = IntValue(form["deletePromotionSettingId"]);
            // Select
            if (editPromotionSettingId > 0)
                return Select(model, editPromotionSettingId);

            // Delete
            if (deletePromotionSettingId > 0)
                return Delete(model, deletePromotionSettingId);

            // Insert
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (model.PromotionSettingId == 0)
            {
                if (!HumanResource.PromotionSetting .Create(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            if (model.PromotionSettingId  > 0)
            {
                if (!HumanResource.PromotionSetting .Edit(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            CallRedirect();
            return PartialView("_Form", model);
        }
        private PartialViewResult Select(PromotionSettingModel model, int editPromotionSettingId)
        {
            ModelState.Clear();
            model.PromotionSettingId = editPromotionSettingId;

            if (!HumanResource.PromotionSetting .Select(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(PromotionSettingModel model, int deletePromotionSettingId)
        {
            ModelState.Clear();
            model.PromotionSettingId = deletePromotionSettingId;

            if (!HumanResource.PromotionSetting .Delete(model))
                return AjaxHumanResourceState("_Form", model);
            CallRedirect();
            return PartialView("_Form", model);
        }

        private void LoadModel(PromotionSettingModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<PromotionSettingModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.Grid = loadedModel.Grid;
        }
    }
}