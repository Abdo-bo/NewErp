using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class CostCenterController : BaseController
    {
        // GET: CostCenter
        public ActionResult Index()
        {
            var model = Accounting.CostCenter.Index(); // NullReferenceException
            if (model == null)
                return AccountingState();

            return View(model);
        }

        // GET: CostCenter/Create
        public ActionResult Create()
        {
            var model = Accounting.CostCenter.Prepare();

            if (model == null)
                return AccountingState();

            SaveModel(model);

            return View(model);
        }

        // POST: CostCenter/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CostCenterFormModel model, string save)
        {
            Accounting.CostCenter.Refresh(model);

            if (Request.IsAjaxRequest())
                return AjaxCreate(model, save);

            if (save != null)
            {
                if (!ModelState.IsValid)
                    return View(model);

                if (!Accounting.CostCenter.Create(model))
                    return AccountingState(model);
            }

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult AjaxCreate(CostCenterFormModel model, string save)
        {
            if (save != null)
            {
                if (!ModelState.IsValid)
                    return PartialView("_Form", model);

                if (!Accounting.CostCenter.Create(model))
                    AjaxAccountingState("_Form", model);
            }

            //if (!ModelState.IsValid)
            //    return PartialView("_Form", model);

            //if (!Accounting.CostCenter.Create(model))
            //    AjaxAccountingState(model, "_Form");

            CallRedirect();

            return PartialView("_Form", model);
        }

        // GET: CostCenter/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.CostCenter.Find(id);

            if (model == null)
                return AccountingState();

            SaveModel(model);

            return View("Edit", model);
        }

        // POST: CostCenter/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CostCenterFormModel model, string save)
        {
            Accounting.CostCenter.Refresh(model);

            if (Request.IsAjaxRequest())
                return AjaxEdit(id, model, save);

            if (save != null)
            {
                if (!ModelState.IsValid)
                    return View("Edit", model);

                if (!Accounting.CostCenter.Edit(id, model))
                    return AccountingState(model);
            }
            SuccessNote();

            return RedirectToAction(nameof(Index));
        }
        private PartialViewResult AjaxEdit(int id, CostCenterFormModel model, string save)
        {
            if (save != null)
            {
                if (!ModelState.IsValid)
                    return PartialView("_Form", model);

                if (!Accounting.CostCenter.Edit(id, model))
                    AjaxAccountingState("_Form", model);
            }

            CallRedirect();

            return PartialView("_Form", model);
        }
        // GET: CostCenter/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.CostCenter.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: CostCenter/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.CostCenter.Find(id);

            if (!Accounting.CostCenter.Delete(id, model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }
    }
}