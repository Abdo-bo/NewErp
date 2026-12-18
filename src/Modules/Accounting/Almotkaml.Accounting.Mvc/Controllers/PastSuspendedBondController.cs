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
    public class PastSuspendedBondController : BaseController
    {
        public ActionResult Index(int? id)
        {
            var model = id == null
                ? Accounting.PastSuspendedBond.Prepare()
                : Accounting.PastSuspendedBond.Index(id.Value);
            //var model = Accounting.PastSuspendedBond.Prepare();

            if (model == null)
                return AccountingState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(PastSuspendedBondModel model, string save, string savedModel, int? editPastSuspendedBondId, int? deletePastSuspendedBondId, string import, HttpPostedFileBase file)
        {
            LoadModel(model, savedModel);

            //if (!string.IsNullOrWhiteSpace(import) && model.BankAccountId > 0)
            //    return Import(model, file,savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, save, editPastSuspendedBondId, deletePastSuspendedBondId);
        }

        private PartialViewResult AjaxIndex(PastSuspendedBondModel model, string save, int? editPastSuspendedBondId, int? deletePastSuspendedBondId)
        {
            Accounting.PastSuspendedBond.Refresh(model);

            // Select
            if (editPastSuspendedBondId != null && editPastSuspendedBondId > 0)
                return Select(model, editPastSuspendedBondId.Value);

            // Delete
            if (deletePastSuspendedBondId != null && deletePastSuspendedBondId > 0)
                return Delete(model, deletePastSuspendedBondId.Value);

            if (string.IsNullOrWhiteSpace(save))
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            // Insert
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.PastSuspendedBond.Save(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            CallRedirect(model.BankAccountId);
            return PartialView("_Form", model);
        }

        private PartialViewResult Select(PastSuspendedBondModel model, int pastSuspendedBondId)
        {
            ModelState.Clear();
            model.PastSuspendedBondId = pastSuspendedBondId;

            if (!Accounting.PastSuspendedBond.Select(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(PastSuspendedBondModel model, int deletePastSuspendedBondId)
        {
            ModelState.Clear();
            model.PastSuspendedBondId = deletePastSuspendedBondId;

            if (!Accounting.PastSuspendedBond.Delete(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.BankAccountId);
            return PartialView("_Form", model);
        }

        private void LoadModel(PastSuspendedBondModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<PastSuspendedBondModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.PastSuspendedBondId = loadedModel.PastSuspendedBondId;
            model.Grid = loadedModel.Grid;
            model.Confirm = loadedModel.Confirm;
            model.BankAccountList = loadedModel.BankAccountList;
        }

        public ActionResult Import(PastSuspendedBondViewModel Vmodel,int? id, HttpPostedFileBase file, FormCollection form, string savedModel)
        {
            var save =  form["save"];
            if (save !=  null)
                Import(Vmodel, file, savedModel);
            //var model = Accounting.PastSuspendedBond.Prepare();
            var model = id == null
                ? Accounting.PastSuspendedBond.Index()
                : Accounting.PastSuspendedBond.Index(id.Value);
            //var v = Vmodel.BankAccountId;
            if (model == null)
                return AccountingState();

            var viewModel = new PastSuspendedBondViewModel()
            {
                
                Date = ExcelColumnType.A,
                BondNumber = ExcelColumnType.B,
                Value = ExcelColumnType.C,
                Note = ExcelColumnType.D,
                BeginRow = Vmodel.BeginRow,
                BankAccountList = model.BankAccountList,
             
                
            };
            
            SaveModel(viewModel);
           
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        private ActionResult Import(PastSuspendedBondViewModel oldModel, HttpPostedFileBase file, string savedModel)
        {
            //LoadModel(oldModel, savedModel);

            var fileName = "";
            var path = "";

            if (file != null && file.ContentLength > 0)
            {
                fileName = Path.GetFileName(file.FileName);

                if (fileName == null)
                {
                    Accounting.Message = "FileNotFound";
                    return View("Index", oldModel);
                }
                path = Path.Combine(Server.MapPath("~/Tempfiles/"), fileName);
                file.SaveAs(path);
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                Accounting.Message = "file not uploaded";
                return View("Index", oldModel);
            }
            var succeed = false;

            using (var xlPackage = new ExcelPackage(new FileInfo(path)))
            {
                var myWorksheet = xlPackage.Workbook.Worksheets.First(); //select sheet here
                var totalRows = myWorksheet.Dimension.End.Row;
                //var totalColumns = myWorksheet.Dimension.End.Column;
                var beginRow = oldModel.BeginRow;

                for (var rowNum = beginRow; rowNum <= totalRows; rowNum++) //selet starting row here
                {

                    var date = myWorksheet.Cells[rowNum, (int)oldModel.Date]?.Value?.ToString();
                    var bondNumber = myWorksheet.Cells[rowNum, (int)oldModel.BondNumber]?.Value?.ToString();

                    decimal value;
                    decimal.TryParse(myWorksheet.Cells[rowNum, (int) oldModel.Value]?.Value?.ToString(), out value);
                    var note = myWorksheet.Cells[rowNum, (int)oldModel.Note]?.Value?.ToString();

                    var model = new PastSuspendedBondModel()
                    {
                        BankAccountId = oldModel.BankAccountId,
                        BondNumber = bondNumber,
                        Confirm = true,
                        Date = date,
                        Note = note,
                        Value = value,
                    };

                    if (model.BondNumber == null && model.Date == null)
                        continue;

                    if (!Accounting.PastSuspendedBond.Save(model))
                    {
                        var message = Accounting.Message;
                        foreach (var row in Accounting.PastSuspendedBond.Index(oldModel.BankAccountId).Grid.OrderByDescending(r => r.PastSuspendedBondId))
                        {
                            Accounting.PastSuspendedBond.Delete(new PastSuspendedBondModel()
                            {
                                PastSuspendedBondId = row.PastSuspendedBondId
                            });
                        }

                        Accounting.Message = $"خطأ في الإدخال , رقم الصك : {model.BondNumber} ," +
                            $" القيمة {model.Value} ," +
                            $" نوع الخطأ : {message}";

                        return AccountingState(oldModel);
                    }

                    succeed = true;
                }
            }

            if (!succeed)
            {
                Accounting.Message = "no manuals added";
                return View("Index", oldModel);
            }

            return RedirectToAction("Index", new {id = oldModel.BankAccountId});
        }
    }
}