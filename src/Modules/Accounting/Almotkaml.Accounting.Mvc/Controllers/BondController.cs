using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Reports;
using Almotkaml.Extensions;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class BondController : BaseController
    {
        // GET: Bonds
        public ActionResult Index(long? bondNumber,int? bankAccountId)
        {
            var model = bondNumber == null 
                ? Accounting.Bond.Prepare()
                : Accounting.Bond.Index(bondNumber, bankAccountId.Value);
            //var model = Accounting.CanceledBondTemp.Prepare();
           
            if (model == null)
                return AccountingState();

            SaveModel(model);
            return View(model);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(BondModel model, string search, string savedModel)
        {
            //var CanceledBondTempId = IntValue(form["CanceledBondTempId"]);
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();
            // Roport
            //if (!Request.IsAjaxRequest())
            //    return Report(CanceledBondTempId);

            //if (CanceledBondTempId > 0)
            //    return Report(model,CanceledBondTempId);
            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(BondModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Bond.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        
        private PartialViewResult Select(CanceledBondsTempModel model, int editCanceledBondsTempId)
        {
            ModelState.Clear();
            model.CanceledID = editCanceledBondsTempId;

            if (!Accounting.CanceledBondTemp.Select(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
      
        
        public ActionResult Report(int CanceledBondTempId)
        {
            CanceledBondsTempModel model = new CanceledBondsTempModel();
             //var format = string.Format("yyyy-MM-dd", dateFrom);
             LocalReport lr = new LocalReport();  
            string path = Path.Combine(Server.MapPath("~/Reports"), "CanceledBondsTempReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
            // ID لاستجلاب بيانات ابعت 
          var models = Accounting.CanceledBondTemp.Find(model,CanceledBondTempId);

            var datasources = new HashSet<CanceledBondsTempReport>();

            foreach (var gridRow in model.CanceledBondsGridReport)
            {
               
                    datasources.Add(new CanceledBondsTempReport()
                    {
                        BondNumber = gridRow.BondNumber,
                        Date = gridRow.Date,
                        Receiver = gridRow.Receiver,
                       
                     Notes=gridRow.Note,
                        Value = gridRow.Value,
                                               
                    });
              
            }

            var LongName = Accounting.StartUp.CompanyInfo.LongName;
            var DivisonInGovernment = Accounting.StartUp.CompanyInfo.DivisonInGovernment;

            ReportDataSource rdc = new ReportDataSource("CanceledBondsTemp", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("Division",DivisonInGovernment),
                new ReportParameter("Branch",LongName),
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
        //--------------------------------------

        private void LoadModel( BondModel model,string savedModel)
        {
            var loadedModel = LoadSavedModel<BondModel>(savedModel);

            if (loadedModel == null)
                return;

            //model.CanSubmit = loadedModel.CanSubmit;
            model.BankAccountList = loadedModel.BankAccountList;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.BondID = loadedModel.BondID;
            model.BondGrid = loadedModel.BondGrid;
            model.BankAccountList = loadedModel.BankAccountList;

        }
    }
}
