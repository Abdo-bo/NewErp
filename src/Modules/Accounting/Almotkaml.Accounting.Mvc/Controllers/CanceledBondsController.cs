using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class CanceledBondsController : BaseController
    {
        // GET: CanceledBonds
        public ActionResult Index()
        {
            var model = Accounting.CanceledBond.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(CanceledBondsModel model, string search, string savedModel, FormCollection form)
        {
            LoadModel(model, savedModel);

            var report = form["print"];
            //ali alherbade 6-5-2019

            if (!string.IsNullOrEmpty(report))
                return Report(model);

            if (!Request.IsAjaxRequest())
                return Report(model);

            return AjaxIndex(model, search);
        }
        private PartialViewResult AjaxIndex(CanceledBondsModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.CanceledBond.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        private void LoadModel(CanceledBondsModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<CanceledBondsModel>(savedModel);

            if (loadedModel == null)
                return;

            model.BankAccountList = loadedModel.BankAccountList;
        }
        public ActionResult Report(CanceledBondsModel model)
        {
            //CanceledBondsModel model = new CanceledBondsModel();
            //var format = string.Format("yyyy-MM-dd", dateFrom);
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CanceledBondsReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
            // ID لاستجلاب بيانات ابعت 
            var models = Accounting.CanceledBond.Search(model);

            var datasources = new HashSet<CanceledBondsReport>();

            foreach (var gridRow in model.CanceledBondsGrid)
            {

                datasources.Add(new CanceledBondsReport()
                {
                    BondNumber = gridRow.BondNumber,
                    Date = gridRow.Date,
                    CancelDate = gridRow.CancelDate,
                    Receiver = gridRow.Receiver,
                    Note = gridRow.Note,
                    Value = gridRow.Value,
                    BankAccountName = gridRow.BankAccountName,

                });

            }

            var LongName = Accounting.StartUp.CompanyInfo.LongName;
            var DivisonInGovernment = Accounting.StartUp.CompanyInfo.DivisonInGovernment;

            ReportDataSource rdc = new ReportDataSource("CanceledBondsDataSet", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("Division",DivisonInGovernment),
                new ReportParameter("Branch", LongName),
            };

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            string mimeType;
            string encoding;
            string filenameextention;
            string deviceinfo =
                "<DeviceInfo>" +
                "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                "<PageWidth>9.0in</PageWidth>" +
                "<PageHeight>7.27in</PageHeight>" +
                "<MarginTop>0.1in</MarginTop>" +
                "<MarginLeft>0.1in</MarginLeft>" +
                "<MarginRight>0.1in</MarginRight>" +
                "<MarginBottom>0.1in</MarginBottom>" +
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