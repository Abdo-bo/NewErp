using Almotkaml.Accounting.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class ReceiptBondReportController : BaseController
    {
        // GET: ReceiptBondsReport
        public ActionResult Index()
        {
            var model = Accounting.ReceiptBond.Report();
            if (model == null)
                return AccountingState();

            return View(model);
        }


        public ActionResult DetailReport(DateTime? dateFrom, DateTime? dateTo)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ReceiptBondsDetailReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.ReceiptBond.Report();
            var datasources = new HashSet<Models.ReceiptBondReport>();

            foreach (var gridRow in model.ReceiptBondReportGrid)
            {
                foreach (var detail in gridRow.DetailGrid)
                {
                    datasources.Add(new ReceiptBondReport()
                    {
                        BondNumber = gridRow.BondNumber,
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

            ReportDataSource rdc = new ReportDataSource("ReceiptBond", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", "كشف سندات القبض الصكية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") + " الى تاريخ " + dateTo.GetValueOrDefault().ToString("dd-MM-yyyy")));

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
            string path = Path.Combine(Server.MapPath("~/Reports"), "ReceiptBondsReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.ReceiptBond.Report();
            var datasources = new HashSet<Models.ReceiptBondReport>();

            foreach (var gridRow in model.ReceiptBondReportGrid)
            {

                datasources.Add(new ReceiptBondReport()
                {
                    BondNumber = gridRow.BondNumber,
                    Date = gridRow.Date,
                    Number = gridRow.Number,
                    Receiver = gridRow.Receiver,
                    FromAccountingManualName = gridRow.FromAccountingManualName,
                    FromAccountingManualNumber = gridRow.FromAccountingManualNumber,

                });
            }


            ReportDataSource rdc = new ReportDataSource("ReceiptBond", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", "كشف سندات القبض الصكية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") + " الى تاريخ " + dateTo.GetValueOrDefault().ToString("dd-MM-yyyy")));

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
            string path = Path.Combine(Server.MapPath("~/Reports"), "ReceiptBondReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.ReceiptBond.Find(id);
            if (model == null)
                return AccountingState();

            var datasources = model.DetailForm.ReceiptDetailsGrid.Select(d => new ReceiptBondReport()

      
            {
                BondNumber = model.BondNumber,
                Date = model.Date,
                Number = model.Number,
                Receiver = model.Receiver,
                FromAccountingManualName = model.FromManualForm.AccountingManualName,
                FromAccountingManualNumber = model.FromManualForm.AccountingManualNumber,
                ToAccountingManualName = d.ToAccountingManualName,
                ToAccountingManualNumber = d.ToAccountingManualNumber,
                DocumentNumber = d.DocumentNumber,
                NameCostCenter = d.CostCenterName,
                Notes = d.Notes,
                AuthorizationNumber = d.AuthorizationNumber,
                Value = d.Value,
                 ExchangeRate = d.ExchangeRate,

            });

            var word = new Maths.NumberToWord(model.DetailForm.ReceiptDetailsGrid.Sum(r => r.Net())).ConvertToArabic();

            ReportDataSource rdc = new ReportDataSource("ReceiptBondReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", " صــك"));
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