using Almotkaml.Accounting.Models;
using Microsoft.Reporting.WebForms;
using System.Collections.ObjectModel;
using System.IO;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class EstimatedBudgetController : BaseController
    {
        // GET: Entry
        public ActionResult Index()
        {
            var model = Accounting.EstimatedBudget.Index();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // GET: Entry/Create
        public ActionResult Create()
        {
            var model = Accounting.EstimatedBudget.Prepare();

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EstimatedBudgetFormModel model, string save, string addRow, int? deleteDetailId, string savedModel)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return ManageRequest(model, save, addRow, deleteDetailId);
        }

        private PartialViewResult ManageRequest(EstimatedBudgetFormModel model, string save, string addRow
            , int? deleteDetailId)
        {
            Accounting.EstimatedBudget.Refresh(model);

            if (deleteDetailId > 0)
                return RemoveDetail(model, deleteDetailId.Value);

            if (save != null)
                return Save(model);

            if (addRow != null)
                return AddRow(model);


            ModelState.Clear();
            return PartialView("_Form", model);
        }

        private PartialViewResult RemoveDetail(EstimatedBudgetFormModel model, int value)
        {
            model.EstimatedBudgetDetailId = value;
            ModelState.Clear();

            return !Accounting.EstimatedBudget.RemoveRow(model)
                ? AjaxAccountingState("_Form", model)
                : PartialView("_Form", model);
        }

        private PartialViewResult Save(EstimatedBudgetFormModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.EstimatedBudget.Save(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect(model.EstimatedBudgetId);
            ModelState.Clear();
            return PartialView("_Form", model);
        }

        // GET: Entry/Edit/5
        public ActionResult Edit(int id)
        {
            var model = Accounting.EstimatedBudget.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EstimatedBudgetFormModel model, string save, string addRow, int? deleteDetailId, string savedModel, string print)
        {
            LoadModel(savedModel, model);

            if (!Request.IsAjaxRequest())
                return Report(model.EstimatedBudgetReportModel);

            //return AjaxNotWorking();

            return ManageRequest(model, save, addRow, deleteDetailId);
        }

        // GET: Entry/Delete/5
        public ActionResult Delete(int id)
        {
            var model = Accounting.EstimatedBudget.Find(id);

            if (model == null)
                return AccountingState();

            return View(model);
        }

        // POST: Entry/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = Accounting.EstimatedBudget.Find(id);

            if (!Accounting.EstimatedBudget.Delete(model))
                return AccountingState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }

        private PartialViewResult AddRow(EstimatedBudgetFormModel model)
        {
            ModelState.Clear();

            if (!Accounting.EstimatedBudget.AddRow(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(string savedModel, EstimatedBudgetFormModel model)
        {
            var loadedModel = LoadSavedModel<EstimatedBudgetFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanSubmit = loadedModel.CanSubmit;
            model.EstimatedBudgetId = loadedModel.EstimatedBudgetId;
            model.CostCenterList = loadedModel.CostCenterList;

        }
        public ActionResult Print(int id)
        {
            var model = Accounting.EstimatedBudget.Find(id);


            return Report(model.EstimatedBudgetReportModel);

        }


        public ActionResult Report(EstimatedBudgetReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EstimatedBudgetReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.EstimatedBudget.View(model))
                return AjaxAccountingState("_Form", model);

            //var datasources = new HashSet<EstimatedBudgetReport>();

            var datasources = new Collection<EstimatedBudgetReport>();


            foreach (var row in model.Grid)
            {
                datasources.Add(new EstimatedBudgetReport()
                {
                    Field4 = row.Field4,
                    Field3 = row.Field3,
                    Field2 = row.Field2,
                    Field1 = row.Field1,
                    Field10 = row.Field10,
                    Field9 = row.Field9,
                    Field8 = row.Field8,
                    Field7 = row.Field7,
                    Field6 = row.Field6,
                    Field5 = row.Field5,
                });
            }

            bool param1 = false;
            bool param2 = false;
            bool param3 = false;
            bool param4 = false;
            bool param5 = false;
            bool param6 = false;
            bool param7 = false;
            bool param8 = false;
            bool param9 = false;
            bool param10 = false;
            foreach (var i in model.Grid)
            {
                if (i.Field1 != null)
                    param1 = true;

                if (i.Field2 != null)
                    param2 = true;

                if (i.Field3 != null)
                    param3 = true;

                if (i.Field4 != null)
                    param4 = true;

                if (i.Field5 != null)
                    param5 = true;

                if (i.Field6 != null)
                    param6 = true;

                if (i.Field7 != null)
                    param7 = true;

                if (i.Field8 != null)
                    param8 = true;

                if (i.Field9 != null)
                    param9 = true;

                if (i.Field10 != null)
                    param10 = true;

            }


            ReportDataSource rdc = new ReportDataSource("EstimatedBudget", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Titel", model.Title));
            reportParameters.Add(new ReportParameter("ReportParameter1", param1.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter2", param2.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter3", param3.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter4", param4.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter5", param5.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter6", param6.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter7", param7.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter8", param8.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter9", param9.ToString()));
            reportParameters.Add(new ReportParameter("ReportParameter10", param10.ToString()));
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