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
    public class TaxReportController : BaseController
    {
        // GET: Tax
        public ActionResult Index()
        {
            var model = HumanResource.TaxReport.Prepare();
            if (model == null)
                return HumanResourceState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(TaxReportModel model, string search, FormCollection form, string savedModel)
        {
            //LoadModel(model, savedModel);

            //if (!Request.IsAjaxRequest())
            //    return Report(model);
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
        private PartialViewResult AjaxIndex(TaxReportModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.TaxReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(TaxReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<TaxReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }

        public ActionResult Report(TaxReportModel model, string id = null)
        {
            var grid = new GridView();
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "TaxReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.TaxReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<TaxReport>();

            decimal Tax = 0;
            foreach (var row in model.Grid)
            {
                Tax = Math.Round(
                   model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.IncomeTax), 3,
                   MidpointRounding.AwayFromZero)
                       + Math.Round(
                           model.Grid.Where(r => r.CostCenterId == row.CostCenterId)
                               .Sum(r => r.JihadTax), 3, MidpointRounding.AwayFromZero)
                       + Math.Round(
                           model.Grid.Where(r => r.CostCenterId == row.CostCenterId)
                               .Sum(r => r.StampTax), 3, MidpointRounding.AwayFromZero);
            }
            decimal tax = 0;
            foreach (var row in model.Grid)
            {
                tax = Math.Round(
                model.Grid.Where(r => r.JobNumber == row.JobNumber).Sum(r => r.IncomeTax), 3,
                MidpointRounding.AwayFromZero)
                    + Math.Round(
                        model.Grid.Where(r => r.JobNumber == row.JobNumber)
                            .Sum(r => r.JihadTax), 3, MidpointRounding.AwayFromZero)
                    + Math.Round(
                        model.Grid.Where(r => r.JobNumber == row.JobNumber)
                            .Sum(r => r.StampTax), 3, MidpointRounding.AwayFromZero);
                datasources.Add(new TaxReport()
                {
                    JobNumber = row.JobNumber,
                    Name = row.Name,
                    ExemptionTax = row.ExemptionTax,
                    IncomeTax = row.IncomeTax,
                    JihadTax = row.JihadTax,
                    NetSalary = row.NetSalary,
                    StampTax = row.StampTax,
                    SubjectSalary = row.SubjectSalary,
                    TotalSalary = row.TotalSalary,
                    TaxTotal = row.TaxSum,
                    CostCenterId = row.CostCenterId,
                    CostCenterName = row.CostCenterName,
                    FinancialNumber = row.FinancialNumber,
                    Tafkeet = new Maths.NumberToWord(Tax).ConvertToArabic()

                    //Date = //////
                });
                grid.DataSource = datasources;
                grid.DataBind();
            }
            var _tafkeet = datasources.Sum(e => e.IncomeTax + e.JihadTax + e.StampTax);
            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            var SalartMonth = model.Year + " - " + model.Month;

            ReportDataSource rdc = new ReportDataSource("TaxReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف الضرائب"));
            reportParameters.Add(new ReportParameter("CompanyName", ""));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            reportParameters.Add(new ReportParameter("References", References));// المراجع
            reportParameters.Add(new ReportParameter("Tafkeet", new Maths.NumberToWord(Math.Round(_tafkeet, 3, MidpointRounding.AwayFromZero)).ConvertToArabic()));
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
                //عرض كجدول

                //Response.ClearContent();
                //Response.Buffer = true;
                //Response.AddHeader("content-disposition", "attachment; filename=SummaryReport.xls");
                //Response.ContentType = "application/ms-excel";

                //Response.ContentEncoding = System.Text.Encoding.Unicode;
                //Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());

                //System.IO.StringWriter sw = new System.IO.StringWriter();
                //System.Web.UI.HtmlTextWriter hw = new HtmlTextWriter(sw);

                //grid.RenderControl(hw);

                //Response.Write(sw.ToString());
                //Response.End();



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