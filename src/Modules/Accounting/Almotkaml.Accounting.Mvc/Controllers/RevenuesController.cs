using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.ViewModels;
using OfficeOpenXml;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class RevenuesController : BaseController
    {
        public ActionResult Index(int? id)
        {
            var model = id == null
                ? Accounting.Revenues.Prepare()
                : Accounting.Revenues.Index(id.Value);
            //var model = Accounting.Revenues.Prepare();

            if (model == null)
                return AccountingState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(RevenuesModel model, string save, string savedModel, int? editRevenuesId, int? deleteRevenueId, string import, HttpPostedFileBase file)
        {
            LoadModel(model, savedModel);

            //if (!string.IsNullOrWhiteSpace(import) && model.BankAccountId > 0)
            //    return Import(model, file,savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, save, editRevenuesId, deleteRevenueId);
        }

        private PartialViewResult AjaxIndex(RevenuesModel model, string save, int? editRevenuesId, int? deleteRevenueId)
        {
            Accounting.Revenues.Refresh(model);

            // Select
            if (editRevenuesId != null && editRevenuesId > 0)
                return Select(model, editRevenuesId.Value);

            // Delete
            if (deleteRevenueId != null && deleteRevenueId > 0)
                return Delete(model, deleteRevenueId.Value);

            if (string.IsNullOrWhiteSpace(save))
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            // Insert
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Revenues.Save(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            CallRedirect(model.BankAccountId);
            return PartialView("_Form", model);
        }
        public ActionResult Close(int id)
        {

            if (id <= 0)
                return AccountingState();
            
            if (!Accounting.Revenues.Close(id))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Select(RevenuesModel model, int RevenuesId)
        {
            ModelState.Clear();
            model.RevenueId = RevenuesId;

            if (!Accounting.Revenues.Select(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(RevenuesModel model, int deleteRevenuesId)
        {
            ModelState.Clear();
            model.RevenueId = deleteRevenuesId;

            if (!Accounting.Revenues.Delete(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.BankAccountId);
            return PartialView("_Form", model);
        }

        private void LoadModel(RevenuesModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<RevenuesModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.CanClose = loadedModel.CanClose;
            model.RevenueId = loadedModel.RevenueId;
            model.RevenuesGrid = loadedModel.RevenuesGrid;
            model.BankAccountList = loadedModel.BankAccountList;
            model.CreditManualForm.Grid = loadedModel.CreditManualForm.Grid;
            model.CreditManualForm.SingleAnalyticalLevel = loadedModel.CreditManualForm.SingleAnalyticalLevel;

        }



    }
}