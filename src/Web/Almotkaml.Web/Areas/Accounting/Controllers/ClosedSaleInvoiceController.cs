using Almotkaml.Accounting.Models;
using System.Net;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ClosedSaleInvoiceController : BaseController
    {
        public ActionResult Index()
        {
            var model = Accounting.ClosedSaleInvoice.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ClosedSaleInvoiceModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);
            //if (!Request.IsAjaxRequest())
            //    return DetailReport(model);
           
            //return AjaxNotWorking();
            //   if (!string.IsNullOrWhiteSpace(form["search"]))   
            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(ClosedSaleInvoiceModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.ClosedSaleInvoice.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        public ActionResult Edit(long id, DocumentType type)
        {

            var model = Accounting.SaleInvoice.Find(id);

            return model == null ? AccountingState() : View("ClosedSale", model);

            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }
        public ActionResult GovernmentBill(long id) => Edit(id, DocumentType.All);

        private void LoadModel(ClosedSaleInvoiceModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<ClosedSaleInvoiceModel>(savedModel);

            if (loadedModel == null)
                return;
            if(model.Type == DocumentType.Bond) {  model.BankAccountList = loadedModel.BankAccountList; }
          
            model.Grid = loadedModel.Grid;
        }
    }
}