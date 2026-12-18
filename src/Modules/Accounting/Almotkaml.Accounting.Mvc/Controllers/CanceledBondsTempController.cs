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
    public class CanceledBondsTempController : BaseController
    {
        // GET: Custody
        public ActionResult Index(int? id)
        {
            var model = id == null
                ? Accounting.CanceledBondTemp.Prepare()
                : Accounting.CanceledBondTemp.Index(id.Value);
            //var model = Accounting.CanceledBondTemp.Prepare();
           
            if (model == null)
                return AccountingState();

            SaveModel(model);
            return View(model);
        }

        
        public ActionResult Create()
        {
            var model = Accounting.CanceledBondTemp.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(CanceledBondsTempModel model, FormCollection form)
        {
            var CanceledBondTempId = IntValue(form["CanceledBondTempId"]);
            LoadModel(model, form["savedModel"]);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();
            // Roport
            if (!Request.IsAjaxRequest())
                return Report(CanceledBondTempId);

            //if (CanceledBondTempId > 0)
            //    return Report(model,CanceledBondTempId);
            return AjaxIndex(model, form);
        }

        private PartialViewResult AjaxIndex(CanceledBondsTempModel model, FormCollection form)
        {
            var editCanceledBondsTempId = IntValue(form["editCanceledBondsTempId"]);
            var deleteCanceledBondsTempId = IntValue(form["deleteCanceledID"]);
            var Approve = !string.IsNullOrEmpty(form["Aproval"])?IntValue(form["Aproval"]):0;
            //var ApproveId = IntValue(form["ApprovalId"]);

            Accounting.CanceledBondTemp.Refresh(model);

            if (Approve > 0 )
                return adminApproval(model, Approve);

            if (!string.IsNullOrEmpty(form["close"]))
                return Close(model,model.CanceledID);

            // Select
            if (editCanceledBondsTempId > 0)
                return Select(model, editCanceledBondsTempId);

            // Delete
            if (deleteCanceledBondsTempId > 0)
                return Delete(model, deleteCanceledBondsTempId);
        

            // Insert
            if (form["save"] == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (model.CanceledID == 0)
            {
                if (!Accounting.CanceledBondTemp.Create(model))
                    return AjaxAccountingState("_Form", model);
            }

            if (model.CanceledID > 0)
            {
                if (!Accounting.CanceledBondTemp.Edit(model))
                    return AjaxAccountingState("_Form", model);
            }
          
            ModelState.Clear();
            CallRedirect();
            return PartialView("_Form", model);
        }


        private PartialViewResult Save(CanceledBondsTempModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.CanceledBondTemp.Create(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.CanceledID);
            ModelState.Clear();
            return PartialView("_Form", model);
        }



        // POST: Custody/Edit/5
        //[HttpPost]
        private PartialViewResult Select(CanceledBondsTempModel model, int editCanceledBondsTempId)
        {
            ModelState.Clear();
            model.CanceledID = editCanceledBondsTempId;

            if (!Accounting.CanceledBondTemp.Select(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Delete(CanceledBondsTempModel model, int deleteCanceledBondsTempId)
        {
            ModelState.Clear();
            model.CanceledID = deleteCanceledBondsTempId;

            if (!Accounting.CanceledBondTemp.Delete(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        private PartialViewResult Close(CanceledBondsTempModel model, int CanceledBondsTempId)
        {
            ModelState.Clear();

            if (!Accounting.CanceledBondTemp.Close(CanceledBondsTempId))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }
        public ActionResult Close(int id)
        {

            if (id <= 0)
                return AccountingState();

            if (!Accounting.CanceledBondTemp.Close(id))
                return RedirectToAction(nameof(Index));

            SuccessNote();
            TempData["GoToExternalEntries"] = true;
            return RedirectToAction(nameof(Index));
        }
        /// <summary>
        /// /add by haithem 05-10-2019
        /// </summary>
        /// <param name="model"></param>
        /// <param name="savedModel"></param>
        /// 

        ////////--- haithem 06-10-2019
        public PartialViewResult adminApproval(CanceledBondsTempModel model, int id)
        {
            var models = Accounting.CanceledBondTemp.Find(model, id);


            if (!Accounting.CanceledBondTemp.Approval(model, id))
                return AjaxAccountingState("_Form", model);

            SuccessNote();

            return PartialView("_Form", model);
        }

        //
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
                        CancelDate = gridRow.CancelDate,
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
        //--------------------------------------

        private void LoadModel( CanceledBondsTempModel model,string savedModel)
        {
            var loadedModel = LoadSavedModel<CanceledBondsTempModel>(savedModel);

            if (loadedModel == null)
                return;

            //model.CanSubmit = loadedModel.CanSubmit;
            model.CanceledID = loadedModel.CanceledID;
            model.BankAccountList = loadedModel.BankAccountList;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.CanClose = loadedModel.CanClose;
            model.Confirm = loadedModel.Confirm;
            model.CanceledID = loadedModel.CanceledID;
            model.CanceledBondsGrid1 = loadedModel.CanceledBondsGrid1;
            model.BankAccountList = loadedModel.BankAccountList;
            model.Branch = loadedModel.Branch;
            model.Division = loadedModel.Division;
            model.ReceiverAccount.Grid = loadedModel.ReceiverAccount.Grid;
        }
    }
}
