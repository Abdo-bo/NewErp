using Almotkaml.HR.Models;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class PositionController : BaseController
    {
        // GET: CostCenter
        public ActionResult Index()
        {
            var model = HumanResource.Position.Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(PositionModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);

            HumanResource.Position.Refresh(model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, form);

        
        }

        private PartialViewResult AjaxIndex(PositionModel model, FormCollection form)
        {
            var editPositionId = IntValue(form["editPositionId"]);
            var deletePositionId = IntValue(form["deletePositionId"]);

            // Select
            if (editPositionId > 0)
                return Select(model, editPositionId);

            // Delete
            if (deletePositionId > 0)
                return Delete(model, deletePositionId);

            // Insert
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (model.PositionId == 0)
            {
                if (!HumanResource.Position.Create(model))
                    return AjaxHumanResourceState("_Form", model);

              



            }

            if (model.PositionId > 0)
            {
                if (!HumanResource.Position.Edit(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            CallRedirect();
            return PartialView("_Form", model);
        }

       


        private PartialViewResult Select(PositionModel model, int editPositionId)
        {
            ModelState.Clear();
            model.PositionId = editPositionId;

            if (!HumanResource.Position.Select(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(PositionModel model, int deletePositionId)
        {
            ModelState.Clear();
            model.PositionId = deletePositionId;

            if (!HumanResource.Position.Delete(model))
                return AjaxHumanResourceState("_Form", model);
            CallRedirect();

            return PartialView("_Form", model);
        }

        private void LoadModel(PositionModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<PositionModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.PositionGrid = loadedModel.PositionGrid;
        }
    }
}