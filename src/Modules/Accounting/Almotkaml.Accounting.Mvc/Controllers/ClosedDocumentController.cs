using System.Net;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ClosedDocumentController : BaseController
    {
        // GET: ClosedDocument
        //public ActionResult Index()
        //{
        //    var model = Accounting.ClosedDocument.Index();
        //    if (model == null)
        //        return AccountingState();

        //    return View(model);
        //}

        public ActionResult Edit(long id, EntryType type)
        {
            switch (type)
            {
                case EntryType.BillCash:
                    {
                        var model = Accounting.BillCash.Find(id);

                        return model == null ? AccountingState() : View("BillCash", model);
                    }
                case EntryType.BillBond:
                    {
                        var model = Accounting.BillBond.Find(id);

                        return model == null ? AccountingState() : View("BillBond", model);
                    }
                case EntryType.ReceiptCash:
                    {
                        var model = Accounting.ReceiptCash.Find(id);

                        return model == null ? AccountingState() : View("ReceiptCash", model);
                    }
                case EntryType.ReceiptBond:
                    {
                        var model = Accounting.ReceiptBond.Find(id);

                        return model == null ? AccountingState() : View("ReceiptBond", model);
                    }
            }

            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }

        public ActionResult BillCash(long id) => Edit(id, EntryType.BillCash);
        public ActionResult BillBond(long id) => Edit(id, EntryType.BillBond);
        public ActionResult ReceiptCash(long id) => Edit(id, EntryType.ReceiptCash);
        public ActionResult ReceiptBond(long id) => Edit(id, EntryType.ReceiptBond);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BillCash(long id, string reopen, string deport)
        {
            var model = Accounting.BillCash.Find(id);

            if (model == null)
                return AccountingState();

            if (reopen != null)
            {
                if (!Accounting.BillCash.Reopen(model))
                    return AccountingState(model);
            }
            if (deport != null)
            {
                if (!Accounting.BillCash.Deport(model))
                    return AccountingState(model);
            }

            ModelState.Clear();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BillBond(long id, string reopen, string deport)
        {
            var model = Accounting.BillBond.Find(id);

            if (model == null)
                return AccountingState();

            if (reopen != null)
            {
                if (!Accounting.BillBond.Reopen(model))
                    return AccountingState(model);
            }
            if (deport != null)
            {
                if (!Accounting.BillBond.Deport(model))
                    return AccountingState(model);
            }

            return RedirectToAction("BillBond");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReceiptCash(long id, string reopen, string deport)
        {
            var model = Accounting.ReceiptCash.Find(id);

            if (model == null)
                return AccountingState();

            if (reopen != null)
            {
                if (!Accounting.ReceiptCash.Reopen(model))
                    return AccountingState(model);
            }
            if (deport != null)
            {
                if (!Accounting.ReceiptCash.Deport(model))
                    return AccountingState(model);
            }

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

            if (reopen != null)
            {
                if (!Accounting.ReceiptBond.Reopen(model))
                    return AccountingState(model);
            }
            if (deport != null)
            {
                if (!Accounting.ReceiptBond.Deport(model))
                    return AccountingState(model);
            }

            ModelState.Clear();
            return View(model);
        }

    }
}