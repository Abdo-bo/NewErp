using Almotkaml.HR.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class SettlementAbsenceReportController : BaseController
    {
        // GET: SettlementAbsenceReport
        public ActionResult Index()
        {
            var model = HumanResource.SettlementAbsenceReport.Prepare();

            if (model == null)
                return HumanResourceState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SettlementAbsenceReportModel model, string search, FormCollection form, string savedModel)
        {
            //LoadModel(model, savedModel);

            //if (!Request.IsAjaxRequest())
            ////return Report(model, savedModel);
            ////return AjaxNotWorking();
            //{ 
            //switch (model.ReportType)
            //{

            //    case ReportType.AbsenceReport:
            //        return Report(model, savedModel);
            //    case ReportType.SanctionReport:
            //        return Report2(model, savedModel);

            //}
            string id;
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
            {
                //return Report(model, savedModel);
                //return AjaxNotWorking();

                switch (form["reportType"])
                {
                    case "ExportELReport":
                        id = "Exel";

                        return Report(model, savedModel, id);


                }

                switch (model.ReportType)
                {

                    case ReportType.AbsenceReport:
                        id = "PDF";
                        return Report(model, savedModel, id);
                    case ReportType.SanctionReport:
                        id = "PDF";
                        return Report2(model, savedModel, id);

                }
            }
            return AjaxIndex(model, search);


        }

        private PartialViewResult AjaxIndex(SettlementAbsenceReportModel model, string search)
        {
            //LoadModel(model, savedModel);
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.SettlementAbsenceReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(SettlementAbsenceReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SettlementAbsenceReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
            model.SanctionTypeList = loadedModel.SanctionTypeList;
        }

        public ActionResult Report(SettlementAbsenceReportModel model, string savedModel, string id = null)
        {
            var grid = new GridView();
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SettlementAbsenceReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.SettlementAbsenceReport.View(model))
                return HumanResourceState(model);

            var datasources = new HashSet<SettlementAbsenceReportGridRow>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new SettlementAbsenceReportGridRow()
                {
                    Note = row.Note,
                    Name = row.Name,
                    Center = row.Center,
                    Unit = row.Unit,
                    Division = row.Division,
                    Department = row.Department,
                    JobNumber = row.JobNumber,
                    NationalNumber = row.NationalNumber,
                    DaysCount = row.DaysCount,
                    AbsenceValue = row.AbsenceValue,
                });
                grid.DataSource = datasources;
                grid.DataBind();
            }

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم


            ReportDataSource rdc = new ReportDataSource("SettlementAbsence", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();

            reportParameters.Add(new ReportParameter("Date1", dateFrom.ToString("yyyy/MM/dd")));
            reportParameters.Add(new ReportParameter("Date2", dateTo.ToString("yyyy/MM/dd")));
            reportParameters.Add(new ReportParameter("Title", "كشف الغياب للموظفين"));
            reportParameters.Add(new ReportParameter("CompanyName", LongName));
            reportParameters.Add(new ReportParameter("Department", Department));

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

        public ActionResult Report2(SettlementAbsenceReportModel model, string savedModel, string id2 = null)
        {
            var grid = new GridView();
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SettlementAbsenceReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.SettlementAbsenceReport.ViewSanction(model))
                return HumanResourceState(model);

            var datasources = new HashSet<SettlementAbsenceReportGridRow>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new SettlementAbsenceReportGridRow()
                {
                    Note = row.Note,
                    Name = row.Name,
                    Center = row.Center,
                    Unit = row.Unit,
                    Division = row.Division,
                    Department = row.Department,
                    JobNumber = row.JobNumber,
                    NationalNumber = row.NationalNumber,
                    DaysCount = row.DaysCount,
                    AbsenceValue = row.AbsenceValue,
                });
                grid.DataSource = datasources;
                grid.DataBind();
            }

            DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم

            ReportDataSource rdc = new ReportDataSource("SettlementAbsence", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();

            reportParameters.Add(new ReportParameter("Date1", dateFrom.ToString("yyyy/MM/dd")));
            reportParameters.Add(new ReportParameter("Date2", dateTo.ToString("yyyy/MM/dd")));
            reportParameters.Add(new ReportParameter("Title", "كشف العقوبات للموظفين"));
            reportParameters.Add(new ReportParameter("CompanyName", LongName));
            reportParameters.Add(new ReportParameter("Department", Department));

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            if (id2 == "Exel")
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
}