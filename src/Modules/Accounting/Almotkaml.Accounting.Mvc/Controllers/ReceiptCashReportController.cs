using Almotkaml.Accounting.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ReceiptCashReportController : BaseController
    {
        // GET: ReceiptCashReport
        public ActionResult Index()
        {
            var model = Accounting.ReceiptCash.Report();
            if (model == null)
                return AccountingState();
            return View(model);
        }

        public ActionResult DetailReport(DateTime? dateFrom, DateTime? dateTo)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ReceiptCashsDetailReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.ReceiptCash.Report();
            var datasources = new HashSet<Models.ReceiptCashReport>();

            foreach (var gridRow in model.ReceiptCashReportGrid)
            {
                foreach (var detail in gridRow.DetailGrid)
                {
                    datasources.Add(new ReceiptCashReport()
                    {
                        Date = gridRow.Date,
                        Number = gridRow.Number,
                        Receiver = gridRow.Receiver,
                        FromAccountingManualName = gridRow.FromAccountingManualName,
                        FromAccountingManualNumber = gridRow.FromAccountingManualNumber,
                        ToAccountingManualName = detail.ToAccountingManualName,
                        ToAccountingManualNumber = detail.ToAccountingManualNumber,
                        DocumentNumber = detail.DocumentNumber,
                        NameCostCenter = detail.CostCenterName,
                        Notes = detail.Notes,
                        AuthorizationNumber = detail.AuthorizationNumber,
                        Value = detail.Value,
                        ExchangeRate = detail.ExchangeRate,
                    });
                }
            }

            ReportDataSource rdc = new ReportDataSource("ReceiptCashsReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", "كشف سندات القبض النقدية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") + " الى تاريخ " + dateTo.GetValueOrDefault().ToString("dd-MM-yyyy")));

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

        public ActionResult Report(DateTime? dateFrom, DateTime? dateTo)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ReceiptCashsReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.ReceiptCash.Report();
            var datasources = new HashSet<Models.ReceiptCashReport>();

            foreach (var gridRow in model.ReceiptCashReportGrid)
            {

                datasources.Add(new ReceiptCashReport()
                {
                    Date = gridRow.Date,
                    Number = gridRow.Number,
                    Receiver = gridRow.Receiver,
                    FromAccountingManualName = gridRow.FromAccountingManualName,
                    FromAccountingManualNumber = gridRow.FromAccountingManualNumber,

                });
            }


            ReportDataSource rdc = new ReportDataSource("ReceiptCashsReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", "كشف سندات القبض النقدية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") + " الى تاريخ " + dateTo.GetValueOrDefault().ToString("dd-MM-yyyy")));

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
            string path = Path.Combine(Server.MapPath("~/Reports"), "ReceiptCashReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.ReceiptCash.Find(id);

            if (model == null)
                return AccountingState();

            var datasources = model.DetailForm.ReceiptDetailsGrid.Select(d => new ReceiptCashStacoReport()
            {
                Date = model.Date,
                Number = model.Number,
                Receiver = model.Receiver,
                FromAccountingManualName = model.FromManualForm.AccountingManualName,
                FromAccountingManualNumber = model.FromManualForm.AccountingManualNumber,
                ToAccountingManualNumber = d.ToAccountingManualName,
                ToAccountingManualName = d.ToAccountingManualName,
                ExchangeRate = d.ExchangeRate,
                Value = d.Value,
                NameCostCenter = d.CostCenterName,
                BondNumberStaco = d.BondNumberStaco,
                OtherStaco = d.OtherStaco,
                BankSupplyNumberStaco = d.BankSupplyNumberStaco,
                BankNameStaco = d.BankNameStaco,
                ThatAboutStaco = d.ThatAboutStaco,
                AccountNumberStaco = d.AccountNumberStaco,
                AccountNumberListStaco = d.AccountNumberListStaco
            });

            var word = new Maths.NumberToWord(model.DetailForm.ReceiptDetailsGrid.Sum(r => r.Net())).ConvertToArabic();

            ReportDataSource rdc = new ReportDataSource("ReceiptCashReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", model.Number.ToString()));
            reportParameters.Add(new ReportParameter("CompanyName", ((ICompanyInfo)ViewBag.CompanyInfoModel).LongName));
            reportParameters.Add(new ReportParameter("ReportParameter2", word));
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