using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class EntryReportController : BaseController
    {
        // GET: EntryReport
        public ActionResult Index()
        {
            var model = Accounting.EntryReport.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EntryReportModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return DetailReport(model);

            //return AjaxNotWorking();

            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(EntryReportModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.EntryReport.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(EntryReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<EntryReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }



        public ActionResult DetailReport(EntryReportModel model)
        {
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EntryReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            model = Accounting.EntryReport.Report(model);

            var datasources = new HashSet<EntryReportView>();

            foreach (var e in model.Grid)
            {
                foreach (var detail in e.DetailGrid)
                {
                    datasources.Add(new EntryReportView()
                    {
                        AccountingManualId = detail.InfoReport.AccountingManualId,
                        Credit = detail.Credit,
                        Date = e.Date,
                        Statement = e.Statement,
                        EntryId = e.EntryId,
                        FatherAccountingLevelId = detail.InfoReport.FatherAccountingLevelId,
                        FatherName = detail.InfoReport.FatherName,
                        FatherNumber = detail.InfoReport.FatherNumber,
                        GrandFatherAccountingLevelId = detail.InfoReport.GrandFatherAccountingLevelId,
                        GrandFatherName = detail.InfoReport.GrandFatherName,
                        GrandFatherNumber = detail.InfoReport.GrandFatherNumber,
                        Number = e.GetNumber(),
                        SonAccountingLevelId = detail.InfoReport.SonAccountingLevelId,
                        SonName = detail.InfoReport.SonName,
                        SonNumber = detail.InfoReport.SonNumber,
                        Type = typeof(EntryType).DisplayFieldName(detail.InfoReport.Type.ToString()),
                        FatherType = detail.InfoReport.FatherType == AccountingType.Debt
                            ? 1
                            : 2,
                        Debt = detail.Debt,
                        GrandFatherType = detail.InfoReport.GrandFatherType == AccountingType.Debt
                            ? 1
                            : 2,
                        Name = detail.CostCenterName,
                        DocumentNumber = detail.DocumentNumber,
                        EntryDetailId = detail.EntryDetailId,

                        IsDeported = detail.IsDeported,
                    });
                }
            }

            ReportDataSource rdc = new ReportDataSource("EntryReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", "22"));
            //reportParameters.Add(new ReportParameter("ReportParameter2", "من التاريخ : " + model.DateFrom + " حتى التاريخ : " + model.DateTo));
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


        public ActionResult ReportById(long id)
        {
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EntryStacoReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.NewEntry.Find(id);

            var datasources = model.DetailForm.DetailGrid.Select(e => new EntryReportView()
            {
                AccountingManualId = e.InfoReport.AccountingManualId,
                Credit = e.Credit,
                Date = model.Date,
                Statement = model.Statement,
                DocumentNumber = e.DocumentNumber,
                EntryDetailId = e.EntryDetailId,
                EntryId = model.EntryId,
                FatherAccountingLevelId = e.InfoReport.FatherAccountingLevelId,
                FatherName = e.InfoReport.FatherName,
                FatherNumber = e.InfoReport.FatherNumber,
                GrandFatherAccountingLevelId = e.InfoReport.GrandFatherAccountingLevelId,
                GrandFatherName = e.InfoReport.GrandFatherName ?? e.InfoReport.FatherName,
                GrandFatherNumber = e.InfoReport.GrandFatherNumber ?? e.InfoReport.FatherNumber,
                Name = e.CostCenterName,
                Number = model.GetNumber(),
                SonAccountingLevelId = e.InfoReport.SonAccountingLevelId,
                SonName = e.InfoReport.SonName,
                SonNumber = e.InfoReport.SonNumber,
                Type = typeof(EntryType).DisplayFieldName(e.InfoReport.Type.ToString()),
                FatherType = e.InfoReport.FatherType == AccountingType.Debt
                ? 1
                : 2,
                Debt = e.Debt,
                GrandFatherType = e.InfoReport.GrandFatherType == AccountingType.Debt
                ? 1
                : 2,
                IsDeported = e.IsDeported
            });

            ReportDataSource rdc = new ReportDataSource("EntryReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Division", ((ICompanyInfo)ViewBag.CompanyInfoModel).DivisonInGovernment));
            reportParameters.Add(new ReportParameter("CompanyName", ((ICompanyInfo)ViewBag.CompanyInfoModel).LongName));
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            string mimeType;
            string encoding;
            string filenameextention;
            string deviceinfo =
                "<DeviceInfo>" +
                "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                "<PageWidth>8.27in</PageWidth>" +
                "<PageHeight>8.27in</PageHeight>" +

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

        public class EntryReport1
        {
            public long AccountingManualId { get; set; }
            public long EntryDetailId { get; set; }
            public long SonAccountingLevelId { get; set; }
            public string SonName { get; set; }
            public string SonNumber { get; set; }
            public long FatherAccountingLevelId { get; set; }
            public string FatherName { get; set; }
            public string FatherNumber { get; set; }
            public long GrandFatherAccountingLevelId { get; set; }
            public string GrandFatherName { get; set; }
            public string GrandFatherNumber { get; set; }
            public decimal Credit { get; set; }
            public decimal Debt { get; set; }
            public string DocumentNumber { get; set; }
            public string Date { get; set; }
            public string Number { get; set; }
            public EntryType Type { get; set; }
            public string Description { get; set; }
            public string Name { get; set; }
            public long EntryId { get; set; }
            public AccountingType FatherType { get; set; }
            public AccountingType GrandFatherType { get; set; }

        }

    }
}