using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Reporting.WebForms;
using System.IO;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class GovernmentAuthorizationsBalanceController : BaseController
    {
        // GET: AccountStatement
        public ActionResult Index()
        {
            var model = Accounting.AccountStatementReport.GovernmentAuthorizationsBalance();
            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(GovernmentAuthorizationBalanceModel model, string search, string toExcel, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!string.IsNullOrWhiteSpace(toExcel))
            {
                ToExcel(model);
                return null;
            }

            if (!Request.IsAjaxRequest())
                return DetailReport(model);

            return AjaxIndex(model, search);
        }
        private PartialViewResult AjaxIndex(GovernmentAuthorizationBalanceModel model, string search)
        {
            Accounting.AccountStatementReport.Refresh(model);

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }



            if (!Accounting.AccountStatementReport.GovernmentAuthorizationsBalance(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(GovernmentAuthorizationBalanceModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<GovernmentAuthorizationBalanceModel>(savedModel);

            if (loadedModel == null)
                return;

            model.ReportGrid = loadedModel.ReportGrid;
            model.BaseAccounts = loadedModel.BaseAccounts;
        }

        private void ToExcel(GovernmentAuthorizationBalanceModel model)
        {
            Accounting.AccountStatementReport.GovernmentAuthorizationsBalance(model);

            var columns = model.ReportGrid
                .FirstOrDefault()
                ?.Columns ?? new List<AuthorizationBalanceColumn>();

            var dataTable = new DataTable("almotkaml");
            dataTable.Columns.Add("رقم الحساب", typeof(string));
            dataTable.Columns.Add("اسم الحساب", typeof(string));

            foreach (var column in columns)
                dataTable.Columns.Add(column.AuthorizationNumber, typeof(string));
            // string AcountNo;
            foreach (var row in model.ReportGrid)
            {
                //   AcountNo = row.AccountNumber;
                var paramObjects = new List<object>()
                {
                    row.AccountNumber,
                    row.AccountName
                };
                paramObjects.AddRange(row.Columns.Select(c => c.Balance.ToLyd()));

                dataTable.Rows.Add(paramObjects.ToArray());
            }

            dataTable.Rows.Add();
            dataTable.Rows.Add("رقم التفويض");
            dataTable.Rows.Add(model.AuthorizationList
                .FirstOrDefault(a => a.AuthorizationId == model.AuthorizationId)
                ?.AuthorizationNumber);

            Response.WriteExcelWithNpoi(dataTable, "كشف_أرصدة_التفويضات", "xlsx");
        }

        // add by ali alhebade 30-10-2019
        //تقرير الميزانية العامة
        public ActionResult DetailReport(GovernmentAuthorizationBalanceModel model)
        {
            var lr = new LocalReport();
            var path = Path.Combine(Server.MapPath("~/Reports"), "GeneralbudgetReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.AccountStatementReport.GovernmentAuthorizationsBalance(model))
                return AjaxAccountingState("_Form", model);

            var datasources = new HashSet<GeneralbudgetModel>();
            decimal balance = 0;
            foreach (var row in model.ReportGrid)
            {
                var generalbudget = row.Generalbudget.FirstOrDefault();
                //    if (balance != 0)
                //    {
                //        balance = balance - generalbudget.CorrelationsAndBalance;
                //        datasources.Add(new GeneralbudgetModel()
                //        {
                //            AccountNumber = row.AccountNumber,
                //            AccountName = row.AccountName,
                //            AuthorizationNumber = generalbudget.AuthorizationNumber,
                //            // NowBalance = generalbudget.NowBalance,
                //            Value = generalbudget.Value,
                //            NowBalance = balance,
                //            DateFrom = generalbudget.DateFrom,
                //            DateTo = generalbudget.DateTo,
                //            SpentBalanceForThisMonth = generalbudget.SpentBalanceForThisMonth,
                //            SpentBalanceToLastMonth = generalbudget.SpentBalanceToLastMonth,
                //            //   TotalSpentBalance = generalbudget.TotalSpentBalance,
                //        });
                //    }
                //    else
                //    {
                //        balance = generalbudget.Value - generalbudget.CorrelationsAndBalance;
                //        datasources.Add(new GeneralbudgetModel()
                //        {
                //            AccountNumber = row.AccountNumber,
                //            AccountName = row.AccountName,
                //            AuthorizationNumber = generalbudget.AuthorizationNumber,
                //            // NowBalance = generalbudget.NowBalance,
                //            Value = generalbudget.Value,
                //            NowBalance = balance,
                //            DateFrom = generalbudget.DateFrom,
                //            DateTo = generalbudget.DateTo,
                //            SpentBalanceForThisMonth = generalbudget.SpentBalanceForThisMonth,
                //            SpentBalanceToLastMonth = generalbudget.SpentBalanceToLastMonth,
                //            //   TotalSpentBalance = generalbudget.TotalSpentBalance,
                //        });
                //    }


                // balance = generalbudget.Value - generalbudget.CorrelationsAndBalance;
                datasources.Add(new GeneralbudgetModel()
                {GrangFatherNumber=generalbudget.GrangFatherNumber,
                    AccountNumber = row.AccountNumber,
                    AccountName = row.AccountName,
                    AuthorizationNumber = generalbudget.AuthorizationNumber ?? null,
                    // NowBalance = generalbudget.NowBalance,
                    Value = generalbudget.Value,
                    NowBalance = generalbudget.Value - generalbudget.CorrelationsAndBalance,
                            DateFrom = generalbudget.DateFrom,
                            DateTo = generalbudget.DateTo,
                            SpentBalanceForThisMonth = generalbudget.SpentBalanceForThisMonth,
                            SpentBalanceToLastMonth = generalbudget.SpentBalanceToLastMonth,
                            //   TotalSpentBalance = generalbudget.TotalSpentBalance,
                        });
        } 
            var rdc = new ReportDataSource("GeneralBudgetReport", datasources);
            var reportParameters = new ReportParameterCollection
            {
                //new ReportParameter("ReportParameter1", " كشف حساب التفويضات"),
                //new ReportParameter("ReportParameter2", $"من التاريخ : {model.} حتى التاريخ : {model.DateTo}"),
                new ReportParameter("DateTo", model.DateTo),
                new ReportParameter("DateFrom",model.DateFrom),
                new ReportParameter("Year", model.DateTo.ToDateTime().Year.ToString()),
            };

            //if (model.SingleAccountAuthorizationRequested)
            //{
            //    reportParameters
            //        .Add(new ReportParameter("ReportParameter3", $"الرصيد المنقول : {model.FirstBalance.ToLyd()}"));

            //    reportParameters
            //        .Add(new ReportParameter("TotalValue", model.ReportGrid.Sum(r => r.Value).ToLyd()));

            //    reportParameters
            //        .Add(new ReportParameter("TotalValue", model.ReportGrid.LastOrDefault()?.Balance.ToLyd()));

            //}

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

        //public ActionResult DetailReport(GovernmentAuthorizationBalanceModel model)
        //{
        //    var lr = new LocalReport();
        //    var path = Path.Combine(Server.MapPath("~/Reports"), "GovernmentAuthorizationReport.rdlc");
        //    if (System.IO.File.Exists(path))
        //    {
        //        lr.ReportPath = path;
        //    }
        //    else
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }

        //    if (!Accounting.AccountStatementReport.GovernmentAuthorizations(model))
        //        return AjaxAccountingState("_Form", model);

        //    var datasources = new HashSet<GovernmentAuthorizationReport>();

        //    foreach (var row in model.ReportGrid)
        //    {

        //        datasources.Add(new GovernmentAuthorizationReport()
        //        {
        //            Date = row.Date,
        //            Statement = row.Statement,
        //            DocumentNumber = row.DocumentNumber,
        //            Balance = row.Balance,
        //            Value = row.Value,
        //            AuthorizationNumber = row.AuthorizationNumber,
        //            OtherAuthorizationNumber = row.OtherAuthorizationNumber,
        //            OtherAccountName = row.OtherAccountName,
        //            AccountNumber = row.AccountNumber,
        //            AccountName = row.AccountName,
        //            OtherAccountNumber = row.OtherAccountNumber
        //        });
        //    }

        //    var rdc = new ReportDataSource("AuthorizationReport", datasources);
        //    var reportParameters = new ReportParameterCollection
        //    {
        //        new ReportParameter("ReportParameter1", " كشف حساب التفويضات"),
        //        new ReportParameter("ReportParameter2", $"من التاريخ : {model.DateFrom} حتى التاريخ : {model.DateTo}"),
        //    };

        //    if (model.SingleAccountAuthorizationRequested)
        //    {
        //        reportParameters
        //            .Add(new ReportParameter("ReportParameter3", $"الرصيد المنقول : {model.FirstBalance.ToLyd()}"));

        //        reportParameters
        //            .Add(new ReportParameter("TotalValue", model.ReportGrid.Sum(r => r.Value).ToLyd()));

        //        reportParameters
        //            .Add(new ReportParameter("TotalValue", model.ReportGrid.LastOrDefault()?.Balance.ToLyd()));

        //    }

        //    lr.SetParameters(reportParameters);
        //    lr.DataSources.Add(rdc);
        //    string mimeType;
        //    string encoding;
        //    string filenameextention;
        //    string deviceinfo =
        //        "<DeviceInfo>" +
        //        "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +

        //        "</DeviceInfo>";
        //    Warning[] warnings;
        //    string[] stream;
        //    var renderedBytes = lr.Render(
        //        "PDF",
        //        deviceinfo,
        //        out mimeType,
        //        out encoding,
        //        out filenameextention,
        //        out stream,
        //        out warnings);

        //    return File(renderedBytes, mimeType);
        //}
    }
}