using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class DeportedEntryController : BaseController
    {
        // GET: DeportedEntry
        public ActionResult Index()
        {
            var model = Accounting.DeportedEntry.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DeportedEntrySearchModel model, string search, string savedModel,FormCollection form)
        {
            LoadModel(model, savedModel);
            
            var redeport = LongValue(form["deleteEntryId"]);
            //ali alherbade 6-5-2019
            if (redeport != null && redeport > 0)
                return Redeport(model,redeport);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(DeportedEntrySearchModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.DeportedEntry.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(DeportedEntrySearchModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<EntryReportModel>(savedModel);

            if (loadedModel == null)
                return;
            model.CanReDeport = loadedModel.CanReDeport;
            model.Grid = loadedModel.Grid;
            model.BankAccountList = loadedModel.BankAccountList;
        }
       // ali alherbade 6-5-2019
        public PartialViewResult Redeport(DeportedEntrySearchModel Model, long id)
        {
            var model = Accounting.NewEntry.Find(id);

            if (model == null)
                return AjaxAccountingState("_Form", new EntryFormModel());

            model.EntryId = id;

            if (!Accounting.ExternalEntry.ReDeport(id))
                return AjaxAccountingState("_Form", model);

            //Model = Accounting.DeportedEntry.Prepare();
            //SuccessNote();
            CallRedirect(true);
            return PartialView("_Form", Model);
        }
    }
}