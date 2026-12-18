using System.Net;
using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ClosedReceiptController : BaseController
    {
      
        public ActionResult Index()
        {
            var model = Accounting.ClosedReceipt.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ClosedReceiptModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            //if (!Request.IsAjaxRequest())
            //    return DetailReport(model);

            //return AjaxNotWorking();

            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(ClosedReceiptModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.ClosedReceipt.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        public ActionResult Edit(long id, DocumentType type)
        {
            switch (type)
            {
                case DocumentType.Cash:
                {
                    var model = Accounting.ReceiptCash.Find(id);

                    return model == null ? AccountingState() : View("ReceiptCash", model);
                }
                case DocumentType.Bond:
                {
                    var model = Accounting.ReceiptBond.Find(id);

                    return model == null ? AccountingState() : View("ReceiptBond", model);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }
        public ActionResult ReceiptCash(long id) => Edit(id, DocumentType.Cash);
        public ActionResult ReceiptBond(long id) => Edit(id, DocumentType.Bond);
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReceiptCash(long id, string reopen, string deport)
        {
            var model = Accounting.ReceiptCash.Find(id);

            if (model == null)
                return AccountingState();

            //if (reopen != null)
            //{
            //    if (!Accounting.ReceiptCash.Reopen(model))
            //        return AccountingState(model);
            //}
            //if (deport != null)
            //{
            //    if (!Accounting.ReceiptCash.Deport(model))
            //        return AccountingState(model);
            //}

            ModelState.Clear();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReceiptBond(long id, string reopen, string deport)
        {
            var model = Accounting.ReceiptBond.Find(id);

            if (model == null)
                return AccountingState();

            //if (reopen != null)
            //{
            //    if (!Accounting.ReceiptBond.Reopen(model))
            //        return AccountingState(model);
            //}
            //if (deport != null)
            //{
            //    if (!Accounting.ReceiptBond.Deport(model))
            //        return AccountingState(model);
            //}

            return RedirectToAction("Index");
        }

        private void LoadModel(ClosedReceiptModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<ClosedReceiptModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }


    }
}