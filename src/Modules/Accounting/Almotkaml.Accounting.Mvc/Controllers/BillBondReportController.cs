using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class BillBondReportController : BaseController
    {
        // GET: BillBondReport
        public ActionResult Index()
        {
            var model = Accounting.BillBond.Report();
            if (model == null)
                return AccountingState();

            return View(model);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Index(BillBondReportModel model)
        //{

        //    return View(model);
        //}

        public ActionResult DetailReport(DateTime? dateFrom, DateTime? dateTo)
        {
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "BillBondsDetailReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.BillBond.Report();

            var datasources = new HashSet<BillBondReport>();

            foreach (var gridRow in model.BillBondReportGrid)
            {
                foreach (var detail in gridRow.DetailGrid)
                {
                    datasources.Add(new BillBondReport()
                    {
                        BondNumber = gridRow.BondNumber,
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
                        Deduction = detail.Deduction
                    });
                }
            }

            ReportDataSource rdc = new ReportDataSource("BillBondReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1",
                    "كشف اذونات الصرف الصكية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") +
                    " الى تاريخ " + dateTo.GetValueOrDefault().ToString("dd-MM-yyyy"))
            };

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
            string path = Path.Combine(Server.MapPath("~/Reports"), "BillBondsReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.BillBond.Report();
            var datasources = new HashSet<BillBondReport>();

            foreach (var gridRow in model.BillBondReportGrid)
            {

                datasources.Add(new BillBondReport()
                {
                    BondNumber = gridRow.BondNumber,
                    Date = gridRow.Date,
                    Number = gridRow.Number,
                    Receiver = gridRow.Receiver,
                    ToAccountingManualName = gridRow.ToAccountingManualName,
                    ToAccountingManualNumber = gridRow.ToAccountingManualNumber,

                });
            }


            ReportDataSource rdc = new ReportDataSource("BillBondReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            new ReportParameter("CompanyName", ((ICompanyInfo)ViewBag.CompanyInfoModel).LongName);
            reportParameters.Add(new ReportParameter("ReportParameter1", "كشف اذونات الصرف الصكية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") + " الى تاريخ " + dateTo.GetValueOrDefault().ToString("dd-MM-yyyy")));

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
            var lr = new LocalReport();
            var path = Path.Combine(Server.MapPath("~/Reports"), "BillBondReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.BillBond.Find(id);
            if (model == null)
                return AccountingState();

            var datasources = model.DetailForm.BillDetailsGrid.Select(d => new BillBondReport()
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
            var deductionSum = model.DetailForm.BillDetailsGrid.Sum(r => r.Deduction);
            var net = model.DetailForm.BillDetailsGrid.Sum(r => r.Net());
            var rdc = new ReportDataSource("BillBondReport", datasources);
            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("CompanyName", ((ICompanyInfo)ViewBag.CompanyInfoModel).LongName),
            new ReportParameter("ReportParameter1", " نقــدي"),
                new ReportParameter("ReportParameter2", word),
                //new ReportParameter("BondNumber", model.BondNumber.ToString()),
                //new ReportParameter("ToAccountManualName", model.ToManualForm.AccountingManualName),
                //new ReportParameter("ValueTotal", word),
                //new ReportParameter("ToAccountManualNumber", model.ToManualForm.AccountingManualNumber),
                //new ReportParameter("Net", (net - deductionSum).ToString("##,##0.000"))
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

        public ActionResult GovenrmentReportById(long id)
        {
            var lr = new LocalReport();
            var path = Path.Combine(Server.MapPath("~/Reports"), "GovernmentBill-noAuthoriztion.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.GovernmentBill.Find(id);

            var datasource = model.EntryGrid.Select(r => new EntryReportView()
            {
                AccountingManualId = r.InfoReport.AccountingManualId,
                Credit = r.Credit,
                Date = model.Date,
                Statement = model.Statement,
                EntryId = 0,
                FatherAccountingLevelId = r.InfoReport.FatherAccountingLevelId,
                FatherName = r.InfoReport.GrandFatherName != null ? r.InfoReport.FatherName : r.InfoReport.SonName,
                FatherNumber = r.InfoReport.GrandFatherName != null ? r.InfoReport.FatherNumber : r.InfoReport.SonNumber,
                GrandFatherAccountingLevelId = r.InfoReport.GrandFatherAccountingLevelId,
                GrandFatherName = r.InfoReport.GrandFatherName ?? r.InfoReport.FatherName,
                GrandFatherNumber = r.InfoReport.GrandFatherNumber ?? r.InfoReport.FatherNumber ,
                Number = "",
                SonAccountingLevelId = r.InfoReport.SonAccountingLevelId,
                SonName = r.InfoReport.GrandFatherName != null ? r.InfoReport.SonName :"",
                SonNumber = r.InfoReport.GrandFatherName != null ? r.InfoReport.SonNumber:"",
                Type = typeof(EntryType).DisplayFieldName(r.InfoReport.Type.ToString()),
                FatherType = r.InfoReport.FatherType == AccountingType.Debt
                            ? 1
                            : 2,
                Debt = r.Debt,
                GrandFatherType = r.InfoReport.GrandFatherType == AccountingType.Debt
                            ? 1
                            : 2,
                Name = r.CostCenterName,
                DocumentNumber = r.DocumentNumber,
                EntryDetailId = r.EntryDetailId,
                IsDeported = r.IsDeported,
                CreditDirham = r.Credit.ToLyd(DecimalPart.Second),
                CreditValue = r.Credit.ToLyd(DecimalPart.First),
                DebtDirham = r.Debt.ToLyd(DecimalPart.Second),
                DebtValue = r.Debt.ToLyd(DecimalPart.First),
                Tafkeet = new Maths.NumberToWord(r.Debt).ConvertToArabic(),
                AuthorizationNumber = r.AuthorizationNumber,
                TotalAuthorizedAmount = r.TotalAuthorizedAmount.ToLyd(DecimalPart.First),
                TotalAuthorizedAmountDirham = r.TotalAuthorizedAmount.ToLyd(DecimalPart.Second),
                TotalAuthorizationsToDate = r.TotalAuthorizedAmount.ToLyd(DecimalPart.First),
                TotalAuthorizationsToDateDirham = r.TotalAuthorizedAmount.ToLyd(DecimalPart.Second),
                BalanceAfter = r.BalanceAfter.ToLyd(DecimalPart.First),
                BalanceAfterDirham = r.BalanceAfter.ToLyd(DecimalPart.Second),
            });

            return model.DetailForm.DetailsGrid.Count() > 1
             ? PrintMultiDebtAccount(model, lr, datasource)
             : PrintSingleDebtAccount(model, lr, datasource);

          
        }

        public ActionResult PrintSingleDebtAccount(GovernmentBillFormModel model, LocalReport lr, IEnumerable<EntryReportView> datasource)
        {
            var detail = model.DetailForm.DetailsGrid.FirstOrDefault();


            if (detail == null)
                return RedirectToAction("Edit", "GovernmentBill");

            var rdc = new ReportDataSource("EntryReport", datasource);

            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("RegistrationNumber", model.RecordNumber.ToString()),
                new ReportParameter("FundBook", model.FundBook.ToString()),
                new ReportParameter("Date", model.Date),
                new ReportParameter("Number", model.Number.ToString()),
                new ReportParameter("Division", model.Division),
                new ReportParameter("Branch", model.Branch),
                new ReportParameter("Door", model.AccountingManualList.FirstOrDefault(a => a.AccountingManualId == model.GrandManualId)?.Name),
                new ReportParameter("Clause", model.DebtManualForm.AccountingManualName/*model.DebtManualForm.Grid.FirstOrDefault().ToString()*/),
                new ReportParameter("DistractedTo", model.Receiver),
                new ReportParameter("Statement", detail.Statement.Contains("\n") ? detail.Statement.Ellipsis(250) : detail.Statement.Ellipsis(295)),
                new ReportParameter("Value1", detail.Value.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham1", detail.Value.ToLyd(DecimalPart.Second)),
                new ReportParameter("Value2", model.ExtraValue?.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham2", model.ExtraValue?.ToLyd(DecimalPart.Second)),
                // add by ali alherbade 18-07-2019
                new ReportParameter("ExtraAccount2", model.TaxStampAccount),
                new ReportParameter("Value3", model.TaxStamp?.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham3", model.TaxStamp?.ToLyd(DecimalPart.Second)),
                //
                new ReportParameter("Tafkeet", new Maths.NumberToWord(model.TotalValue).ConvertToArabic()),
                new ReportParameter("TotalValue", model.TotalValue.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalDirham", model.TotalValue.ToLyd(DecimalPart.Second)),
                new ReportParameter("BondNumber", model.BondNumber + " / " + model.CreditForm.AccountingManualName),
                new ReportParameter("TotalAuthorizedAmount", detail.TotalAuthorizedAmount.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalAuthorizedAmountDirham", detail.TotalAuthorizedAmount.ToLyd(DecimalPart.Second)),
                new ReportParameter("TotalAuthorizationsToDate", detail.TotalAuthorizationsToDate.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalAuthorizationsToDateDirham", detail.TotalAuthorizationsToDate.ToLyd(DecimalPart.Second)),
                new ReportParameter("BalanceAfter", detail.BalanceAfter.ToLyd(DecimalPart.First)),
                new ReportParameter("BalanceAfterDirham", detail.BalanceAfter.ToLyd(DecimalPart.Second)),
                new ReportParameter("AuthorizationsRecordPaper", detail.AuthorizationsRecordPaper.ToLyd(DecimalPart.First)),
                new ReportParameter("AuthorizationsRecordPaperDirham", detail.AuthorizationsRecordPaper.ToLyd(DecimalPart.Second)),
                new ReportParameter("Authorization", model.AuthorizationList.FirstOrDefault(a => a.AuthorizationId == model.AuthorizationId)?.AuthorizationNumber),
                new ReportParameter("ExtraAccount", model.TaxAccount),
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

        public ActionResult PrintMultiDebtAccount(GovernmentBillFormModel model, LocalReport lr, IEnumerable<EntryReportView> datasource)
        {
            var firstDetail = model.DetailForm.DetailsGrid.FirstOrDefault();

            if (firstDetail == null)
                return RedirectToAction("Edit", "GovernmentBill");

            var sumValue = model.DetailForm.DetailsGrid.Sum(r => r.Value);

            var rdc = new ReportDataSource("EntryReport", datasource);

            var reportParameters = new ReportParameterCollection
            {  new ReportParameter("RegistrationNumber", model.RecordNumber.ToString()),
                new ReportParameter("FundBook", model.FundBook.ToString()),
                new ReportParameter("Date", model.Date),
                new ReportParameter("Number", model.Number.ToString()),
                new ReportParameter("Division", model.Division),
                new ReportParameter("Branch", model.Branch),
                new ReportParameter("Door", model.AccountingManualList.FirstOrDefault(a => a.AccountingManualId == model.GrandManualId)?.Name),
                new ReportParameter("Clause", model.DebtManualForm.AccountingManualName/*model.DebtManualForm.Grid.FirstOrDefault().ToString()*/),
                new ReportParameter("DistractedTo", model.Receiver),
                new ReportParameter("Statement", model.Statement.Contains("\n") ? model.Statement.Ellipsis(250) : model.Statement.Ellipsis(295)),
                new ReportParameter("Value1", model.Value.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham1", model.Value.ToLyd(DecimalPart.Second)),
                new ReportParameter("Value2", model.ExtraValue?.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham2", model.ExtraValue?.ToLyd(DecimalPart.Second)),
                // add by ali alherbade 18-07-2019
                new ReportParameter("ExtraAccount2", model.TaxStampAccount),
                new ReportParameter("Value3", model.TaxStamp?.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham3", model.TaxStamp?.ToLyd(DecimalPart.Second)),
                //
                new ReportParameter("Tafkeet", new Maths.NumberToWord(model.TotalValue).ConvertToArabic()),
                new ReportParameter("TotalValue", model.TotalValue.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalDirham", model.TotalValue.ToLyd(DecimalPart.Second)),
                new ReportParameter("BondNumber", model.BondNumber + " / " + model.CreditForm.AccountingManualName),
                new ReportParameter("TotalAuthorizedAmount", model.TotalAuthorizedAmount.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalAuthorizedAmountDirham", model.TotalAuthorizedAmount.ToLyd(DecimalPart.Second)),
                new ReportParameter("TotalAuthorizationsToDate", model.TotalAuthorizationsToDate.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalAuthorizationsToDateDirham", model.TotalAuthorizationsToDate.ToLyd(DecimalPart.Second)),
                new ReportParameter("BalanceAfter", model.BalanceAfter.ToLyd(DecimalPart.First)),
                new ReportParameter("BalanceAfterDirham", model.BalanceAfter.ToLyd(DecimalPart.Second)),
                new ReportParameter("AuthorizationsRecordPaper", model.AuthorizationsRecordPaper.ToLyd(DecimalPart.First)),
                new ReportParameter("AuthorizationsRecordPaperDirham", model.AuthorizationsRecordPaper.ToLyd(DecimalPart.Second)),
                new ReportParameter("Authorization", model.AuthorizationList.FirstOrDefault(a => a.AuthorizationId == model.AuthorizationId)?.AuthorizationNumber),
                new ReportParameter("ExtraAccount", model.TaxAccount),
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