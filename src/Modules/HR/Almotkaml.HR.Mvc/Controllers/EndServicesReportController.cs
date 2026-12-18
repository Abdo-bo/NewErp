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
    public class EndServicesReportController : BaseController
    {
        // GET: SettlementAbsenceReport
        public ActionResult Index()
        {
            var model = HumanResource.EndServicesReport.Prepare();

            if (model == null)
                return HumanResourceState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EndServicesReportModel model, string search, string savedModel, string LastSalariesReport, string CertificateOfLastPayment, string JobHistory)
        {
            LoadModel(model, savedModel);

            HumanResource.EndServicesReport.Refresh(model);

            if (LastSalariesReport != null)
            {
                var model2 = HumanResource.EndServicesReport.Index(model);

                return Report(model2);
            }

            if (CertificateOfLastPayment != null)
            {
                var model2 = HumanResource.EndServicesReport.Index(model);

                return Report2(model2);
            }

            if (JobHistory != null)
            {
                //var model2 = HumanResource.EndServicesReport.Index(model);

                return Report3(model);
            }




            if (!Request.IsAjaxRequest())
                return View(model);
            // return Report(model);
            //return AjaxNotWorking();
            //{ 

            //}
            return View(model);
            // return AjaxIndex(model, search);


        }

        private PartialViewResult AjaxIndex(EndServicesReportModel model, string search)
        {
            //LoadModel(model, savedModel);
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("Index", model);
            }

            if (!ModelState.IsValid)
                return PartialView("Index", model);

            if (!HumanResource.EndServicesReport.View(model))
                return AjaxHumanResourceState("Index", model);

            return PartialView("Index", model);
        }

        private void LoadModel(EndServicesReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<EndServicesReportModel>(savedModel);

            if (loadedModel == null)
                return;
            
            model.Grid = loadedModel.Grid;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
        }

        public ActionResult LastSalariesReport(EndServicesReportModel indexModel)
        {
            var model = HumanResource.EndServicesReport.Index(indexModel);

            return Report(model);
        }

        public ActionResult CertificateOfLastPayment(EndServicesReportModel indexModel)
        {
            var model = HumanResource.EndServicesReport.Index(indexModel);

            return Report2(model);
        }

        public ActionResult JobHistory(EndServicesReportModel indexModel)
        {
            var model = HumanResource.EndServicesReport.Index(indexModel);

            return Report3(indexModel);
        }

        public ActionResult Report(EndServicesReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "LastSalariesReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.EndServicesReport .View(model))
               return RedirectToAction(nameof(Index));;

            var datasources = new HashSet<LastSalariesReport1 >();

            foreach (var row in model.Grid)
            {
                datasources.Add(new LastSalariesReport1 ()
                {
                    SecurityNumber = row.SecurityNumber,
                    EmployeeName = row.EmployeeName,
                    MonthDate = row.MonthDate.ToString("yyyy-MM"),
                    BasicSalary = row.BasicSalary,
                    ExtraWork = row.ExtraWork,
                    Reward = row.Reward,
                    TotalSalary = row.TotalSalary,
                    CenterName = row.CenterName,
                    Year =row.MonthDate .Year 
                });
            }

            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم


            ReportDataSource rdc = new ReportDataSource("LastSalaries", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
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

        public ActionResult Report2(EndServicesReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CertificateOfLastPaymentReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.EndServicesReport.View2(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<CertificateOfLastPayment >();

            foreach (var row in model.Grid)
            {
                datasources.Add(new CertificateOfLastPayment()
                {

                    EmployeeName =row.EmployeeName ,
                    BankBranchName =row .BankBranchName ,
                    BankName =row.BankName +" فرع "+row .BankBranchName  ,
                    NextExtraDate =row.NextExtraDate ,
                    EndServicesDate =row.EndServicesDate ,
                    BasicSalary =row.BasicSalary, 
                    FinancialNumber =row.FinancialNumber ,
                    Degree ="الدرجة "+" " +row.Degree .ToString ()+"  "+"علاوة"+" "+ row.Bouns.ToString(),
                    Bouns =row.Bouns .ToString (),
                   BondNumber = row.BondNumber 
                    //Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(s => s.BasicSalary == row.BasicSalary).LastOrDefault(r => r.BasicSalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic(),

                });
            }
            //var _tafkeet = datasources.Sum(e => e.CompanyShare + e.EmployeeShare + e.SafeShare);
            //var SalartMonth = model.Year + " - " + model.Month;
            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم


            ReportDataSource rdc = new ReportDataSource("CertificateOfLastPayment", datasources);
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

        public ActionResult Report3(EndServicesReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "JobHistoryReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.EndServicesReport.View3(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<JobHistory>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new JobHistory()
                {

                    EmployeeName = row.EmployeeName,
                    SecurityNumber = row.SecurityNumber ,
                    BirthDate  = row.BirthDate.ToString(),
                    JobName  = row.JobName ,
                    causeOfEndService =
                                         row.CauseOfEndService == CauseOfEndService.Death ? "متوفي" :
                                         row.CauseOfEndService == CauseOfEndService.EndCollaborator ? "أنهاء تعاون" :
                                         row.CauseOfEndService == CauseOfEndService.EndDelegation ? "أنهاء ندب" :
                                         row.CauseOfEndService == CauseOfEndService.EndEmptied ? "أنهاء تفرغ" :
                                         row.CauseOfEndService == CauseOfEndService.EndOut ? "نقل خارجي" :
                                         row.CauseOfEndService == CauseOfEndService.EndService ? "أنهاء خدمة" :
                                         row.CauseOfEndService == CauseOfEndService.Quit ? "استقالة" :
                                         row.CauseOfEndService == CauseOfEndService.Retirement ? "تقاعد" :
                                         row.CauseOfEndService == CauseOfEndService.RetireOptional ? "تقاعد أختياري" : " ",
                             
                    EndServicesDate = row.EndServicesDate.ToString(),
                    DesignationResolutionDate  = row.DesignationResolutionDate.ToString(),
                    Degree = "الدرجة " +  new Maths.IntToWord(Math.Round(Convert .ToDecimal (row.Degree ), 3, MidpointRounding.AwayFromZero)).ConvertToArabic(),
                    DegreeNow = "الدرجة " + new Maths.IntToWord(Math.Round(Convert.ToDecimal(row.DegreeNow), 3, MidpointRounding.AwayFromZero)).ConvertToArabic(),


                });
            }



            ReportDataSource rdc = new ReportDataSource("JobHistoty", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("SocialSecurityFundBranch", model .SocialSecurityFundBranch));
            reportParameters.Add(new ReportParameter("InsuranceNumber", model.InsuranceNumber));
            reportParameters.Add(new ReportParameter("CompanySecurityNumber", model.CompanySecurityNumber));
            reportParameters.Add(new ReportParameter("FeaaDate", model.FeaaDate));
            reportParameters.Add(new ReportParameter("DegreeDate", model.DegreeDate));
            reportParameters.Add(new ReportParameter("StartWorkAgain", model.StartWorkAgain));
            reportParameters.Add(new ReportParameter("QuitWorkDateFrom", model.QuitWorkDateFrom));
            reportParameters.Add(new ReportParameter("QuitWorkDateTo", model.QuitWorkDateTo));
            reportParameters.Add(new ReportParameter("QuitwWorkCuse", model.QuitwWorkCuse));
            reportParameters.Add(new ReportParameter("Notes", model.Notes));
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