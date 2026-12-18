using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class EmployeeCardReportController : BaseController
    {
        // GET: EmployeeCard
        public ActionResult Index()
        {
            var model = HumanResource.EmployeeCardReport.Prepare();

            if (model == null)
                return HumanResourceState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EmployeeCardReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);

            HumanResource.EmployeeCardReport.Refresh(model);

            if (!Request.IsAjaxRequest())
                return Report(model, savedModel);
            //return AjaxNotWorking();

            return AjaxIndex(model);
        }

        private PartialViewResult AjaxIndex(EmployeeCardReportModel model)
        {
            //LoadModel(model, savedModel);
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(EmployeeCardReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<EmployeeCardReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.EmployeeGrid = loadedModel.EmployeeGrid;
        }

        public ActionResult Report(EmployeeCardReportModel model, string savedModel)
        {
            LoadModel(model, savedModel);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EmployeeCardReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.EmployeeCardReport.View(model))
                return HumanResourceState(model);

            var datasources = new HashSet<EmployeeCardReportGridRow>();

            foreach (var row in model.EmployeeCardReportGrid)
            {
                datasources.Add(new EmployeeCardReportGridRow()
                {
                    FullName = row.FullName,
                    NationalityName = row.NationalityName,
                    JobNumber = row.JobNumber,
                    Position = row.Position,
                    IdentificationCardNumber=row.IdentificationCardNumber,
                    ExpireCardDate=row.ExpireCardDate,
                });
            }
           
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
                                                                          // end add 
           
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            ReportDataSource rdc = new ReportDataSource("EmployeeRepo", datasources);         
            reportParameters.Add(new ReportParameter("CompanyName", LongName));// اسم الشركة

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
            var renderedBytes = lr.Render(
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