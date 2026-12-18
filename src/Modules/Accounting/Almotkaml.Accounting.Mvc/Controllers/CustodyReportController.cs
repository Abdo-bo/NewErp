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
    public class CustodyReportController : BaseController
    {
        // GET: CustodyReport
        public ActionResult Index()
        {

            var model = Accounting.Custody.Report();
            if (model == null)
                return AccountingState();
            return View(model);
        }


        public ActionResult DetailReport(DateTime? dateFrom, DateTime? dateTo)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustodiesDetailReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.Custody.Report();
            var datasources = new HashSet<CustodyReport>();

            foreach (var gridRow in model.CustodyReportGrid)
            {
                foreach (var detail in gridRow.DetailGrid)
                {
                    datasources.Add(new CustodyReport()

                    {

                        Date = gridRow.Date,
                        Number = gridRow.Number,
                        ToAccountingManualName = gridRow.ToAccountingManualName,
                        ToAccountingManualNumber = gridRow.ToAccountingManualNumber,
                        DocumentNumber = detail.DocumentNumber,
                        FromAccountingManualName = detail.FromAccountingManualName,
                        FromAccountingManualNumber = detail.FromAccountingManualNumber,
                        NameCostCenter = detail.CostCenterName,
                        Notes = detail.Notes,
                        Value = detail.Value,
                        ExchangeRate = detail.ExchangeRate,
                    });
                }
            }

            var rdc = new ReportDataSource("CustodyReport", datasources);
            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1",
                    "كشف اذونات الصرف النقدية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") +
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
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustodiesReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.Custody.Report();
            var datasources = new HashSet<CustodyReport>();

            foreach (var gridRow in model.CustodyReportGrid)
            {

                datasources.Add(new CustodyReport()
                {
                    Date = gridRow.Date,
                    Number = gridRow.Number,
                    ToAccountingManualName = gridRow.ToAccountingManualName,
                    ToAccountingManualNumber = gridRow.ToAccountingManualNumber,

                });
            }


            var rdc = new ReportDataSource("CustodyReport", datasources);
            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1",
                    "كشف اذونات الصرف النقدية من تاريخ : " + dateFrom.GetValueOrDefault().ToString("dd-MM-yyyy") +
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



        public ActionResult ReportById(long id)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustodyReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.Custody.Find(id);
            if (model == null)
                return AccountingState();

            var datasources = model.DetailForm.CustodyDetailsGrid.Select(d => new CustodyReport()
            {
                Date = model.Date,
                Number = model.Number,
                ToAccountingManualName = model.ToManualForm.AccountingManualName,
                ToAccountingManualNumber = model.ToManualForm.AccountingManualNumber,
                DocumentNumber = d.DocumentNumber,
                FromAccountingManualName = d.FromAccountingManualName,
                FromAccountingManualNumber = d.FromAccountingManualNumber,
                NameCostCenter = d.CostCenterName,
                Notes = d.Notes.Ellipsis(),
                Value = d.Value,
                ExchangeRate = d.ExchangeRate,
            });
            var word = new Maths.NumberToWord(model.DetailForm.CustodyDetailsGrid.Sum(r => r.Net())).ConvertToArabic();

            var rdc = new ReportDataSource("BillCashReport", datasources);
            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("CompanyName", ((ICompanyInfo)ViewBag.CompanyInfoModel).LongName),
                new ReportParameter("RelatedLabel", model.RelatedManualFormId > 0 ? "صـــــرفت من :" : ""),
                new ReportParameter("RelatedAccount", model.RelatedManualForm?.Name),
                new ReportParameter("ReportParameter2", word)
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

        public ActionResult GovenrmentReportById(long id)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "GovernmentBill.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = Accounting.GovernmentCustody.Find(id);

            var datasource = model.EntryGrid.Select(r => new EntryReportView()
            {
                AccountingManualId = r.InfoReport.AccountingManualId,
                Credit = r.Credit,
                CreditDirham = r.Credit.ToLyd(DecimalPart.Second),
                CreditValue = r.Credit.ToLyd(DecimalPart.First),
                Date = model.Date,
                Statement = model.Statement,
                EntryId = 0,
                FatherAccountingLevelId = r.InfoReport.FatherAccountingLevelId,
                FatherName = r.InfoReport.GrandFatherName != null ? r.InfoReport.FatherName : r.InfoReport.SonName,
                FatherNumber = r.InfoReport.GrandFatherName != null ? r.InfoReport.FatherNumber : r.InfoReport.SonNumber,
                GrandFatherAccountingLevelId = r.InfoReport.GrandFatherAccountingLevelId,
                GrandFatherName = r.InfoReport.GrandFatherName ?? r.InfoReport.FatherName,
                GrandFatherNumber = r.InfoReport.GrandFatherNumber ?? r.InfoReport.FatherNumber,
                Number = "",
                SonAccountingLevelId = r.InfoReport.SonAccountingLevelId,
                SonName = r.InfoReport.SonName ,
                SonNumber =  r.InfoReport.SonNumber,
                Type = typeof(EntryType).DisplayFieldName(r.InfoReport.Type.ToString()),
                FatherType = r.InfoReport.FatherType == AccountingType.Debt
                ? 1
                : 2,
                Debt = r.Debt,

                DebtDirham = r.Debt.ToLyd(DecimalPart.Second),
                DebtValue = r.Debt.ToLyd(DecimalPart.First),
                GrandFatherType = r.InfoReport.GrandFatherType == AccountingType.Debt
                ? 1
                : 2,
                Name = r.CostCenterName,
                DocumentNumber = r.DocumentNumber,
                EntryDetailId = r.EntryDetailId,
                IsDeported = r.IsDeported,
                Tafkeet = new Maths.NumberToWord(r.Debt).ConvertToArabic(),
                AuthorizationNumber=r.AuthorizationNumber,
                TotalAuthorizedAmount=r.TotalAuthorizedAmount.ToLyd(DecimalPart.First),
                TotalAuthorizedAmountDirham= r.TotalAuthorizedAmount.ToLyd(DecimalPart.Second),
                TotalAuthorizationsToDate= r.TotalAuthorizedAmount.ToLyd(DecimalPart.First),
                TotalAuthorizationsToDateDirham= r.TotalAuthorizedAmount.ToLyd(DecimalPart.Second),
                BalanceAfter = r.BalanceAfter.ToLyd(DecimalPart.First),
                BalanceAfterDirham= r.BalanceAfter.ToLyd(DecimalPart.Second),
            });

            return model.DetailForm.DetailsGrid.Count() > 1
                ? PrintMultiDebtAccount(model, lr, datasource)
                : PrintSingleDebtAccount(model, lr, datasource);
        }

        public ActionResult PrintSingleDebtAccount(GovernmentCustodyFormModel model, LocalReport lr, IEnumerable<EntryReportView> datasource)
        {
            var detail = model.DetailForm.DetailsGrid.FirstOrDefault();

            if (detail == null)
                return RedirectToAction("Edit", "GovernmentCustody");

            var rdc = new ReportDataSource("EntryReport", datasource);

            var reportParameters = new ReportParameterCollection
            {
               new ReportParameter("RegistrationNumber", model.RecordNumber.ToString()),
                new ReportParameter("FundBook", model.FundBook.ToString()),
                new ReportParameter("Date", model.Date),
                new ReportParameter("Number", model.Number.ToString()),
                new ReportParameter("Division", model.Division),
                new ReportParameter("Branch", model.Branch),
                //new ReportParameter("Door", model.AccountingManualList.FirstOrDefault(l => l.AccountingManualId == model.GrandManualId)?.Name),
                new ReportParameter("Door","خارج الميزانية"),
                new ReportParameter("Clause",string.Join("،",model.DetailForm.DetailsGrid.Select(g=> g.DebtAccountName))),
                new ReportParameter("DistractedTo", model.Receiver),
                new ReportParameter("Statement", model.Statement.Contains("\n") ? model.Statement.Ellipsis(250) : model.Statement.Ellipsis(295)),
                new ReportParameter("Value1", detail.Value.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham1", detail.Value.ToLyd(DecimalPart.Second)),
                new ReportParameter("Tafkeet", new Maths.NumberToWord(detail.Value).ConvertToArabic()),
                new ReportParameter("TotalValue", detail.Value.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalDirham", detail.Value.ToLyd(DecimalPart.Second)),
                new ReportParameter("BondNumber", model.BondNumber + " / " + model.CreditForm.AccountingManualName),
                new ReportParameter("TotalAuthorizedAmount", ""),
                new ReportParameter("TotalAuthorizedAmountDirham", ""),
                new ReportParameter("TotalAuthorizationsToDate", ""),
                new ReportParameter("TotalAuthorizationsToDateDirham", ""),
                new ReportParameter("BalanceAfter", ""),
                new ReportParameter("BalanceAfterDirham", ""),
                new ReportParameter("AuthorizationsRecordPaper", ""),
                new ReportParameter("AuthorizationsRecordPaperDirham", ""),
                 new ReportParameter("Authorization", detail.AuthorizationNumber),
                new ReportParameter("ExtraAccount", ""),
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

        public ActionResult PrintMultiDebtAccount(GovernmentCustodyFormModel model, LocalReport lr, IEnumerable<EntryReportView> datasource)
        {
            var firstDetail = model.DetailForm.DetailsGrid.FirstOrDefault();

            if (firstDetail == null)
                return RedirectToAction("Edit", "GovernmentCustody");

            var sumValue = model.DetailForm.DetailsGrid.Sum(r => r.Value);

            var rdc = new ReportDataSource("EntryReport", datasource);

            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("RegistrationNumber", model.RecordNumber.ToString()),
                new ReportParameter("FundBook", model.FundBook.ToString()),
                new ReportParameter("Date", model.Date),
                new ReportParameter("Number", model.Number.ToString()),
                new ReportParameter("Division", model.Division),
                new ReportParameter("Branch", model.Branch),
                //new ReportParameter("Door", model.AccountingManualList.FirstOrDefault(l => l.AccountingManualId == model.GrandManualId)?.Name),
                new ReportParameter("Door","خارج الميزانية"),
                new ReportParameter("Clause",string.Join("،",model.DetailForm.DetailsGrid.Select(g=> g.DebtAccountName))),
                new ReportParameter("DistractedTo", model.Receiver),
                new ReportParameter("Statement", model.Statement.Contains("\n") ? model.Statement.Ellipsis(250) : model.Statement.Ellipsis(295)),
                new ReportParameter("Value1", sumValue.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham1", sumValue.ToLyd(DecimalPart.Second)),
                new ReportParameter("Tafkeet", new Maths.NumberToWord(sumValue).ConvertToArabic()),
                new ReportParameter("TotalValue", sumValue.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalDirham", sumValue.ToLyd(DecimalPart.Second)),
                new ReportParameter("BondNumber", model.BondNumber + " / " + model.CreditForm.AccountingManualName),
                new ReportParameter("TotalAuthorizedAmount", ""),
                new ReportParameter("TotalAuthorizedAmountDirham", ""),
                new ReportParameter("TotalAuthorizationsToDate", ""),
                new ReportParameter("TotalAuthorizationsToDateDirham", ""),
                new ReportParameter("BalanceAfter", ""),
                new ReportParameter("BalanceAfterDirham", ""),
                new ReportParameter("AuthorizationsRecordPaper", ""),
                new ReportParameter("AuthorizationsRecordPaperDirham", ""),
                new ReportParameter("Authorization", model.DetailForm.DetailsGrid.All(r => r.AuthorizationNumber == firstDetail.AuthorizationNumber)
                    ? firstDetail.AuthorizationNumber : string.Empty),
                new ReportParameter("ExtraAccount", ""),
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