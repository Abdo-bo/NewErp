using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class GovernmentCustodyController : BaseController
    {
        // GET: Custody
        public ActionResult Index(PaymentMethod? paymentMethod)
        {
            var model = paymentMethod == null || paymentMethod == 0
                ? Accounting.GovernmentCustody.Index()
                : Accounting.GovernmentCustody.Index(paymentMethod.Value);

            return model == null ? AccountingState() : View(model);
        }

        // GET: Custody/Create
        public ActionResult Create()
        {
            var model = Accounting.GovernmentCustody.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Custody/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GovernmentCustodyFormModel model, FormCollection form, string savedModel, IEnumerable<HttpPostedFileBase> uploadedImages, long? deleteImageId, int? deleteImageIndex)
        {
            bool accountingManualChanged;
            LoadModel(savedModel, model, out accountingManualChanged);

            bool upload;
            bool.TryParse(form["upload"], out upload);

            if (upload)
                return Upload(model, uploadedImages);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, form, accountingManualChanged, deleteImageId, deleteImageIndex);
        }

        private PartialViewResult ManageRequest(GovernmentCustodyFormModel model, FormCollection form, bool accountingManualChanged, long? deleteImageId, int? deleteImageIndex)
        {
            Accounting.GovernmentCustody.Refresh(model, accountingManualChanged);

            if (!string.IsNullOrWhiteSpace(form["save"]))
                return Save(model);

            if (!string.IsNullOrWhiteSpace(form["editDetailId"]))
                return SelectDetail(model, LongValue(form["editDetailId"]));

            if (!string.IsNullOrWhiteSpace(form["deleteDetailId"]))
                return DeleteDetail(model, LongValue(form["deleteDetailId"]));

            if (!string.IsNullOrWhiteSpace(form["close"]))
                return Close(model);

            if (!string.IsNullOrWhiteSpace(form["delete"]))
                return Save(model);
           // CallRedirect();

            if (!string.IsNullOrWhiteSpace(form["changeSequence"]))
                return ChangeSequence(model);

            if (deleteImageId != null)
            {
                if (!Accounting.GovernmentCustody.DeleteImage(deleteImageId.Value))
                    return AjaxAccountingState("_Form", model);

                var imageId = model.ImageIds.FirstOrDefault(i => i == deleteImageId);
                model.ImageIds.Remove(imageId);
            }

            if (deleteImageIndex != null)
            {
                if (model.SavedImages.Count > deleteImageIndex)
                {
                    var image = model.SavedImages[deleteImageIndex.Value];
                    model.SavedImages.Remove(image);
                }
            }

            ModelState.Clear();
            return PartialView("_Form", model);
        }


        private PartialViewResult Save(GovernmentCustodyFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.GovernmentCustody.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.CustodyId);
            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult SelectDetail(GovernmentCustodyFormModel model, long detailId)
        {
            ModelState.Clear();

            model.DetailForm.GovernmentCustodyDetailId = detailId;

            return Accounting.GovernmentCustody.SelectDetail(model)
                ? PartialView("_Form", model)
                : AjaxAccountingState("_Form", model);
        }
        private PartialViewResult DeleteDetail(GovernmentCustodyFormModel model, long detailId)
        {
            ModelState.Clear();

            model.DetailForm.GovernmentCustodyDetailId = detailId;

            return Accounting.GovernmentCustody.DeleteDtail(model)
                ? PartialView("_Form", model)
                : AjaxAccountingState("_Form", model);
        }

        // GET: Custody/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.GovernmentCustody.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Custody/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GovernmentCustodyFormModel model, FormCollection form, string savedModel, IEnumerable<HttpPostedFileBase> uploadedImages, long? deleteImageId, int? deleteImageIndex)
        {
            bool accountingManualChanged;
            LoadModel(savedModel, model, out accountingManualChanged);

            bool upload;
            bool.TryParse(form["upload"], out upload);

            if (upload)
                return Upload(model, uploadedImages);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, form, accountingManualChanged, deleteImageId, deleteImageIndex);
        }

        private PartialViewResult Upload(GovernmentCustodyFormModel model, IEnumerable<HttpPostedFileBase> uploadedImages)
        {
            Accounting.GovernmentCustody.Refresh(model);

            if (uploadedImages != null)
            {
                var images = uploadedImages as IList<HttpPostedFileBase> ?? uploadedImages.ToList();
                if (images.Any())
                {
                    ModelState.Clear();
                    foreach (var image in images)
                    {
                        var stream = new MemoryStream();
                        image.InputStream.CopyTo(stream);
                        model.SavedImages.Add(stream.ToArray());
                    }
                }
            }
            ModelState.Clear();
            return PartialView("_Form", model);
        }
        public ActionResult GetImage(int id)
        {
            var imageData = Accounting.GovernmentCustody.LoadImage(id);

            if (imageData == null || imageData.Length == 0)
                return new EmptyResult();

            return File(imageData, "image/jpg");
        }


        // GET: Custody/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.GovernmentCustody.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Custody/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.GovernmentCustody.Find(id);

            if (!Accounting.GovernmentCustody.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Close(GovernmentCustodyFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.GovernmentCustody.Close(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            TempData["GoToExternalEntries"] = true;
            return PartialView("_Form", model);
        }

        public ActionResult Close(long id)
        {
            var model = Accounting.GovernmentCustody.Find(id);

            if (model == null)
                return AccountingState();

            model.CustodyId = id;

            if (!Accounting.GovernmentCustody.Close(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult ChangeSequence(GovernmentCustodyFormModel model)
        {
            ModelState[nameof(model.BondNumber)].Errors.Clear();

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.GovernmentCustody.UpdateBondSequence(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private void LoadModel(string savedModel, GovernmentCustodyFormModel model, out bool accountingManualChanged)
        {
            accountingManualChanged = false;

            var loadedModel = LoadSavedModel<GovernmentCustodyFormModel>(savedModel);

            if (loadedModel == null)
                return;

            if (model.CreditAccountId != loadedModel.CreditAccountId)
                accountingManualChanged = true;

            model.CanSubmit = loadedModel.CanSubmit;
            model.Confirm = loadedModel.Confirm;
            model.CustodyId = loadedModel.CustodyId;
            model.CostCenterList = loadedModel.CostCenterList;
            model.CanClose = loadedModel.CanClose;
            model.Number = loadedModel.Number;
            model.FundBook = loadedModel.FundBook;

            model.CanChangeBondSequence = loadedModel.CanChangeBondSequence;
            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;

            model.AccountingManualList = loadedModel.AccountingManualList;
            model.Branch = loadedModel.Branch;
            model.Division = loadedModel.Division;

            model.CreditForm.Grid = loadedModel.CreditForm.Grid;
            model.CreditForm.SingleAnalyticalLevel = loadedModel.CreditForm.SingleAnalyticalLevel;

            model.CustodyManualForm.Grid = loadedModel.CustodyManualForm.Grid;
            model.CustodyManualForm.SingleAnalyticalLevel = loadedModel.CustodyManualForm.SingleAnalyticalLevel;

            model.DetailForm.AuthorizationList = loadedModel.DetailForm.AuthorizationList;
            model.DetailForm.DebtManualForm.Grid = loadedModel.DetailForm.DebtManualForm.Grid;
            model.DetailForm.DebtManualForm.SingleAnalyticalLevel = loadedModel.DetailForm.DebtManualForm.SingleAnalyticalLevel;
            model.DetailForm.DetailsGrid = loadedModel.DetailForm.DetailsGrid;

            model.FakeManualForm.Grid = loadedModel.FakeManualForm.Grid;
            model.FakeManualForm.SingleAnalyticalLevel = loadedModel.FakeManualForm.SingleAnalyticalLevel;

            // on change method , reset creditId
            if (model.GrandManualId <= 0)
                model.FakeManualForm.AccountingManualId = 0;

            // on change method , reset creditId
            if (model.CustodyType == CustodyType.Close)
                model.PaymentMethod = null;

            // on change method , reset creditId
            if (model.PaymentMethod != loadedModel.PaymentMethod)
                model.CreditForm.AccountingManualId = 0;

            // on change method , reset creditId
            if (model.CustodyType != loadedModel.CustodyType)
            {
                model.CreditForm.AccountingManualId = 0;
                model.PaymentMethod = PaymentMethod.Bond;
            }

            // on change method , reset creditId
            if (model.DetailForm.GrandManualId == 0)
            {
                model.DetailForm.AuthorizationId = 0;
                model.DetailForm.DebtManualForm.AccountingManualId = 0;
            }

            model.ImageIds = loadedModel.ImageIds;
            model.SavedImages = loadedModel.SavedImages;
        }
    }
}