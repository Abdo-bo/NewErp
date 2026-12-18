using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ClosedCustodyController : BaseController
    {
        public ActionResult Index()
        {
            var model = Accounting.ClosedCustody.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ClosedCustodyModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            //if (!Request.IsAjaxRequest())
            //    return DetailReport(model);

            //return AjaxNotWorking();

            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(ClosedCustodyModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.ClosedCustody.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        public ActionResult Edit(long id)
        {
            var settings = (ISettings)ViewBag.SettingsModel;
            if (settings.GovernmentShapeBill)
            {
                var model = Accounting.GovernmentCustody.Find(id);
                return model == null ? AccountingState() : View("GovermentCustody", model);
            }
            var models = Accounting.Custody.Find(id);
            return models == null ? AccountingState() : View("Custody", models);
            //var model = Accounting.Custody.Find(id);

            //return model == null ? AccountingState() : View("Custody", model);
        }
        public ActionResult Custody(long id) => Edit(id);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Custody(long id, string reopen, string deport)
        {
            var model = Accounting.Custody.Find(id);

            if (model == null)
                return AccountingState();

            ModelState.Clear();
            return View(model);
        }

        private void LoadModel(ClosedCustodyModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<ClosedCustodyModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }
    }
}
