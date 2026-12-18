using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class SalariesSubundedReportController : BaseController
    {
        // GET: SocialSecurityFund
        public ActionResult Index()
        {
            var model = HumanResource.SalariesSubundedReport.Prepare();
            if (model == null)
                return HumanResourceState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SalariesSubundedReportModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);
            HumanResource.SalariesSubundedReport.Refresh(model);
            if (!Request.IsAjaxRequest())
                return Report(model);
            
            return AjaxIndex(model, search);
        }
        private PartialViewResult AjaxIndex(SalariesSubundedReportModel model, string search)
        {

            HumanResource.SalariesSubundedReport.Refresh(model);

            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.SalariesSubundedReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(SalariesSubundedReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SalariesSubundedReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }

        public ActionResult Report(SalariesSubundedReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "HistoreySubsended.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.SalariesSubundedReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SalariesSubundedReport>();


            foreach (var row in model.Grid)
            {

                datasources.Add(new SalariesSubundedReport()
                {
                    FinancialNumber = row.FinancialNumber,
                    EmployeeName  = row.EmployeeName ,
                    MonthDate = row.MonthDate ,
                    FinalySalary  = row.FinalSalary,
                    SubsendedStatus = row.SubsendedStatus ? "تم الإفراج" : "موقوف",
                    SubsendedNote = row.SubsendedNote

                });
            }
            //var _tafkeet = datasources.Sum(e => e.CompanyShare + e.EmployeeShare + e.SafeShare);
            var SalartMonth = model.Year + " - " + model.Month;
            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
           

            ReportDataSource rdc = new ReportDataSource("SalariesSubunded", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            //reportParameters.Add(new ReportParameter("Date", SalartMonth));
            //reportParameters.Add(new ReportParameter("Tafkeet", new Maths.NumberToWord(Math.Round(_tafkeet.Value, 3, MidpointRounding.AwayFromZero)).ConvertToArabic()));
            //reportParameters.Add(new ReportParameter("Month", model.Year + "-" + model.Month));//
            //reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            //reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            //reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            //reportParameters.Add(new ReportParameter("References", References));// المراجع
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