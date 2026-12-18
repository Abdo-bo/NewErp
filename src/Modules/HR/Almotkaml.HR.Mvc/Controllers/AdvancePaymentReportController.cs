using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;


namespace Almotkaml.HR.Mvc.Controllers
{
    public class AdvancePaymentReportController : BaseController
    {
        // GET: AdvancePayment
        public ActionResult Index()
        {
            var model = HumanResource.AdvancePaymentReport.Prepare();
            if (model == null)
                return HumanResourceState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AdvancePaymentReportModels indexModel, string savedModel, string AdvanceDetection, string EmployeeAdvanceDetection, FormCollection form)
        {

            LoadModel(indexModel, savedModel);

            HumanResource.AdvancePaymentReport.Refresh(indexModel);

            if (AdvanceDetection != null)
            {
                var model = HumanResource.AdvancePaymentReport.Index(indexModel);

                return Report(model.AdvanceDetectionReportModel);


            }

            if (EmployeeAdvanceDetection != null)
            {
                var model = HumanResource.AdvancePaymentReport.Index(indexModel);
                if (model.EmployeeId == null)
                {
                    ModelState.AddModelError("", "يجب إدخال الموظف !!");
                    return PartialView("Index", model);
                }
                return Report(model.EmployeeAdvanceDetectionReportModel);

            }
            return View(indexModel);
            //return AjaxIndex(indexModel);
        }
        private PartialViewResult AjaxIndex(AdvancePaymentReportModels model)
        {
            //LoadModel(model, savedModel);
            if (!ModelState.IsValid)
                return PartialView("Index", model);

            return PartialView("Index", model);
        }

        private void LoadModel(AdvancePaymentReportModels model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AdvancePaymentReportModels>(savedModel);

            if (loadedModel == null)
                return;

            model.FullReportGrid = loadedModel.FullReportGrid;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
            model.AdvanseNameList = loadedModel.AdvanseNameList;
        }


        public ActionResult EmployeeAdvanceDetection(AdvancePaymentReportModels indexModel)
        {
            var model = HumanResource.AdvancePaymentReport.Index(indexModel);

            return Report(model.EmployeeAdvanceDetectionReportModel);
        }
        public ActionResult AdvanceDetection(AdvancePaymentReportModels indexModel)
        {
            var model = HumanResource.AdvancePaymentReport.Index(indexModel);

            return Report(model.AdvanceDetectionReportModel);
        }

        public ActionResult Report(EmployeeAdvanceDetectionReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EmployeeAdvanceDetectionReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.AdvancePaymentReport.View(model))
                return RedirectToAction(nameof(Index));

            var datasources = new HashSet<EmployeeAdvanceDetection>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new EmployeeAdvanceDetection()
                {
                    JobNumber = row.JobNumber,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    EmployeeId = row.EmployeeId,
                    DeductionDate = row.DeductionDate,
                    InstallmentValue = row.InstallmentValue,
                    Rest = row.Rest,
                    PremiumumName = row.PremiumumName,
                });
            }

            ReportDataSource rdc = new ReportDataSource("EmployeeAdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف للموظف"));
            reportParameters.Add(new ReportParameter("EmployeeName", datasources.FirstOrDefault()?.EmployeeName));
            reportParameters.Add(new ReportParameter("Value", datasources.FirstOrDefault()?.Value.ToString()));
            reportParameters.Add(new ReportParameter("JobNumber", datasources.FirstOrDefault()?.JobNumber));
            reportParameters.Add(new ReportParameter("Rest", datasources.FirstOrDefault()?.Rest.ToString()));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult Report(AdvanceDetectionReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AdvanceDetectionReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.AdvancePaymentReport.View(model))
                return RedirectToAction(nameof(Index));

            var datasources = new HashSet<AdvanceDetection>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new AdvanceDetection()
                {
                    JobNumber = row.JobNumber,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    Rest = row.Rest,
                    CostCenterName = row.CostCenterName,
                    TafKeet = row.PremiumumName,
                    InstallmentValue = row.InstallmentValue,

                });
            }

            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم                

            ReportDataSource rdc = new ReportDataSource("AdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف"));
            reportParameters.Add(new ReportParameter("DateFrom", model.Year + "-" + model.Month));
            reportParameters.Add(new ReportParameter("DateTo", model.DateTo));
            reportParameters.Add(new ReportParameter("AdvanceName", datasources.FirstOrDefault().TafKeet));
            reportParameters.Add(new ReportParameter("Department", Department));//القسم
            reportParameters.Add(new ReportParameter("CompanyName", LongName));// اسم الشركة
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            reportParameters.Add(new ReportParameter("References", References));// المراجع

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
        public ActionResult EmployeeAdvanceDetectionReport(int id)
        {
            var model = new EmployeeAdvanceDetectionReportModel();

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EmployeeAdvanceDetectionReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
            model.EmployeeId = id;
            if (!HumanResource.AdvancePaymentReport.View(model))
                return RedirectToAction(nameof(Index));

            var datasources = new HashSet<EmployeeAdvanceDetection>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new EmployeeAdvanceDetection()
                {
                    JobNumber = row.JobNumber,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    EmployeeId = row.EmployeeId,
                    DeductionDate = row.DeductionDate,
                    InstallmentValue = row.InstallmentValue,
                    Rest = row.Rest,
                    PremiumumName = row.PremiumumName,
                });
            }

            ReportDataSource rdc = new ReportDataSource("EmployeeAdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف للموظف"));
            reportParameters.Add(new ReportParameter("EmployeeName", datasources.FirstOrDefault()?.EmployeeName));
            reportParameters.Add(new ReportParameter("Value", datasources.FirstOrDefault()?.Value.ToString()));
            reportParameters.Add(new ReportParameter("JobNumber", datasources.FirstOrDefault()?.JobNumber));
            reportParameters.Add(new ReportParameter("Rest", datasources.FirstOrDefault()?.Rest.ToString()));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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


