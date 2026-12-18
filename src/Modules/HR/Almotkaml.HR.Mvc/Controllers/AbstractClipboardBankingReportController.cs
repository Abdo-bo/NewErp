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
    
    public class AbstractClipboardBankingReportController : BaseController
    {
        IList<decimal> dd = new List<decimal>();
        // GET: SocialSecurityFund
        public ActionResult Index()
        {
            var model = HumanResource.AbstractClipboardBankingReport.Prepare();
            if (model == null)
                return HumanResourceState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AbstractClipboardBankingReportModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return Report(model);

            HumanResource.AbstractClipboardBankingReport.Refresh(model);

            return AjaxIndex(model, search);
        }
       
        private PartialViewResult AjaxIndex(AbstractClipboardBankingReportModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.AbstractClipboardBankingReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(AbstractClipboardBankingReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AbstractClipboardBankingReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }

        public ActionResult Report(AbstractClipboardBankingReportModel model)
        {
            //    LocalReport lr = new LocalReport();
            //    string path = Path.Combine(Server.MapPath("~/Reports"), "ClipboardBankingReport.rdlc");
            //    if (System.IO.File.Exists(path))
            //    {
            //        lr.ReportPath = path;
            //    }
            //    else
            //    {
            //        return RedirectToAction(nameof(Index));
            //    }

            //    if (!HumanResource.AbstractClipboardBankingReport.View(model))
            //        return AjaxHumanResourceState("_Form", model);

            //    var datasources = new HashSet<AbstractClipboardBanking>();
            //    foreach (var row in model.Grid.OrderBy(o => o.BankName))
            //    {
            //        if (row.FinalySalary != 0)
            //        {
            //            dd.Add(row.FinalySalary);
            //            datasources.Add(new AbstractClipboardBanking()
            //            {

            //                //CostCenterId = row.BankId,
            //                //JobNumber = row.JobNumber,
            //                //BondNumber = row.BondNumber,
            //                //EmployeeName = row.EmployeeName,
            //                //BankBranchId = row.BankId,
            //                //BankBranchName = row.BankName + " " + row.BankBranchName,
            //                //FinalySalary = row.FinalySalary,
            //                //NationalNumber = row.NationalNumber,
            //                //FinancialNumber =row.FinancialNumber ,
            //                //Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(s => s.BankBranchId == row.BankBranchId).Sum(r => r.FinalySalary ), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

            //            });
            //        }
            //    }


            //    var dsd = dd.Sum();
            //    var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            //    var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            //    var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            //    var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            //    var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            //    var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            //    var SalartMonth = model.Year +" - "+ model.Month;


            //    ReportDataSource rdc = new ReportDataSource("AbstractClipboardBanking", datasources);
            //    ReportParameterCollection reportParameters = new ReportParameterCollection();
            //    reportParameters.Add(new ReportParameter("Date", SalartMonth));
            //    reportParameters.Add(new ReportParameter("Title", "الحافظة المصرفية"));
            //    reportParameters.Add(new ReportParameter("Department", Department));//القسم
            //    reportParameters.Add(new ReportParameter("CompanyName", LongName));// اسم الشركة
            //    reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            //    reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            //    reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            //    reportParameters.Add(new ReportParameter("References", References));// المراجع
            //    reportParameters.Add(new ReportParameter("PrintDate", DateTime .Now .Date .ToString ("yyyy/MM/dd")));// المراجع
            //    lr.SetParameters(reportParameters);
            //    lr.DataSources.Add(rdc);
            //    string mimeType;
            //    string encoding;
            //    string filenameextention;
            //    string deviceinfo =
            //        "<DeviceInfo>" +
            //        "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
            //        "</DeviceInfo>";
            //    Warning[] warnings;
            //    string[] stream;
            //    byte[] renderedBytes;
            //    renderedBytes = lr.Render(
            //        "PDF",
            //        deviceinfo,
            //        out mimeType,
            //        out encoding,
            //        out filenameextention,
            //        out stream,
            //        out warnings);

            //    return File(renderedBytes, mimeType);
 
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AbstractClipboardBanking.rdlc");


            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.ReportEmbeddedResource = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.AbstractClipboardBankingReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            /// / // // //
            var datasources = new HashSet<AbstractClipboardBanking>();
            List<string> bank = new List<string>();
            foreach (var row in model.Grid/*.OrderBy(o => o.BankName)*/)
            {
                if (!bank.Contains(row.BankName + " " + row.BankBranchName) & ((row.BankName + " " + row.BankBranchName) != " "))
                {

                    bank.Add(row.BankName + " " + row.BankBranchName);

                }

            }
            foreach (var item in bank)
            {
                datasources.Add(new AbstractClipboardBanking()
                {
                    BankName = item,
                    Value = model.Grid
                            .Where(w => w.BankName + " " + w.BankBranchName == item)
                            .Sum(s => s.FinalySalary)

                });
            }
            
            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            var datePrint = model.Year + " - " + model.Month;
           
            ReportDataSource rdc = new ReportDataSource("AbstractCliboardBanking", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", datePrint));
            reportParameters.Add(new ReportParameter("Department", Department));//القسم
            reportParameters.Add(new ReportParameter("CompanyName", LongName));// اسم الشركة
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            reportParameters.Add(new ReportParameter("References", References));// المراجع

            //
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            //string reportType = "PDF";//PrintType;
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