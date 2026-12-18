using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace Almotkaml.HR.Mvc.Controllers
{
    
    public class AlimonyReportController : BaseController
    {
        IList<decimal> dd = new List<decimal>();
        // GET: SocialSecurityFund
        public ActionResult Index()
        {
            var model = HumanResource.AlimonyReport .Prepare();
            if (model == null)
                return HumanResourceState();

            
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AlimonyReportModel model, string search, FormCollection form, string savedModel)
        {
            // LoadModel(model, savedModel);

            //if( HumanResource.AlimonyReport.Refresh(model))
            //     return HumanResourceState(); 

            // if (!Request.IsAjaxRequest())
            //     return Report(model);
            LoadModel(model, form["savedModel"]);
            string id;

            switch (form["reportType"])
            {
                case "ExportELReport":
                    id = "Exel";

                    return Report(model, id);

                default:
                    id = "PDF";
                    if (!Request.IsAjaxRequest())
                        return Report(model, id);
                    break;
            }


            return AjaxIndex(model, search);
        }
        private PartialViewResult AjaxIndex(AlimonyReportModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.AlimonyReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(AlimonyReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AlimonyReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
           
        }

        public ActionResult Report(AlimonyReportModel model,string id=null)
        {
            var grid = new GridView();
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AlimonyReport.rdlc");


            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.ReportEmbeddedResource = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
         
            if (!HumanResource.AlimonyReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<AlimonyReport>();

            foreach (var row in model.Grid.OrderBy(o => o.EmployeeName ))
            {
                if (row.Value  != 0)
                {
                    dd.Add(row.Value );
                    datasources.Add(new AlimonyReport()
                    {

                        EmployeeName = row.EmployeeName,
                        JobNumber = row.JobNumber,
                        Value = row.Value,
                        CourtName =row .CourtName ,
                        NationalNumber =row.NationalNumber ,
                        Rest = model.Grid.Where(s => s.CourtName == row.CourtName).Sum(r => r.Value),
                        TafKeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(s => s.EmployeeName == row.EmployeeName ).Sum(r => r.Value ), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    });
                    grid.DataSource = datasources;
                    grid.DataBind();
                }
            }

            //********************************************
          
            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            var UserName = HumanResource.StartUp.ApplicationUser.Title;
 

            ReportDataSource rdc = new ReportDataSource("AlimonyReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
           reportParameters.Add(new ReportParameter("PrintDate", DateTime .Now .ToString ("yyyy/MM/dd")));
            reportParameters.Add(new ReportParameter("BookNumber", model.BookNumber ));
            reportParameters.Add(new ReportParameter("BookDate", model .BookDate));
            reportParameters.Add(new ReportParameter("InstrumentNumber", model.InstrumentNumber ));
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            reportParameters.Add(new ReportParameter("References", References));// المراجع
            reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));// المراجع

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            if (id == "Exel")
            {

                string reportType = "Excel";//PrintType;
                string mimeType;
                string encoding;
                string fileNameextention = "xlsx";
                string deviceinfo =
                    "<DeviceInfo>" +
                        "<OutPutFormat>" + fileNameextention + "</OutPutFormat>" +
                        "<PageWidth>11.69in</PageWidth>" +
                        "<PageHeight>8.27in</PageHeight>" +
                        "<MarginTop>0.1in</MarginTop>" +
                        "<MarginLeft>0.1in</MarginLeft>" +
                        "<MarginRight>0.1in</MarginRight>" +
                        "<MarginBottom>0.1in</MarginBottom>" +
                     "</DeviceInfo>";
                Warning[] warnings;
                string[] stream;
                byte[] renderedBytes;
                renderedBytes = lr.Render(
                    reportType,
                    deviceinfo,
                    out mimeType,
                   out encoding,
                   out fileNameextention,
                   out stream,
                   out warnings);

                return File(renderedBytes, mimeType);

            }
            else
            {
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
}