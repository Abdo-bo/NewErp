using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class QualificationsReportController : BaseController
    {
        // GET: SettlementAbsenceReport
        public ActionResult Index()
        {
            var model = HumanResource.Qualification.Prepare();

            if (model == null)
                return HumanResourceState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(QualificationModel model, FormCollection form, string savedModel)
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

            //LoadModel(model, savedModel);

            HumanResource.Qualification.RefreshReport(model);

            //if (!Request.IsAjaxRequest())
            //    return Report(model, savedModel);
            //return AjaxNotWorking();

            return AjaxIndex(model, form);
        }

        private PartialViewResult AjaxIndex(QualificationModel model, FormCollection form)
        {
            //LoadModel(model, savedModel);
            if (form["search"] == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }


            HumanResource.Qualification.Report(model);

            return PartialView("_Form", model);
        }

        private void LoadModel(QualificationModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<QualificationModel>(savedModel);

            if (loadedModel == null)
                return;

            model.QualificationGrid = loadedModel.QualificationGrid;
        }

        public ActionResult Report(QualificationModel model, string savedModel,string id=null)
        {
            var grid = new GridView();
            LoadModel(model, savedModel);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "QualificationsReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            HumanResource.Qualification.Report(model);

            var datasources = new HashSet<QualificationsReport>();

            foreach (var row in model.QualificationGrid)
            {
                datasources.Add(new QualificationsReport()
                {
                    EmployeeName= row.EmployeeName,
                    Qualification =row.QualificationTypeName,
                    Specialty= row.SpecialtyName,
                    SubSpecialty = row.SubSpecialtyName,
                    ExactSpecialty= row.ExactSpecialtyName,
                    AquiredSpecialty=row.AquiredSpecialty,
                });
                grid.DataSource = datasources;
                grid.DataBind();
            }

            //DateTime dateFrom = Convert.ToDateTime(model.DateFrom);
            //DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ReportDataSource rdc = new ReportDataSource("QualificationsReport", datasources);
            //ReportParameterCollection reportParameters = new ReportParameterCollection
            //{
            //    //new ReportParameter("ReportParameter1", "كشف الغياب" ),
                //new ReportParameter("ReportParameter2",
                //    "من التاريخ : " + dateFrom.ToString("dd-MM-yyyy") + " حتى التاريخ : " +
                //    dateTo.ToString("dd-MM-yyyy")),
            //};

            //lr.SetParameters(reportParameters);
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

    }
}