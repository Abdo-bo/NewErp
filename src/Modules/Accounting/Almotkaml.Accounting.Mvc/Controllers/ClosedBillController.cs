using Almotkaml.Accounting.Models;
using System.Net;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ClosedBillController : BaseController
    {
        public ActionResult Index()
        {
            var model = Accounting.ClosedBill.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ClosedBillModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);
            //if (!Request.IsAjaxRequest())
            //    return DetailReport(model);
           
            //return AjaxNotWorking();
            //   if (!string.IsNullOrWhiteSpace(form["search"]))   
            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(ClosedBillModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.ClosedBill.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        public ActionResult Edit(long id, DocumentType type)
        {
            var settings = (ISettings)ViewBag.SettingsModel;
            if (settings.GovernmentShapeBill)
            {
                var model = Accounting.GovernmentBill.Find(id);
                return model == null ? AccountingState() : View("GovernmentBill", model);
            }

            switch (type)
            {
                case DocumentType.Cash:
                    {
                        var model = Accounting.BillCash.Find(id);

                        return model == null ? AccountingState() : View("BillCash", model);
                    }
                case DocumentType.Bond:
                    {
                        var model = Accounting.BillBond.Find(id);

                        return model == null ? AccountingState() : View("BillBond", model);
                    }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }
        public ActionResult BillCash(long id) => Edit(id, DocumentType.Cash);
        public ActionResult BillBond(long id) => Edit(id, DocumentType.Bond);
        public ActionResult GovernmentBill(long id) => Edit(id, DocumentType.All);

        private void LoadModel(ClosedBillModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<ClosedBillModel>(savedModel);

            if (loadedModel == null)
                return;
            if(model.Type == DocumentType.Bond) {  model.BankAccountList = loadedModel.BankAccountList; }
          
            model.Grid = loadedModel.Grid;
        }
    }
}