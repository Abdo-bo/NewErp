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
    public class PremiumSettlementReportController : BaseController
    {
        // GET: PremiumSettlementReport
        public ActionResult Index()
        {
            var model = HumanResource.PremiumSettlementReport.Prepare();

            if (model == null)
                return HumanResourceState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(PremiumSettlementReportModel model, FormCollection form, string savedModel)
        {
            string id;
            //LoadModel(model, savedModel);
            LoadModel(model, form["savedModel"]);

            switch (form["reportType"])
            {
                case "ExportELReport":
                    id = "Exel";

                    return Report(model, savedModel, id);

                default:
                    id = "PDF";
                    if (!Request.IsAjaxRequest())
                        return Report(model, savedModel, id);
                    break;
            }

                        HumanResource.PremiumSettlementReport.Refresh(model);

            //if (!Request.IsAjaxRequest())
            //    return Report(model, savedModel);
            //return AjaxNotWorking();

            return AjaxIndex(model);
        }

        private PartialViewResult AjaxIndex(PremiumSettlementReportModel model)
        {
            //LoadModel(model, savedModel);
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(PremiumSettlementReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<PremiumSettlementReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.EmployeeGrid = loadedModel.EmployeeGrid;
        }

        public ActionResult Report(PremiumSettlementReportModel model, string savedModel,string id=null)
        {
            var grid = new GridView();
            LoadModel(model, savedModel);

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "PremiumAndDiscountReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.PremiumSettlementReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<ClipboardBankingLegal>();

            foreach (var row in model.GridPremium.OrderBy(e => e.JobNumber))
            {
                datasources.Add(new ClipboardBankingLegal()
                {
                    TafKeet = row.PremiumumName,

                    JobNumber = row.JobNumber,
                    financialnumberMinistry = row.financialnumberMinistry,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    //DeductionDate = row.DeductionDate,
                    InstallmentValue = row.InstallmentValue,
                    Rest = row.Rest,
                    CostCenterName = row.CostCenterName,
                });
                grid.DataSource = datasources;
                grid.DataBind();
            }

            var _dateMonth = HumanResource.Salary.GetMonthDate();
            //add by ali alherbade 26-05-2019
            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// æÍÏÉ ÇáãÑÊÈÇÊ
            var References = HumanResource.StartUp.CompanyInfo.References;//ÇáãÑÇÌÚ
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//ÇáãÑÇÞÈ ÇáãÇáí
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// ÇáÔÆæä ÇáãÇáíÉ
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// ÇÓã ÇáÔÑßÉ
            var Department = HumanResource.StartUp.CompanyInfo.Department;// ÇáÞÓã
            var _advanceName = datasources.FirstOrDefault()?.TafKeet;
            // end add 

            ReportDataSource rdc = new ReportDataSource("AdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "ßÔÝ ÈÇáÓáÝ ÇáÏÇÎáíÉ "));
            reportParameters.Add(new ReportParameter("DateFrom", _dateMonth));
            reportParameters.Add(new ReportParameter("DateTo", ""));
            // add by ali alherbade 26-05-2019
            reportParameters.Add(new ReportParameter("Department", Department));//ÇáÞÓã
            reportParameters.Add(new ReportParameter("CompanyName", LongName));// ÇÓã ÇáÔÑßÉ
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// ÇáÔÆæä ÇáãÇáíÉ
            reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//ÇáãÑÇÞÈ ÇáãÇáí
            reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//æÍÏÉ ÇáãÑÊÈÇÊ
            reportParameters.Add(new ReportParameter("References", References));// ÇáãÑÇÌÚ
            reportParameters.Add(new ReportParameter("AdvanceName", _advanceName));// ÇáÓáÝÉ
            //reportParameters.Add(new ReportParameter("InstrumentNumber", model.InstrumentNumber));
            //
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

                //LocalReport lr = new LocalReport();
                //string path = Path.Combine(Server.MapPath("~/Reports"), "PremiumSettlementReport.rdlc");
                //if (System.IO.File.Exists(path))
                //{
                //    lr.ReportPath = path;
                //}
                //else
                //{
                //    return RedirectToAction(nameof(Index));
                //}

                //if (!HumanResource.PremiumSettlementReport.View(model))
                //    return HumanResourceState(model);

                //var datasources = new HashSet<PremiumSettlementReportGridRow>();

                //foreach (var row in model.Grid)
                //{
                //    datasources.Add(new PremiumSettlementReportGridRow()
                //    {
                //        EmployeeName = row.EmployeeName,
                //        Month = row.Month,
                //        Value = row.Value,
                //        NationalNumber = row.NationalNumber,
                //        PremiumName = row.PremiumName
                //    });
                //}

                //DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
                //DateTime dateTo = Convert.ToDateTime(model.DateTo);
                //ReportDataSource rdc = new ReportDataSource("PremiumSettlement", datasources);
                //ReportParameterCollection reportParameters = new ReportParameterCollection
                //{
                //};

                //lr.SetParameters(reportParameters);
                //lr.DataSources.Add(rdc);
                //string mimeType;
                //string encoding;
                //string filenameextention;
                //string deviceinfo =
                //    "<DeviceInfo>" +
                //    "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                //    "</DeviceInfo>";
                //Warning[] warnings;
                //string[] stream;
                //var renderedBytes = lr.Render(
                //    "PDF",
                //    deviceinfo,
                //    out mimeType,
                //    out encoding,
                //    out filenameextention,
                //    out stream,
                //    out warnings);

                //return File(renderedBytes, mimeType);
            }
        }
    }
}