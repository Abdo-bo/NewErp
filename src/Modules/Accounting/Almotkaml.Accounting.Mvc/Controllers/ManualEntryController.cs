using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ManualEntryController : BaseController
    {
        // GET: Entry
        public ActionResult Index()
        {
            var model = Accounting.ManualEntry.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EntryIndexModel model, string deport, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            if (deport == null)
            {
                ModelState.Clear();
                return PartialView("_IndexForm", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_IndexForm", model);

            return !Accounting.ManualEntry.Deport(model)
                ? AjaxAccountingState("_IndexForm", model)
                : PartialView("_IndexForm", model);
        }

        // GET: Entry/Create
        public ActionResult Create()
        {
            var model = Accounting.ManualEntry.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ManualEntryFormModel model, FormCollection form, string save, string addRow, int? removeRow, IEnumerable<HttpPostedFileBase> uploadedImages, long? deleteDetailId, string savedModel,  long? deleteImageId, int? deleteImageIndex)
        {
            bool accountingManualChanged;
            bool numberIsChanged;
            LoadModel(savedModel, model, out numberIsChanged,out accountingManualChanged);

            bool upload;
            bool.TryParse(form["upload"], out upload);

            if (upload)
                return Upload(model, uploadedImages);


            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, form, save, null, addRow, removeRow, deleteDetailId, numberIsChanged, accountingManualChanged, deleteImageId,deleteImageIndex);
        }

        private PartialViewResult ManageRequest(ManualEntryFormModel model, FormCollection form, string save, string deport, string addRow, int? removeRow, long? deleteDetailId, bool numberIsChanged,bool accountingManualChanged, long? deleteImageId, int? deleteImageIndex)
        {
            // entry number should be fixed in edit mode
            if (Action == nameof(Edit))
                numberIsChanged = false;

            Accounting.ManualEntry.Refresh(ref model, numberIsChanged, accountingManualChanged);

            if (addRow != null)
                return AddRow(model);

            if (removeRow != null)
                return RemoveRow(model, removeRow.Value);

            if (deleteDetailId > 0)
                return DeleteDetail(model, deleteDetailId.Value);

            if (!string.IsNullOrWhiteSpace(save))
                return Save(model);

            if (deport != null)
                return Deport(model);

            if (deleteImageId != null)
            {
                if (!Accounting.ManualEntry.DeleteImage(deleteImageId.Value))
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
            if (!string.IsNullOrWhiteSpace(form["changeSequence"]))
                return ChangeSequence(model.Grid.FirstOrDefault(y => y.AccountingManualParent == 56 ));

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult AddRow(ManualEntryFormModel model)
        {
            ModelState.Clear();
            model.AddRow();

            return PartialView("_Form", model);
        }

        private PartialViewResult RemoveRow(ManualEntryFormModel model, int value)
        {
            ModelState.Clear();
            model.RemoveRow(value);

            return PartialView("_Form", model);
        }

        private PartialViewResult DeleteDetail(ManualEntryFormModel model, long value)
        {
            model.EntryDetailId = value;
            ModelState.Clear();

            return !Accounting.ManualEntry.DeleteDetail(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }

        private PartialViewResult Save(ManualEntryFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.ManualEntry.Save(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            CallRedirect(model.EntryId);
            return PartialView("_Form", model);
        }

        // GET: Entry/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.ManualEntry.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ManualEntryFormModel model, FormCollection form, string save, string deport, string addRow, int? removeRow, IEnumerable<HttpPostedFileBase> uploadedImages, long? deleteDetailId, string savedModel,  long? deleteImageId, int? deleteImageIndex)
        {
            bool accountingManualChanged;
            bool numberIsChanged;
            LoadModel(savedModel, model, out numberIsChanged,out accountingManualChanged);

            bool upload;
            bool.TryParse(form["upload"], out upload);

            if (upload)
                return Upload(model, uploadedImages);


            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, form, save, deport, addRow, removeRow, deleteDetailId, numberIsChanged,accountingManualChanged,deleteImageId,deleteImageIndex);
        }

        private PartialViewResult Upload(ManualEntryFormModel model, IEnumerable<HttpPostedFileBase> uploadedImages)
        {
            Accounting.ManualEntry.Refresh(ref model, false);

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
            var imageData = Accounting.ManualEntry.LoadImage(id);

            if (imageData == null || imageData.Length == 0)
                return new EmptyResult();

            return File(imageData, "image/jpg");
        }



        // GET: Entry/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.NewEntry.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.NewEntry.Find(id);

            if (!Accounting.NewEntry.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult Deport(ManualEntryFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.ManualEntry.Deport(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(true);
            return PartialView("_Form", model);
        }

        public ActionResult Deport(long id)
        {
            var model = Accounting.ManualEntry.Find(id);

            if (model == null)
                return AccountingState();

            model.EntryId = id;

            if (!Accounting.ManualEntry.Deport(model))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            return RedirectToAction(nameof(Index));
        }
        private PartialViewResult ChangeSequence(ManualEntryDetailGridRow model)
        {
            ModelState[nameof(model.BondNumber)].Errors.Clear();

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.ManualEntry.UpdateBondSequence(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }
        private void LoadModel(string savedModel, ManualEntryFormModel model, out bool numberIsChanged, out bool accountingManualChanged)
        {
            accountingManualChanged = false;
            numberIsChanged = false;

            var loadedModel = LoadSavedModel<ManualEntryFormModel>(savedModel);

            if (loadedModel == null)
                return;

            if (model.Number != loadedModel.Number)
                numberIsChanged = true;
            

            model.CanSubmit = loadedModel.CanSubmit;
            model.CanDeport = loadedModel.CanDeport;
            model.CanChangeNumber = loadedModel.CanChangeNumber;
            model.EntryId = loadedModel.EntryId;
            model.CanReopen = loadedModel.CanReopen;
            model.CanChangeBondSequence = loadedModel.CanChangeBondSequence;
            model.CostCenterList = loadedModel.CostCenterList;
            model.AccountingManualGrid = loadedModel.AccountingManualGrid;
            foreach (var r in model.Grid)
            {
                if (r.AccountingManualId != loadedModel.Grid.FirstOrDefault(y=>y.EntryDetailId==r.EntryDetailId).AccountingManualId)
                    accountingManualChanged = true;

                r.ManualForm.Grid = model.AccountingManualGrid;
                r.CostCenterList = model.CostCenterList;
                r.AccountingManualParent = model.AccountingManualGrid.FirstOrDefault(a => a.AccountingManualId == r.AccountingManualId).ParentManualId ?? 0;
            }

            model.ImageIds = loadedModel.ImageIds;
            model.SavedImages = loadedModel.SavedImages;
        }

        private void LoadModel(string savedModel, EntryIndexModel model)
        {
            var loadedModel = LoadSavedModel<EntryIndexModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanDeport = loadedModel.CanDeport;
            model.CanReopen = loadedModel.CanReopen;
            model.CanCreate = loadedModel.CanCreate;
            model.CanDelete = loadedModel.CanDelete;
            model.CanEdit = loadedModel.CanEdit;

            model.EntryGrid = loadedModel.EntryGrid.Select(r => new EntryGridRow()
            {
                IsSelected = model.EntryGrid.FirstOrDefault(m => m.EntryId == r.EntryId)?.IsSelected ?? false,
                Number = r.Number,
                EntryId = r.EntryId,
                Credit = r.Credit,
                Debt = r.Debt,
                Date = r.Date,
                Statement = r.Statement,
                IsDeported = r.IsDeported
            })
            .ToList();
        }
    }
}