using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ClosingEntryController : BaseController
    {
        // GET: DeportedEntry
        public ActionResult Index()
        {
            var model = Accounting.ClosingEntry.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EntryIndexModel model, string save, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            if (Request.IsAjaxRequest())
                return AjaxIndex(model, save);

            if (!ModelState.IsValid)
                return View(model);

            return View(model);
        }

        private PartialViewResult AjaxIndex(EntryIndexModel model, string save)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            //if (search != null)
            //{
            //    if (!Accounting.NewEntry.Search(model))
            //        AjaxAccountingState("_Form", model);
            //}

            if (save != null)
            {
                if (!Accounting.ClosingEntry.Save(model))
                    AjaxAccountingState("_Form", model);

                model = Accounting.ClosingEntry.Prepare();
            }

            return PartialView("_Form", model);
        }

        private void LoadModel(EntryIndexModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<EntryIndexModel>(savedModel);

            if (loadedModel == null)
                return;

            model.EntryGrid = loadedModel.EntryGrid;
        }

    }
}