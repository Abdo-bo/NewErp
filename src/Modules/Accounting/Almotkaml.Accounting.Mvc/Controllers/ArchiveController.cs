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
    public class ArchiveController : BaseController
    {
        // GET: Bonds
        public ActionResult Index()
        {
            var model = Accounting.Archive.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ArchiveModel model, string search, string savedModel)
        {
            //var CanceledBondTempId = IntValue(form["CanceledBondTempId"]);
           // LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();
            // Roport
            //if (!Request.IsAjaxRequest())
            //    return Report(CanceledBondTempId);

            //if (CanceledBondTempId > 0)
            //    return Report(model,CanceledBondTempId);
            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(ArchiveModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Archive.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }


        //private PartialViewResult Select(CanceledBondsTempModel model, int editCanceledBondsTempId)
        //{
        //    ModelState.Clear();
        //    model.CanceledID = editCanceledBondsTempId;

        //    if (!Accounting.CanceledBondTemp.Select(model))
        //        return AjaxAccountingState("_Form", model);

        //    return PartialView("_Form", model);
        //}


        public ActionResult Report(long DocId,DocumentsType DocType)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ArchiveReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
            //if (id == 0)
            //    return RedirectToAction(nameof(Index));
            //var GetImageID = GetImages(id);

           
            var model = Accounting.Archive.Prepare(); 

            
            var datasources = new HashSet<ArchiveGridRow>();

           // Accounting.Archive.Report(DocId, DocType);

            if(!Accounting.Archive.Report(model,DocId, DocType))
                return AjaxAccountingState("_Form", model);

            foreach (var gridRow in model.ArchiveGrid)
            {

                datasources.Add(new ArchiveGridRow()
                {
                    DocID = gridRow.DocID,
                    Date = gridRow.Date,
                    CreditAccountingManualName = gridRow.CreditAccountingManualName,
                    DebtAccountingManualName = gridRow.DebtAccountingManualName,
                    EntryNumber = gridRow.EntryNumber,
                    Note = gridRow.Note,
                    DocType = gridRow.DocType,
                    Img=gridRow.Img,
                   ImgName=gridRow.ImgName,
                });

            }

            //foreach (var item in datasources)
            //{
            //    string imagePath = new Uri(Path.Combine(Server.MapPath("~/UploadedImages/")) + item.ImgName).AbsoluteUri;
            //    item.ImgName = imagePath;
            //}
           // lr.EnableExternalImages = true;

            ReportDataSource rdc = new ReportDataSource("ArchiveImg", datasources);

            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("UserName",Accounting.StartUp.ApplicationUser.UserName),
            };
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            string mimeType;
            string encoding;
            string filenameextention;
            string deviceinfo =
                 "<DeviceInfo>" +
                    "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                 //"<PageWidth>8.27in</PageWidth>" +
                 //"<PageHeight>11.69in</PageHeight>" +

                 "</DeviceInfo>";
            //"<MarginTop>1in</MarginTop>" +
            //"<MarginLeft>1in</MarginLeft>" +
            //"<MarginRight>1in</MarginRight>" +
            //"<MarginBottom>1in</MarginBottom>" +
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
            //var format = string.Format("yyyy-MM-dd", dateFrom);


            //ReportDataSource rdc = new ReportDataSource("CanceledBondsTemp", datasources);
            //ReportParameterCollection reportParameters = new ReportParameterCollection
            //{
            //    new ReportParameter("Division","وزارة الدفاع"),
            //    new ReportParameter("Branch", "جهازة البحوث التطبيقة والتطوير"),
            //};


        }
        //--------------------------------------

        private void LoadModel(ArchiveModel model,string savedModel)
        {
            var loadedModel = LoadSavedModel<ArchiveModel>(savedModel);

            if (loadedModel == null)
                return;
            
            //model.CanCreate = loadedModel.CanCreate;
            //model.CanEdit = loadedModel.CanEdit;
            //model.CanDelete = loadedModel.CanDelete;
            //model.BondGrid = loadedModel.BondGrid;

        }
    }
}
