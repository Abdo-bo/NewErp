using Almotkaml.Accounting.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class BillCashReportController : BaseController
    {
        // GET: BillCashReport
        public ActionResult Index()
        {

            var model = Accounting.BillCash.Report();
            if (model == null)
                return AccountingState();
            return View(model);
        }


        public ActionResult DetailReport(DateTime? dateFrom, DateTime? dateTo)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "BillCashesDetailReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.BillCash.Report();
            var datasources = new HashSet<Models.BillCachReport>();

            foreach (var gridRow in model.BillCashReportGrid)
            {
                foreach (var detail in gridRow.DetailGrid)
                {
                    datasources.Add(new BillCachReport()

                    {

                        Date = gridRow.Date,
                        Number = gridRow.Number,
                        Receiver = gridRow.Receiver,
                        ToAccountingManualName = gridRow.ToAccountingManualName,
                        ToAccountingManualNumber = gridRow.ToAccountingManualNumber,
                        DocumentNumber = detail.DocumentNumber,
                        FromAccountingManualName = detail.FromAccountingManualName,
                        FromAccountingManualNumber = detail.FromAccountingManualNumber,
                        NameCostCenter = detail.CostCenterName,
                        Notes = detail.Notes,
                        AuthorizationNumber = detail.AuthorizationNumber,
                        Value = detail.Value,
                        ExchangeRate = detail.ExchangeRate,
                    });
                }
            }

            ReportDataSource rdc = new ReportDataSource("BillCashReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", "كشف اذونات الصرف النقدية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") + " الى تاريخ " + dateTo.GetValueOrDefault().ToString("dd-MM-yyyy")));

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            string mimeType;
            string encoding;
            string filenameextention;
            string deviceinfo =
                "<DeviceInfo>" +
                "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                "<PageWidth>11.69in</PageWidth>" +
                "<PageHeight>8.27in</PageHeight>" +
                //"<MarginTop>1in</MarginTop>" +
                //"<MarginLeft>1in</MarginLeft>" +
                //"<MarginRight>1in</MarginRight>" +
                //"<MarginBottom>1in</MarginBottom>" +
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

        public ActionResult Report(DateTime? dateFrom, DateTime? dateTo)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "BillCashesReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.BillCash.Report();
            var datasources = new HashSet<Models.BillCachReport>();

            foreach (var gridRow in model.BillCashReportGrid)
            {

                datasources.Add(new BillCachReport()
                {
                    Date = gridRow.Date,
                    Number = gridRow.Number,
                    Receiver = gridRow.Receiver,
                    ToAccountingManualName = gridRow.ToAccountingManualName,
                    ToAccountingManualNumber = gridRow.ToAccountingManualNumber,

                });
            }


            ReportDataSource rdc = new ReportDataSource("BillCashReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", "كشف اذونات الصرف النقدية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") + " الى تاريخ " + dateTo.GetValueOrDefault().ToString("dd-MM-yyyy")));

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            string mimeType;
            string encoding;
            string filenameextention;
            string deviceinfo =
                "<DeviceInfo>" +
                "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                "<PageWidth>11.69in</PageWidth>" +
                "<PageHeight>8.27in</PageHeight>" +
                "<MarginTop>1in</MarginTop>" +
                "<MarginLeft>1in</MarginLeft>" +
                "<MarginRight>1in</MarginRight>" +
                "<MarginBottom>1in</MarginBottom>" +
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
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "BillCashReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.BillCash.Find(id);
            if (model == null)
                return AccountingState();

            var datasources = model.DetailForm.BillDetailsGrid.Select(d => new BillCachReport()

            {
                Date = model.Date,
                Number = model.Number,
                Receiver = model.Receiver,
                ToAccountingManualName = model.ToManualForm.AccountingManualName,
                ToAccountingManualNumber = model.ToManualForm.AccountingManualNumber,

                DocumentNumber = d.DocumentNumber,
                FromAccountingManualName = d.FromAccountingManualName,
                FromAccountingManualNumber = d.FromAccountingManualNumber,
                NameCostCenter = d.CostCenterName,
                Notes = d.Notes,
                AuthorizationNumber = d.AuthorizationNumber,
                Value = d.Value,
                ExchangeRate = d.ExchangeRate,
                Deduction = d.Deduction
            });
            var word = new Maths.NumberToWord(model.DetailForm.BillDetailsGrid.Sum(r => r.Net())).ConvertToArabic();

            ReportDataSource rdc = new ReportDataSource("BillCashReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("CompanyName", ((ICompanyInfo)ViewBag.CompanyInfoModel).LongName),
                new ReportParameter("ReportParameter1", "نقــدي"),
                new ReportParameter("ReportParameter2",word),
            };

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