using Almotkaml.Accounting.Models;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class AssetController : BaseController
    {
        // GET: Asset
        public ActionResult Index(int? assetGroupId)
        {
            var model = assetGroupId > 0
                ? Accounting.Asset.Index(assetGroupId.Value)
                : Accounting.Asset.Index();

            //return model == null
            //    ? AccountingState()
                return View(model);
        }
        //[
        //public ActionResult Index(int? assetGroupId)
        //{
        //    var model = assetGroupId > 0
        //        ? Accounting.Asset.Index(assetGroupId.Value)
        //        : Accounting.Asset.Index();

        //    //return model == null
        //    //    ? AccountingState()
        //    return View(model);
        //}

        // GET: Asset/Create
        public ActionResult Create()
        {
            var model = Accounting.Asset.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Asset/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AssetFormModel model, string save, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxCreate(model, save);
        }

        private PartialViewResult AjaxCreate(AssetFormModel model, string save)
        {
            Accounting.Asset.Refresh(model);

            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Asset.Create(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }


        // GET: Asset/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.Asset.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Asset/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, AssetFormModel model, string save, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxEdit(id, model, save);
        }

        private PartialViewResult AjaxEdit(int id, AssetFormModel model, string save)
        {
            Accounting.Asset.Refresh(model, id);

            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Asset.Edit(id, model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            return PartialView("_Form", model);
        }

        // GET: Asset/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.Asset.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Asset/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.Asset.Find(id);

            if (!Accounting.Asset.Delete(id, model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private void LoadModel(string savedModel, AssetFormModel model)
        {
            var loadedModel = LoadSavedModel<AssetFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.AssetGroupList = loadedModel.AssetGroupList;
            model.CostCenterList = loadedModel.CostCenterList;
            model.Number = loadedModel.Number;
            model.AssetFieldForms = loadedModel.AssetFieldForms
                .Select(a => new AssetFieldForm()
                {
                    Name = a.Name,
                    AssetGroupFieldId = a.AssetGroupFieldId,
                    Type = a.Type,
                    Options = a.Options,
                    Value = model.AssetFieldForms.FirstOrDefault(m => m.AssetGroupFieldId == a.AssetGroupFieldId)?.Value
                })
                .ToList();
        }
    }
}