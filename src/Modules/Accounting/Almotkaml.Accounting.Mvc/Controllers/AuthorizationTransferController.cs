using Almotkaml;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Microsoft.Reporting.WebForms;
using NPOI.SS.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class AuthorizationTransferController : BaseController
    {
        // GET: AuthorizationTransfer
        public ActionResult Index(int? baseAccountId)
        {
            var model = baseAccountId != null && baseAccountId > 0
                ? Accounting.AuthorizationTransfer.Index(baseAccountId.Value)
                : Accounting.AuthorizationTransfer.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AuthorizationTransferIndexModel model, string search, string toExcel, string print, string savedModel)
        {
            if (!string.IsNullOrWhiteSpace(toExcel))
            {
                ToExcel(IntValue(toExcel));
                return null;
            }
            if (!string.IsNullOrWhiteSpace(print))
            {
                return DetailReport(model, savedModel);
            }
            //if (!Request.IsAjaxRequest())
            //return DetailReport(model, savedModel);
            model = model.BaseAccountId != null && model.BaseAccountId > 0
                ? Accounting.AuthorizationTransfer.Index(model.BaseAccountId.Value)
                : Accounting.AuthorizationTransfer.Index();
            return View(model);
        }

        // GET: AuthorizationTransfer/Create
        public ActionResult Create()
        {
            var model = Accounting.AuthorizationTransfer.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: AuthorizationTransfer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AuthorizationTransferFormModel model,FormCollection form, string save, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model,form , save);
        }

        private PartialViewResult ManageRequest(AuthorizationTransferFormModel model, FormCollection form, string save)
        {
            Accounting.AuthorizationTransfer.Refresh(model);

            if (!string.IsNullOrEmpty(save))
                return Save(model);

            if (!string.IsNullOrWhiteSpace(form["editDetailId"]))
                return SelectDetail(model, IntValue(form["editDetailId"]));

            if (!string.IsNullOrWhiteSpace(form["deleteDetailId"]))
                return DeleteDetail(model, IntValue(form["deleteDetailId"]));

            ModelState.Clear();
            return PartialView("_Form", model);
        }


        private PartialViewResult Save(AuthorizationTransferFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.AuthorizationTransfer.Save(model))
                return AjaxAccountingState("_Form", model);

            ModelState.Clear();
            //CallRedirect(true);
            CallRedirect(model.AuthorizationTransferId);
            return PartialView("_Form", model);
        }

        private PartialViewResult SelectDetail(AuthorizationTransferFormModel model, int detailId)
        {
            ModelState.Clear();

            model.DetailForm.AuthorizationTransferDetailId = detailId;

            return Accounting.AuthorizationTransfer.SelectDetail(model)
                ? PartialView("_Form", model)
                : AjaxAccountingState("_Form", model);
        }
        private PartialViewResult DeleteDetail(AuthorizationTransferFormModel model, int detailId)
        {
            ModelState.Clear();

            model.DetailForm.AuthorizationTransferDetailId = detailId;

            return Accounting.AuthorizationTransfer.DeleteDetail(model)
                ? PartialView("_Form", model)
                : AjaxAccountingState("_Form", model);
        }

        // GET: AuthorizationTransfer/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.AuthorizationTransfer.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: AuthorizationTransfer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AuthorizationTransferFormModel model, FormCollection form, string save, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, form, save);
        }

        // GET: AuthorizationTransfer/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.AuthorizationTransfer.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: AuthorizationTransfer/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.AuthorizationTransfer.Find(id);

            if (!Accounting.AuthorizationTransfer.Delete(id))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private void LoadModel(string savedModel, AuthorizationTransferFormModel model)
        {
            var loadedModel = LoadSavedModel<AuthorizationTransferFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.DetailForm.AuthorizationList = loadedModel.DetailForm.AuthorizationList;
            model.AuthorizationTransferId = loadedModel.AuthorizationTransferId;
            model.DetailForm.AuthorizationTransferDetailId = loadedModel.DetailForm.AuthorizationTransferDetailId;
            model.DetailForm.AccountFromFirstBalance = loadedModel.DetailForm.AccountFromFirstBalance;
            model.DetailForm.AccountFromNowBalance = loadedModel.DetailForm.AccountFromNowBalance;
            model.DetailForm.AccountFromSpentBalance = loadedModel.DetailForm.AccountFromRemainingBalance;
            model.DetailForm.AccountToFirstBalance = loadedModel.DetailForm.AccountToFirstBalance;
            model.DetailForm.AccountToNowBalance = loadedModel.DetailForm.AccountToNowBalance;
            model.DetailForm.AccountToSpentBalance = loadedModel.DetailForm.AccountToRemainingBalance;
            model.DetailForm.AccountsList = loadedModel.AccountsList;
            model.DetailForm.DetailsGrid = loadedModel.DetailForm.DetailsGrid;
            model.BaseAccounts = loadedModel.BaseAccounts;
            model.CanSubmit = loadedModel.CanSubmit;
        }
        public ActionResult DetailReport(AuthorizationTransferIndexModel model, string savedModel=null)
        {
            //LoadModel(savedModel, model);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AuthorizationTransferReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.AuthorizationTransfer.Report(model,model.BaseAccountId??0))
                return AccountingState(model);
           

            var datasources = new HashSet<AuthorizationTransferReport>();
            

            foreach (var row in model.ReportGrid)
            {
                    datasources.Add(new AuthorizationTransferReport()
                    {
                        Number = row.Number,
                        BaseAccount=row.BaseAccount,
                        AuthorizationNumberFrom=row.AuthorizationNumberFrom,
                        AccountFromName=row.AccountFromName,
                        AccountFromNumber = row.AccountFromNumber,
                        AccountFromFirstBalance =row.AccountFromFirstBalance,
                        AccountFromNowBalance=row.AccountFromNowBalance,
                        AccountFromSpentBalance=row.AccountFromSpentBalance,
                        AccountToSpentBalance = row.AccountToSpentBalance,
                        AuthorizationNumberTo =row.AuthorizationNumberTo,
                    });
                //datasources.Add(new AuthorizationTransferReport()
                //{
                //    AuthorizationNumberTo = row.AuthorizationNumberTo,
                //    AccountToName = row.AccountToName,
                //    AccountFromNumber = row.AccountToNumnber,
                //    Number = row.Number,
                //    AccountFromName = row.AccountToName,
                //    AccountFromFirstBalance = row.AccountToFirstBalance,
                //    AccountFromNowBalance = row.AccountToNowBalance,
                //    AccountToSpentBalance = row.Value,
                //    Value = row.Value,
                //    BaseAccount = row.BaseAccount,
                //});

            }
            var info = datasources.LastOrDefault();

            ReportDataSource rdc = new ReportDataSource("AuthorizationDataset", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                 new ReportParameter("Year", model.Year.ToString()),
                  new ReportParameter("AccountLevel", info?.BaseAccount.ToString()),
                   new ReportParameter("Number", info?.Number.ToString("00")),
                    new ReportParameter("Authorization", info?.AuthorizationNumberTo.ToString()),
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

        public ActionResult Report(int authorizationTransferId)
        {
            //LoadModel(savedModel, model);
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AuthorizationTransferReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
            
            var model = Accounting.AuthorizationTransfer.ReportById(authorizationTransferId);
                //return AccountingState(model);

            if (model == null)
                return AccountingState(model);

            var datasources = new HashSet<AuthorizationTransferReport>();

            foreach (var row in model.ReportGrid)
            {
                datasources.Add(new AuthorizationTransferReport()
                {
                    Number = row.Number,
                    BaseAccount = row.BaseAccount,
                    AuthorizationNumberFrom = row.AuthorizationNumberFrom,
                    AccountFromName = row.AccountFromName,
                    AccountFromNumber = row.AccountFromNumber,
                    AccountFromFirstBalance = row.AccountFromFirstBalance,
                    AccountFromNowBalance = row.AccountFromNowBalance,
                    AccountFromSpentBalance = row.AccountFromSpentBalance,
                    AccountToSpentBalance = row.AccountToSpentBalance,
                    AuthorizationNumberTo = row.AuthorizationNumberTo,
                });
                //datasources.Add(new AuthorizationTransferReport()
                //{
                //    AuthorizationNumberTo = row.AuthorizationNumberTo,
                //    AccountToName = row.AccountToName,
                //    AccountFromNumber = row.AccountToNumnber,
                //    Number = row.Number,
                //    AccountFromName = row.AccountToName,
                //    AccountFromFirstBalance = row.AccountToFirstBalance,
                //    AccountFromNowBalance = row.AccountToNowBalance,
                //    AccountToSpentBalance = row.Value,
                //    Value = row.Value,
                //    BaseAccount = row.BaseAccount,
                //});

            }
            var info = datasources.LastOrDefault();
            var authorizations = datasources.Select(d => d.AuthorizationNumberFrom).Distinct().ToList();
            authorizations.AddRange(datasources.Select(d => d.AuthorizationNumberTo).ToList());
            ReportDataSource rdc = new ReportDataSource("AuthorizationDataset", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                 new ReportParameter("Year", model.Year.ToString()),
                  new ReportParameter("AccountLevel", info?.BaseAccount.ToString()),
                   new ReportParameter("Number", info?.Number.ToString("00")),
                    new ReportParameter("Authorization", string.Join(",",authorizations.Distinct())),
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

        private void ToExcel(int authorizationTransferId)
        {
            var dataTable = new DataTable("almotkaml");
            dataTable.Columns.Add("البند", typeof(string));
            dataTable.Columns.Add("البيان", typeof(string));
            dataTable.Columns.Add("الاعتماد الوارد", typeof(string));
            dataTable.Columns.Add("زيادة د.ل", typeof(string));
            dataTable.Columns.Add("خفض د.ل", typeof(string));
            dataTable.Columns.Add("الاعتماد بعد التعديل", typeof(string));

            //Accounting.TrialBalanceReport.View(model);
           var  model = Accounting.AuthorizationTransfer.ReportById(authorizationTransferId);
            //Accounting.AuthorizationTransfer.Report(model, model.BaseAccountId ?? 0);
            foreach (var row in model.ReportGrid)
            {
                    dataTable.Rows.Add(
                        row.AccountFromNumber,
                         row.AccountFromName,
                         row.AccountFromFirstBalance,
                        row.AccountToSpentBalance,
                        row.AccountFromSpentBalance,
                         row.AccountFromNowBalance
                        //row.BaseAccount,
                        //row.AccountFromNumber,
                        // row.AccountToSpentBalance,
                        // row.AuthorizationNumberTo
                        );
            }
            
            dataTable.Rows.Add();
            dataTable.Rows.Add(
                "",
                "الاجمالي",
               model.ReportGrid.Sum(g => g.AccountFromFirstBalance),
                model.ReportGrid.Sum(g=>g.AccountToSpentBalance),
                model.ReportGrid.Sum(g => g.AccountFromSpentBalance),
                model.ReportGrid.Sum(g => g.AccountFromNowBalance));
            dataTable.Rows.Add();

            Response.WriteExcelWithNpoi(dataTable, 
                "مناقلة رقم "+"("+ model.ReportGrid?.FirstOrDefault()?.Number.ToString() + ")"+model.Year.ToString(),
                "xlsx");
        }
    }
}