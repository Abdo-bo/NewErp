using Almotkaml.HR.Models;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class TransferHistoryController : BaseController
    {
        // GET: TransferHistory
        public ActionResult Index()
        {
            var model = HumanResource.TransferHistory.Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(TransferHistoryModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);

            HumanResource.TransferHistory.Refresh(model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, form);
        }

        private PartialViewResult AjaxIndex(TransferHistoryModel model, FormCollection form)
        {
            var editTransferHistoryId = IntValue(form["editTransferHistoryId"]);
            var deleteTransferHistoryId = IntValue(form["deleteTransferHistoryId"]);

            // Select
            if (editTransferHistoryId > 0)
                return Select(model, editTransferHistoryId);

            // Delete
            if (deleteTransferHistoryId > 0)
                return Delete(model, deleteTransferHistoryId);

            // Insert
            if (form["save"] == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (model.TransferHistoryId == 0)
            {
                if (!HumanResource.TransferHistory.Create(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            if (model.TransferHistoryId > 0)
            {
                if (!HumanResource.TransferHistory.Edit(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            ModelState.Clear();
            //CallRedirect();
            return PartialView("_Form", model);
        }
        private PartialViewResult Select(TransferHistoryModel model, int editTransferHistoryId)
        {
            ModelState.Clear();
            model.TransferHistoryId = editTransferHistoryId;

            if (!HumanResource.TransferHistory.Select(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(TransferHistoryModel model, int deleteTransferHistoryId)
        {
            ModelState.Clear();
            model.TransferHistoryId = deleteTransferHistoryId;

            if (!HumanResource.TransferHistory.Delete(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(TransferHistoryModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<TransferHistoryModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.TransferHistoryGrid = loadedModel.TransferHistoryGrid;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
 
        }
    }
}
