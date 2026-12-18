using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class GovernmentBillController : BaseController
    {
        // GET: Bill
        public ActionResult Index(PaymentMethod? paymentMethod)
        {
            var model = paymentMethod == null || paymentMethod == 0
                ? Accounting.GovernmentBill.Index()
                : Accounting.GovernmentBill.Index(paymentMethod.Value);


            return model == null ? AccountingState() : View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(GovernmentBillIndexModel model, string search)
        {

            return View(model);
        }
        // GET: Bill

        public ActionResult ApprovalIndex(ApprovementType? approvementType)
        {
            var model = approvementType == null || approvementType == 0
                ? Accounting.GovernmentBill.Index()
                : Accounting.GovernmentBill.Index(approvementType.Value);


            return model == null ? AccountingState() : View(model);
        }

        // GET: Bill/Create
        public ActionResult Create()
        {
            var model = Accounting.GovernmentBill.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Bill/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GovernmentBillFormModel model, FormCollection form, string savedModel, IEnumerable<HttpPostedFileBase> uploadedImages, long? deleteImageId, int? deleteImageIndex)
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

        private PartialViewResult ManageRequest(GovernmentBillFormModel model, FormCollection form, bool accountingManualChanged, long? deleteImageId, int? deleteImageIndex)
        {
            Accounting.GovernmentBill.Refresh(model, accountingManualChanged);

            if (!string.IsNullOrWhiteSpace(form["save"]))
                return Save(model);

            if (!string.IsNullOrWhiteSpace(form["close"]))
                return Close(model);

            if (!string.IsNullOrWhiteSpace(form["editDetailId"]))
                return SelectDetail(model, IntValue(form["editDetailId"]));

            if (!string.IsNullOrWhiteSpace(form["deleteDetailId"]))
                return DeleteDetail(model, IntValue(form["deleteDetailId"]));

            // add by ali alherbade 4-7-2019
            // اعتماد المدير
            if (!string.IsNullOrWhiteSpace(form["Aproval"]))
                return adminApproval(model.BillId, ApprovementType.adminApproval);
            // اعتماد المراجع
            if (!string.IsNullOrWhiteSpace(form["referencesApproval"]))
                return adminApproval(model.BillId, ApprovementType.referencesApproval);
            // اعتماد الخزينة
            if (!string.IsNullOrWhiteSpace(form["treasuryApproval"]))
                return adminApproval(model.BillId, ApprovementType.treasuryApproval);

            // update by ali alherbade 12-10-2019
            // اعتماد المدير الغاء
            if (!string.IsNullOrWhiteSpace(form["rejectedAproval"]))
                return rejected(model.BillId, ApprovementType.adminApproval, model.RejectedReason);
            // اعتماد المراجع الغاء
            if (!string.IsNullOrWhiteSpace(form["rejectedReferencesApproval"]))
                return rejected(model.BillId, ApprovementType.referencesApproval, model.RejectedReason);
            // اعتماد الخزينة الغاء
            if (!string.IsNullOrWhiteSpace(form["rejectedTreasuryApproval"]))
                return rejected(model.BillId, ApprovementType.treasuryApproval, model.RejectedReason);
            // end
            //إلغاء الصك
            if (!string.IsNullOrWhiteSpace(form["delete"]))
            {
                model.Confirm = true;
                return Save(model);
            }
            //  return Save(model);
            //CallRedirect(model.BillId);

            if (!string.IsNullOrWhiteSpace(form["changeSequence"]))
                return ChangeSequence(model);


            if (deleteImageId != null)
            {
                if (!Accounting.GovernmentBill.DeleteImage(deleteImageId.Value))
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
            // CallRedirect();
            ModelState.Clear();
            return PartialView("_Form", model);
        }


        private PartialViewResult Save(GovernmentBillFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            //Accounting.GovernmentBill.Save(model);
            if (!Accounting.GovernmentBill.Save(model))
                return AjaxAccountingState("_Form", model);

            var model1 = Accounting.GovernmentBill.Find(model.BillId);

            CallRedirect(true);
            ModelState.Clear();
            return PartialView("_Form", model1!=null? model1: model);
        }

        // GET: Bill/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.GovernmentBill.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        private PartialViewResult SelectDetail(GovernmentBillFormModel model, int detailId)
        {
            ModelState.Clear();

            model.DetailForm.GovernmentBillDetailId = detailId;
            // return PartialView("_Form", model);
            return Accounting.GovernmentBill.SelectDetail(model)
                ? PartialView("_Form", model)
                : AjaxAccountingState("_Form", model);
        }

        private PartialViewResult DeleteDetail(GovernmentBillFormModel model, int detailId)
        {
            ModelState.Clear();

            model.DetailForm.GovernmentBillDetailId = detailId;

            return Accounting.GovernmentBill.DeleteDtail(model)
                ? PartialView("_Form", model)
                : AjaxAccountingState("_Form", model);
        }

        // POST: Bill/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GovernmentBillFormModel model, FormCollection form, string savedModel, IEnumerable<HttpPostedFileBase> uploadedImages, long? deleteImageId, int? deleteImageIndex)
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

        private PartialViewResult Upload(GovernmentBillFormModel model, IEnumerable<HttpPostedFileBase> uploadedImages)
        {
            Accounting.GovernmentBill.Refresh(model);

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
            var imageData = Accounting.GovernmentBill.LoadImage(id);

            if (imageData == null || imageData.Length == 0)
                return new EmptyResult();

            return File(imageData, "image/jpg");
        }


        // GET: Bill/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.GovernmentBill.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Bill/Delete/5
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

        private PartialViewResult Close(GovernmentBillFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.GovernmentBill.Close(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            TempData["GoToExternalEntries"] = true;
            return PartialView("_Form", model);
        }

        public ActionResult Close(long id)
        {
            var model = Accounting.GovernmentBill.Find(id);

            if (model == null)
                return AccountingState();

            model.BillId = id;

            if (!Accounting.GovernmentBill.Close(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult ChangeSequence(GovernmentBillFormModel model)
        {
            ModelState[nameof(model.BondNumber)].Errors.Clear();

            //if (!ModelState.IsValid)
            //    return PartialView("_Form", model);

            if (!Accounting.GovernmentBill.UpdateBondSequence(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private void LoadModel(string savedModel, GovernmentBillFormModel model, out bool accountingManualChanged)
        {
            accountingManualChanged = false;

            var loadedModel = LoadSavedModel<GovernmentBillFormModel>(savedModel);

            if (loadedModel == null)
                return;

            if (model.CreditAccountId != loadedModel.CreditAccountId)
                accountingManualChanged = true;

            model.CanSubmit = loadedModel.CanSubmit;
            model.Confirm = loadedModel.Confirm;
            model.BillId = loadedModel.BillId;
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

            model.AuthorizationList = loadedModel.AuthorizationList;
            model.CreditForm.Grid = loadedModel.CreditForm.Grid;
            model.DebtManualForm.Grid = loadedModel.DebtManualForm.Grid;
            
            model.DetailForm.AuthorizationList = loadedModel.DetailForm.AuthorizationList;
            model.DetailForm.DebtManualForm.Grid = loadedModel.DetailForm.DebtManualForm.Grid;
            //model.DetailForm.DebtManualForm.SingleAnalyticalLevel = loadedModel.DetailForm.DebtManualForm.SingleAnalyticalLevel;
            model.DetailForm.DetailsGrid = loadedModel.DetailForm.DetailsGrid;

            // on change method , reset creditId
            if (model.PaymentMethod != loadedModel.PaymentMethod)
                model.CreditForm.AccountingManualId = 0;

            // on change grandAccount , reset debtId
            if (model.GrandManualId != loadedModel.GrandManualId)
                model.DebtManualForm.AccountingManualId = 0;

            model.ImageIds = loadedModel.ImageIds;
            model.SavedImages = loadedModel.SavedImages;
        }


        // add by ali alherbade 4-7-2019
        public PartialViewResult adminApproval(long id, ApprovementType approvementType)
        {
            var model = Accounting.GovernmentBill.Find(id);

            //if (model == null)
            //    return AccountingState();

            model.BillId = id;

            if (!Accounting.GovernmentBill.Approval(id, approvementType))
                return AjaxAccountingState("_Form", model);



            SuccessNote();

            return PartialView("_Form", model);
        }

        // add by ali alherbade 12-10-2019
        public PartialViewResult rejected(long id, ApprovementType approvementType, string note)
        {
            var model = Accounting.GovernmentBill.Find(id);

            //if (model == null)
            //    return AccountingState();

            model.BillId = id;

            if (!Accounting.GovernmentBill.rejected(id, approvementType, note))
                return AjaxAccountingState("_Form", model);



            SuccessNote();

            return PartialView("_Form", model);
        }

        // add by ali alherbade 15-07-2019
        // GET: Bill/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult search(GovernmentBillIndexModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.GovernmentBill.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);

            //return View();
        }


    }
}