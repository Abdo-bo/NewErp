using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class VacationController : BaseController
    {
        public ActionResult Index()
        {

            var model = HumanResource.Vacation.Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(VacationModel model, FormCollection form)
        {
            if (model.Days != 0 && model.DateFrom!=null )
            {
                model.DateFrom2 = DateTime.Parse(model.DateFrom);

                //model.Days2 = model.DateTo2.Day;
                //model.Days = model.Days - 1;
                HumanResource.Vacation.Refresh2(model);
            }
            //else { model.Days = 0;model.DateTo =DateTime.Now.Date ; }

            var note = model.Note;
            LoadModel(model, form["savedModel"]);

            HumanResource.Vacation.Refresh(model);
            
            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, form);
        }

        private PartialViewResult AjaxIndex(VacationModel model, FormCollection form)
        {
            var editVacationId = IntValue(form["editVacationId"]);
            var deleteVacationId = IntValue(form["deleteVacationId"]);

            // Select
            if (editVacationId > 0)
                return Select(model, editVacationId);

            // Delete
            if (deleteVacationId > 0)
                return Delete(model, deleteVacationId);

            // Insert
            if (form["save"] == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            //if (!ModelState.IsValid)
            //    return PartialView("_Form", model);

            if (model.VacationId == 0)
            {
                
                if (!HumanResource.Vacation.Create(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            if (model.VacationId > 0)
            {
                if (!HumanResource.Vacation.Edit(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            ModelState.Clear();
            //CallRedirect();
            return PartialView("_Form", model);
        }
        private PartialViewResult Select(VacationModel model, int editVacationId)
        {
            ModelState.Clear();
            model.VacationId = editVacationId;

            if (!HumanResource.Vacation.Select(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private PartialViewResult Delete(VacationModel model, int deleteVacationId)
        {
            ModelState.Clear();
            model.VacationId = deleteVacationId;

            if (!HumanResource.Vacation.Delete(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(VacationModel model, string savedModel)
        {
            var note = model.Note;
            var loadedModel = LoadSavedModel<VacationModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.VacationGrid = loadedModel.VacationGrid;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
            model.VacationTypeList = loadedModel.VacationTypeList;
          
            model.Note = note;
        }
        public ActionResult VacationRepo(VacationModel model, int id)
        {

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "VacationReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
            //var d = HumanResource.Vacation.VacationReport(model, id);
            if (!HumanResource.Vacation.VacationReport(model, id))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<Reports.Vacation>();


            foreach (var row in model.VacationReport)
            {
                datasources.Add(new Reports.Vacation()
                {

                    EmployeeName = row.EmployeeName,
                    JopTitle = row.JopTitle,
                    Degree = row.Degree,
                    DateFrom = row.DateFrom.ToString ("yyyy/MM/dd"),
                    DateTo = row.DateTo.ToString ("yyyy/MM/dd"),
                    LeaveRemaining = row.Days,
                    LeaveDueDay = row.VacationBalance,
                    VacationEssential = row.VacationEssential,
                    //DeysRemaining = row.DaysCount,
                    CenterName =row .CenterName,
                    DepartmentName =row .DepartmentName
                });
            }

            ReportDataSource rdc = new ReportDataSource("VacationReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            string mimeType;
            string encoding;
            string filenameextention;
            string deviceinfo =
                "<DeviceInfo>" +
                "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                "</DeviceInfo>";
            Warning[] warnings;
            string[] stream;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                "PDF",
                deviceinfo,
                out mimeType,
                out encoding,
                out filenameextention,
                out stream,
                out warnings);

            return File(renderedBytes, mimeType);
        }
    }
}