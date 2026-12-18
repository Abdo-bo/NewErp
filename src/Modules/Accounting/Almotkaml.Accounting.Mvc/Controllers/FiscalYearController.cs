using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class FiscalYearController : BaseController
    {
        public ActionResult Index()
        {
            var model = Accounting.FiscalYear.Prepare();

            if (model == null)
                return AccountingState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(FiscalYearModel model, string savedModel, int? openFiscalYearId, int? closeFiscalYearId, int? deleteFiscalYearId)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, openFiscalYearId, closeFiscalYearId, deleteFiscalYearId);
        }

        private PartialViewResult AjaxIndex(FiscalYearModel model, int? openFiscalYearId, int? closeFiscalYearId, int? deleteFiscalYearId)
        {
            // Close
            if (closeFiscalYearId != null && closeFiscalYearId > 0)
                return Close(model, closeFiscalYearId.Value);

            // Open
            if (openFiscalYearId != null && openFiscalYearId > 0)
                return Open(model, openFiscalYearId.Value);

            // Delete
            if (deleteFiscalYearId != null && deleteFiscalYearId > 0)
                return Delete(model, deleteFiscalYearId.Value);

            // Insert
            if (!ModelState.IsValid)
                return PartialView(model);

            if (model.FiscalYearId == 0)
                if (!Accounting.FiscalYear.Create(model))
                    return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Open(FiscalYearModel model, int fiscalYearId)
        {
            ModelState.Clear();
            model.FiscalYearId = fiscalYearId;

            if (!Accounting.FiscalYear.Open(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();
            return PartialView("_Form", model);
        }
        private PartialViewResult Close(FiscalYearModel model, int fiscalYearId)
        {
            ModelState.Clear();
            model.FiscalYearId = fiscalYearId;

            if (!Accounting.FiscalYear.Close(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();
            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(FiscalYearModel model, int deleteFiscalYearId)
        {
            ModelState.Clear();
            model.FiscalYearId = deleteFiscalYearId;

            if (!Accounting.FiscalYear.Delete(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();
            return PartialView("_Form", model);
        }

        private void LoadModel(FiscalYearModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<FiscalYearModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanDelete = loadedModel.CanDelete;
            model.CanClose = loadedModel.CanClose;
            model.CanOpen = loadedModel.CanOpen;
            model.FiscalYearId = loadedModel.FiscalYearId;
            model.Grid = loadedModel.Grid;
        }
    }
}