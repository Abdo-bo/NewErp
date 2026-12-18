using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class GovernmentSalariesBillController : BaseController
    {
        // GET: Bill
        public ActionResult Index()
        {
            var model = Accounting.GovernmentBill.SalariesBillIndex();


            return model == null ? AccountingState() : View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(GovernmentBillIndexModel model, string search)
        {

            return View(model);
        }
       
        public ActionResult ViewBill(int id)
        {
            var model = Accounting.GovernmentBill.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ViewBill(GovernmentBillFormModel model, FormCollection form, string savedModel, IEnumerable<HttpPostedFileBase> uploadedImages, long? deleteImageId, int? deleteImageIndex)
        {
            if (!string.IsNullOrWhiteSpace(form["Aproval"]))
                return Approve(model.BillId);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return View(model);
        }
        
        public ActionResult Delete(int id)
        {
            var model = Accounting.GovernmentBill.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.GovernmentBill.Find(id);

            if (!Accounting.GovernmentBill.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }
        
        public ActionResult Approve(long id)
        {
            var model = Accounting.GovernmentBill.Find(id);

            if (model == null)
                return AccountingState();

            model.BillId = id;

            if (!Accounting.GovernmentBill.SalariesBillApprove(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();

            TempData["GoToGovernmentBill"] = true;

            return RedirectToAction(nameof(Index));
        }

    }
}