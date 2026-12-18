using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Accounting.Mvc.Resources;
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
    public class AccountingManualController : BaseController
    {
        // GET: AccountingManual
        public ActionResult Index(short? level)
        {
            var model = level.HasValue && level.Value > 0
                ? Accounting.AccountingManual.Index(level.Value)
                : Accounting.AccountingManual.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? createChild)
        {
            var model = Accounting.AccountingManual.Index();

            if (model == null)
                return AccountingState();

            if (createChild == null)
                return View(model);

            model.AccountingManualId = createChild.Value;

            if (!Accounting.AccountingManual.CreateChildAccount(model))
                return AccountingState(model);

            SuccessNote();
            return RedirectToAction(nameof(Index));
        }

        // GET: AccountingManual/Create
        public ActionResult Create()
        {
            var model = Accounting.AccountingManual.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: AccountingManual/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AccountingManualFormModel model, string save, string savedModel)
        {
            bool parentChanged;
            LoadModel(savedModel, model, out parentChanged);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxCreate(model, save, parentChanged);
        }

        private PartialViewResult AjaxCreate(AccountingManualFormModel model, string save, bool parentChanged)
        {
            Accounting.AccountingManual.Refresh(model, parentChanged);

            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.AccountingManual.Create(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();

            return PartialView("_Form", model);
        }

        // GET: AccountingManual/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.AccountingManual.Find(id);

            if (model == null)
                return AccountingState();

            return View("Edit", model);
        }
        // POST: AccountingManual/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, AccountingManualFormModel model, string save, string savedModel)
        {
            bool parentChanged;
            LoadModel(savedModel, model, out parentChanged);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxEdit(id, model, save, parentChanged);
        }
        private PartialViewResult AjaxEdit(int id, AccountingManualFormModel model, string save, bool parentChanged)
        {
            Accounting.AccountingManual.Refresh(model, parentChanged);

            if (!ModelState.IsValid || save == null)
            {
                return PartialView("_Form", model);
            }

            if (!Accounting.AccountingManual.Edit(id, model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();

            return PartialView("_Form", model);
        }


        // GET: AccountingManual/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.AccountingManual.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: AccountingManual/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.AccountingManual.Find(id);

            if (!Accounting.AccountingManual.Delete(id, model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }


        public ActionResult Import()
        {
            var model = Accounting.AccountingManual.Prepare();

            if (model == null)
                return AccountingState();

            var viewModel = new ImportAccountingManualViewModel()
            {
                Name = ExcelColumnType.B,
                Number = ExcelColumnType.A,
                DebtOrCredit = ExcelColumnType.C,
                Balance = ExcelColumnType.D,
                OldNumber = ExcelColumnType.E,
                Year = DateTime.Now.Year
            };

            if (model.AccountingManualGrid.Count() <= 1)
                return View(viewModel);

            Accounting.Message = ModelMessage.AlreadyExistedManual;
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Import(ImportAccountingManualViewModel viewModel, HttpPostedFileBase file)
        {
            var prepareModel = Accounting.AccountingManual.Prepare();
            if (prepareModel == null)
                return AccountingState();
            if (prepareModel.AccountingManualGrid.Count() > 1)
            {
                Accounting.Message = ModelMessage.AlreadyExistedManual;
                return View(viewModel);
            }

            if (!viewModel.IsValid(ModelState))
                return View(viewModel);

            var fileName = "";
            var path = "";

            if (file != null && file.ContentLength > 0)
            {
                fileName = Path.GetFileName(file.FileName);

                if (fileName == null)
                {
                    Accounting.Message = "FileNotFound";
                    return View(viewModel);
                }
                path = Path.Combine(Server.MapPath("~/Tempfiles/"), fileName);
                file.SaveAs(path);
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                Accounting.Message = "file not uploaded";
                return View(viewModel);
            }
            var succeed = false;

            using (var xlPackage = new ExcelPackage(new FileInfo(path)))
            {
                var myWorksheet = xlPackage.Workbook.Worksheets.First(); //select sheet here
                var totalRows = viewModel.EndRow ?? myWorksheet.Dimension.End.Row;
                //var totalColumns = myWorksheet.Dimension.End.Column;
                var beginRow = viewModel.BeginRow ?? 1;

                for (var rowNum = beginRow; rowNum <= totalRows; rowNum++) //selet starting row here
                {

                    decimal balance;
                    decimal.TryParse(myWorksheet.Cells[rowNum, (int)viewModel.Balance]?.Value?.ToString(), out balance);

                    var doc = myWorksheet.Cells[rowNum, (int)viewModel.DebtOrCredit]?.Value?.ToString();
                    AccountingType debtOrCredit;
                    if (doc == null)
                        debtOrCredit = 0;
                    else if (doc == "2" || doc == "دائن" || doc.ToLower() == "credit")
                        debtOrCredit = AccountingType.Credit;
                    else
                        debtOrCredit = AccountingType.Debt;


                    var model = new AccountingManualFormModel()
                    {
                        Name = myWorksheet.Cells[rowNum, (int)viewModel.Name]?.Value?.ToString(),
                        Number = myWorksheet.Cells[rowNum, (int)viewModel.Number]?.Value?.ToString(),
                        Balance = balance,
                        DebtOrCredit = debtOrCredit,
                        OldNumber = myWorksheet.Cells[rowNum, (int)viewModel.OldNumber]?.Value?.ToString(),
                        Year = viewModel.Year,
                        Confirm = true,
                    };

                    if (model.Name == null && model.Number == null)
                        continue;

                    Accounting.AccountingManual.Refresh(model);

                    if (!Accounting.AccountingManual.Create(model))
                    {
                        var message = Accounting.Message;
                        foreach (var row in Accounting.AccountingManual.Index().AccountingManualGrid.OrderByDescending(r => r.Number))
                        {
                            Accounting.AccountingManual.Delete(row.AccountingManualId, model);
                        }

                        Accounting.Message = $"خطأ في الإدخال , اسم الحساب : {model.Name} ," +
                            $" رقم الحساب {model.Number} ," +
                            $" نوع الخطأ : {message}";

                        return AccountingState(viewModel);
                    }

                    succeed = true;
                }
            }

            if (!succeed)
            {
                Accounting.Message = "no manuals added";
                return View(viewModel);
            }

            CallRedirect();
            return RedirectToAction("Index");
        }

        public void ToExcel()
        {
            var dataTable = new DataTable("almotkaml");
            dataTable.Columns.Add("رقم الحساب", typeof(string));
            dataTable.Columns.Add("اسم الحساب", typeof(string));
            dataTable.Columns.Add("طبيعة الحساب", typeof(string));
            dataTable.Columns.Add("رصيد أول المدة", typeof(decimal));
            dataTable.Columns.Add("الرقم القديم", typeof(string));

            var model = Accounting.AccountingManual.Report();

            if (model == null)
                return;

            foreach (var row in model.Grid)
                dataTable.Rows.Add(row.Number, row.ManualName, row.DebtOrCredit.ToString(), row.Balance, row.OldNumber);

            Response.WriteExcelWithNpoi(dataTable, "الدليل_المحاسبي", "xlsx");
        }

        private void LoadModel(string savedModel, AccountingManualFormModel model, out bool parentChanged)
        {
            parentChanged = false;
            var loadedModel = LoadSavedModel<AccountingManualFormModel>(savedModel);

            if (loadedModel == null)
                return;

            if (model.ParentManualId != loadedModel.ParentManualId)
                parentChanged = true;


            model.AccountingManualGrid = loadedModel.AccountingManualGrid;
            model.CanSubmit = loadedModel.CanSubmit;
            model.Confirm = loadedModel.Confirm;
            model.YearsList = loadedModel.YearsList;
            model.CanEditYear = loadedModel.CanEditYear;
        }
    }
}
