using Almotkaml.HR.Models;
using Almotkaml.HR.Mvc.ViewModels;
using OfficeOpenXml;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class AbsenceController : BaseController
    {
        // GET: Absence
        public ActionResult Index()
        {
            var model = HumanResource.Absence.Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AbsenceModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);


            HumanResource.Absence.Refresh(model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, form);
        }

        private PartialViewResult AjaxIndex(AbsenceModel model, FormCollection form)
        {
            var editAbsenceId = IntValue(form["editAbsenceId"]);
            var deleteAbsenceId = IntValue(form["deleteAbsenceId"]);

            // Select
            if (editAbsenceId > 0)
                return Select(model, editAbsenceId);

            // Delete
            if (deleteAbsenceId > 0)
                return Delete(model, deleteAbsenceId);

            // Insert
            if (form["save"] == null) return PartialView("_Form", model);

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (model.AbsenceId == 0)
            {
                if (!HumanResource.Absence.Create(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            if (model.AbsenceId > 0)
            {
                if (!HumanResource.Absence.Edit(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            ModelState.Clear();
            //CallRedirect();
            return PartialView("_Form", model);
        }
        private PartialViewResult Select(AbsenceModel model, int editAbsenceId)
        {
            ModelState.Clear();
            model.AbsenceId = editAbsenceId;

            if (!HumanResource.Absence.Select(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(AbsenceModel model, int deleteAbsenceId)
        {
            ModelState.Clear();
            model.AbsenceId = deleteAbsenceId;

            if (!HumanResource.Absence.Delete(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(AbsenceModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AbsenceModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.AbsenceGrid = loadedModel.AbsenceGrid;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
        }
        public ActionResult ImportAbsence()
        {

            var model = HumanResource.Absence.Prepare();

            if (model == null)
                return HumanResourceState();

            var viewModel = new ImportAbsenceViewModel()
            {
                JobNumber = ExcelColumnType.B,
                ArabicFullName = ExcelColumnType.C,
                AbsenceDay = ExcelColumnType.D,
                AbsenceType = ExcelColumnType.E,
            };

            if (model.ImportAbsenceGrid.Count() <= 1)
                return View(viewModel);

            //    Accounting.Message = ModelMessage.AlreadyExistedManual;
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportAbsence(ImportAbsenceViewModel viewModel, HttpPostedFileBase file)
        {


            var G = new HashSet<ViewModels.ImportAbsenceGridRow>();
            var prepareModel = HumanResource.Employee.Prepare();
            if (prepareModel == null)
                return HumanResourceState();

            if (!viewModel.IsValid(ModelState))
                return View(viewModel);

            var fileName = "";
            var path = "";

            if (file != null && file.ContentLength > 0)
            {
                fileName = Path.GetFileName(file.FileName);

                if (fileName == null)
                {
                    HumanResource.Message = "FileNotFound";
                    return View(viewModel);
                }
                path = Path.Combine(Server.MapPath("~/Tempfiles/"), fileName);
                file.SaveAs(path);
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                HumanResource.Message = "file not uploaded";
                return View(viewModel);
            }
            using (var xlPackage = new ExcelPackage(new FileInfo(path)))
            {
                var myWorksheet = xlPackage.Workbook.Worksheets.First(); //select sheet here
                var totalRows = viewModel.EndRow ?? myWorksheet.Dimension.End.Row;
                var beginRow = viewModel.BeginRow ?? 1;

                List<Models.ImportAbsenceGridRow> testGrid = new List<Models.ImportAbsenceGridRow>();
                for (var rowNum = beginRow; rowNum <= totalRows; rowNum++) //selet starting row here
                {
                    var viewmodel = new Models.ImportAbsenceGridRow()
                    {
                        JobNumber = myWorksheet.Cells[rowNum, (int)viewModel.JobNumber]?.Value?.ToString(),
                        ArabicFullName = myWorksheet.Cells[rowNum, (int)viewModel.ArabicFullName]?.Value?.ToString(),
                        AbsenceDay = myWorksheet.Cells[rowNum, (int)viewModel.AbsenceDay]?.Value?.ToString(),
                        FinancialnumberMinistry = myWorksheet.Cells[rowNum, (int)viewModel.JobNumber]?.Value?.ToString(),
                        DeductionYear = viewModel.DeductionYear.ToString(),
                        DeductionMonth = viewModel.DeductionMonth.ToString(),
                        AbsenceType = myWorksheet.Cells[rowNum, (int)viewModel.AbsenceType]?.Value?.ToString(),
                    };

                    if (viewmodel.JobNumber == null && viewmodel.ArabicFullName == null)
                        continue;

                    testGrid.Add(viewmodel);


                    G.Add(new ViewModels.ImportAbsenceGridRow()
                    {
                        JobNumber = viewmodel.JobNumber,
                        ArabicFullName = viewmodel.ArabicFullName,
                        FinancialnumberMinistry = viewmodel.FinancialnumberMinistry,
                        AbsenceDay = viewmodel.AbsenceDay,
                        DeductionMonth = viewmodel.DeductionMonth,
                        DeductionYear = viewmodel.DeductionYear,
                        AbsenceType = viewmodel.AbsenceType,
                    });

                }
                HumanResource.Employee.CompreAbsence(testGrid);

                viewModel.IMPORTGRID = G;

            }
            return View(viewModel);
        }

    }
}