using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class AdvancePaymentController : BaseController
    {
        public ActionResult Index()
        {
            var model = HumanResource.AdvancePayment.Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AdvancePaymentModel model, FormCollection form)
        {
            var getRepayment = IntValue((form["GetRepayment"]));
            var employeeId = model.EmployeeId;

            var model2 = HumanResource.AdvancePayment.Prepare();
            if (employeeId > 0)
            {
                model2.EmployeeId = employeeId;
                HumanResource.AdvancePayment.Refresh(model2);
            }

            if (getRepayment == 1)
            {
                model.RepaymentStatus = true;
                model.AdvancePaymentGrid = model2.AdvancePaymentGrid.Where(a => a.Repayment == true);
            }
            else
            {
                model.RepaymentStatus = false;
                model.AdvancePaymentGrid = model2.AdvancePaymentGrid.Where(a => a.Repayment == false);
            }
            model = model2;

            if (model == null) return HumanResourceState();

            SaveModel(model);
            return View(model);
        }
        public virtual ActionResult Create()
        {
            var model = HumanResource.AdvancePayment.Prepare();

            if (model == null)
                return HumanResourceState();

            ViewBag.SalaryMonth = new SelectList(model.SalaryMonthsListItem, "Date", "MonthDate");

            SaveModel(model);
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Create(AdvancePaymentModel model, string save, string savedModel, FormCollection form)
        {

            LoadModelCreate(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxCreate(model, save, form);
        }
        public PartialViewResult AjaxCreate(AdvancePaymentModel model, string save, FormCollection form)
        {
            model.CreateRefresh = true;
            HumanResource.AdvancePayment.Refresh(model);
            ViewBag.SalaryMonth = new SelectList(model.SalaryMonthsListItem, "Date", "MonthDate");

            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_CreateForm", model);
            }

            //**************************************************
            if (form["MonthList"] != null)
            {
                var sm = form["MonthList"].ToString().Split(',');
                model.SalaryMonthsListItem = sm.Select(x => new SalaryMonthsListItem() { Date = x, }).ToList();
            }
            else model.SalaryMonthsListItem = new List<SalaryMonthsListItem>().ToList();
            //**************************************************
            if (!HumanResource.AdvancePayment.Create(model))
                return PartialView("_CreateForm", model);

            CallRedirect(model.AdvancePaymentId);
            SuccessNote(model.RepaymentStatusNote);
            return PartialView("_CreateForm", model);
        }
        public ActionResult Edit(int id)
        {
            var model = HumanResource.AdvancePayment.Find(id);

            if (model == null)
                return HumanResourceState();

            ViewBag.SalaryMonth = new SelectList(model.SalaryMonthsListItem, "Date", "MonthDate");

            SaveModel(model);

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AdvancePaymentModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);
            var id = model.EmployeeId;
            HumanResource.AdvancePayment.Refresh(model);

            ViewBag.SalaryMonth = new SelectList(model.SalaryMonthsListItem, "Date", "MonthDate");

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, form);
        }
        public ActionResult EditRepayment(int id)
        {

            var model = HumanResource.AdvancePayment.FindRepayment(id);

            if (model == null)
                return HumanResourceState();
            SaveModel(model);

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditRepayment(AdvancePaymentModel model, FormCollection form)
        {
            LoadModelRepayment(model, form["savedModel"]);
            var id = model.EmployeeId;

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxEditRepayment(model, form);
        }
        private PartialViewResult AjaxIndex(AdvancePaymentModel model, FormCollection form)
        {


            // Insert
            if (form["save"] == null) return PartialView("_Form", model);

            if (model.AdvancePaymentId > 0)
            {
                //**************************************************
                if (form["MonthList"] != null)
                {
                    var sm = form["MonthList"].ToString().Split(',');
                    model.SalaryMonthsListItem = sm.Select(x => new SalaryMonthsListItem() { Date = x, }).ToList();
                }
                else model.SalaryMonthsListItem = new List<SalaryMonthsListItem>().ToList();
                //**************************************************
                if (!HumanResource.AdvancePayment.Edit(model))
                    return AjaxHumanResourceState("_Form", model);
            }

            CallRedirect(model.AdvancePaymentId);
            SuccessNote(model.RepaymentStatusNote);
            return PartialView("_Form", model);
        }
        private PartialViewResult AjaxEditRepayment(AdvancePaymentModel model, FormCollection form)
        {

            var editAPDetailstId = IntValue(form["editAPDetailstId"]);
            var deleteAPDetailstId = IntValue(form["deleteAPDetailstId"]);
            if (!HumanResource.AdvancePayment.RefreshValue(model))
                return AjaxHumanResourceState("_FormRepayment", model);

            model.RepaymentStatus = true;
            // Select
            if (editAPDetailstId > 0)
                return Select(model, editAPDetailstId);
            // Delete
            if (deleteAPDetailstId > 0)
                return Delete(model, deleteAPDetailstId);

            // Insert
            if (form["save"] == null)
            {
                return PartialView("_FormRepayment", model);
            }


            if (model.AdvancePaymentDetailsId == 0)
            {

                if (!HumanResource.AdvancePayment.Create(model))
                    return AjaxHumanResourceState("_FormRepayment", model);

                var model2 = HumanResource.AdvancePayment.FindRepayment(model.AdvancePaymentId);
                if (model2 != null) model.AdvancePaymentDetailsGrid = model2.AdvancePaymentDetailsGrid;

                CallRedirect(model.AdvancePaymentId);
                SuccessNote();
                return PartialView("_FormRepayment", model);
            }

            if (model.AdvancePaymentDetailsId > 0)
            {
                if (!HumanResource.AdvancePayment.Edit(model))
                    return AjaxHumanResourceState("_FormRepayment", model);
            }
            ModelState.Clear();
            return PartialView("_FormRepayment", model);
        }
        private PartialViewResult Select(AdvancePaymentModel model, int editAdvancePaymentId)
        {
            ModelState.Clear();
            model.AdvancePaymentDetailsId = editAdvancePaymentId;
            if (!HumanResource.AdvancePayment.Select(model))
                return AjaxHumanResourceState("_FormRepayment", model);

            return PartialView("_FormRepayment", model);
        }
        // GET: User/Delete/5
        public ActionResult Delete(int id)
        {
            var model = HumanResource.AdvancePayment.Find(id);

            if (model == null)
                return HumanResourceState();

            ViewBag.SalaryMonth = new SelectList(model.SalaryMonthsListItem, "Date", "MonthDate");

            return View(model);
        }

        // POST: User/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, bool? post)
        {
            ModelState.Clear();
            var model = HumanResource.AdvancePayment.Find(id);
            if (!HumanResource.AdvancePayment.Delete(id))
                return HumanResourceState(model);

            SuccessNote();

            return RedirectToAction(nameof(Index));
        }
        private PartialViewResult Delete(AdvancePaymentModel model, int deleteAPDetailstId)
        {
            ModelState.Clear();
            model.AdvancePaymentDetailsId = deleteAPDetailstId;

            if (!HumanResource.AdvancePayment.Delete(model))
                return AjaxHumanResourceState("_FormRepayment", model);

            return PartialView("_FormRepayment", model);
        }
        private void LoadModel(AdvancePaymentModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AdvancePaymentModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.AdvancePaymentGrid = loadedModel.AdvancePaymentGrid;
            model.EmployeeGrid = loadedModel.EmployeeGrid;

        }
        private void LoadModelRepayment(AdvancePaymentModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AdvancePaymentModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.AdvancePaymentGrid = loadedModel.AdvancePaymentGrid;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
            //**********************************************
            model.EmployeeName = loadedModel.EmployeeName;
            model.AdvancePaymentId = loadedModel.AdvancePaymentId;
            model.Date = loadedModel.Date;
            model.DeductionDate = loadedModel.DeductionDate;
            model.InstallmentValue = loadedModel.InstallmentValue;
            model.Value = loadedModel.Value;
            model.IsInside = model.IsInside;
            model.MonthDate = loadedModel.MonthDate;
            model.AdvanseNameList = loadedModel.AdvanseNameList;
            model.AdvanseNameID = loadedModel.AdvanseNameID;
        }
        private void LoadModelCreate(AdvancePaymentModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<AdvancePaymentModel>(savedModel);

            if (loadedModel == null)
                return;

            model.CanCreate = loadedModel.CanCreate;
            model.CanEdit = loadedModel.CanEdit;
            model.CanDelete = loadedModel.CanDelete;
            model.EmployeeGrid = loadedModel.EmployeeGrid;
            //**********************************************
            model.EmployeeName = loadedModel.EmployeeGrid.Where(e => e.EmployeeId == model.EmployeeId).FirstOrDefault().ArabicFullName;
            model.AdvanseNameList = loadedModel.AdvanseNameList;
        }

        public ActionResult EmployeeAdvanceDetectionInside(AdvancePaymentModel model2)
        {
            var model = HumanResource.AdvancePayment.Prepare();

            return ReportInside(model.EmployeeAdvanceDetectionReportModel);
        }
        public ActionResult AdvanceDetectionInside(AdvancePaymentModel model2)
        {

            var model = HumanResource.AdvancePayment.Prepare();

            return ReportInside(model.AdvanceDetectionReportModel);
        }
        public ActionResult EmployeeAdvanceDetectionOutside(AdvancePaymentModel model2)
        {
            var model = HumanResource.AdvancePayment.Prepare();

            return ReportOutside(model.EmployeeAdvanceDetectionReportModel);
        }
        public ActionResult AdvanceDetectionOutside()
        {
            var model = HumanResource.AdvancePayment.Prepare();

            return ReportOutside(model.AdvanceDetectionReportModel);
        }

        public ActionResult ReportInside(EmployeeAdvanceDetectionReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EmployeeAdvanceDetectionReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.AdvancePayment.ViewInside(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<EmployeeAdvanceDetection>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new EmployeeAdvanceDetection()
                {
                    JobNumber = row.JobNumber,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    EmployeeId = row.EmployeeId,
                    DeductionDate = row.DeductionDate,
                    InstallmentValue = row.InstallmentValue,
                    Rest = row.Rest
                });
            }

            ReportDataSource rdc = new ReportDataSource("EmployeeAdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف الداخلية للموظف"));
            reportParameters.Add(new ReportParameter("EmployeeName", ""));
            reportParameters.Add(new ReportParameter("Value", ""));
            reportParameters.Add(new ReportParameter("JobNumber", ""));
            reportParameters.Add(new ReportParameter("Rest", ""));
            reportParameters.Add(new ReportParameter("Date", ""));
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
        public ActionResult ReportInside(AdvanceDetectionReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AdvanceDetectionReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.AdvancePayment.ViewInside(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<AdvanceDetection>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new AdvanceDetection()
                {
                    JobNumber = row.JobNumber,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    Rest = row.Rest,
                    CostCenterName = row.CostCenterName,
                    //CostCenterId = row.CostCenterId,
                    //TafKeet =
                });
            }

            ReportDataSource rdc = new ReportDataSource("AdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف الداخلية "));
            reportParameters.Add(new ReportParameter("DateFrom", ""));
            reportParameters.Add(new ReportParameter("DateTo", ""));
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
        public ActionResult ReportOutside(EmployeeAdvanceDetectionReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "EmployeeAdvanceDetectionReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.AdvancePayment.ViewOutside(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<EmployeeAdvanceDetection>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new EmployeeAdvanceDetection()
                {
                    JobNumber = row.JobNumber,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    EmployeeId = row.EmployeeId,
                    DeductionDate = row.DeductionDate,
                    InstallmentValue = row.InstallmentValue,
                    Rest = row.Rest
                });
            }

            ReportDataSource rdc = new ReportDataSource("EmployeeAdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف الخارجية للموظف"));
            reportParameters.Add(new ReportParameter("EmployeeName", ""));
            reportParameters.Add(new ReportParameter("Value", ""));
            reportParameters.Add(new ReportParameter("JobNumber", ""));
            reportParameters.Add(new ReportParameter("Rest", ""));
            reportParameters.Add(new ReportParameter("Date", ""));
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
        public ActionResult ReportOutside(AdvanceDetectionReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AdvanceDetectionReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.AdvancePayment.ViewOutside(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<AdvanceDetection>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new AdvanceDetection()
                {
                    JobNumber = row.JobNumber,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    Rest = row.Rest,
                    CostCenterName = row.CostCenterName,
                    //CostCenterId = row.CostCenterId,
                    //TafKeet =
                });
            }

            ReportDataSource rdc = new ReportDataSource("AdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف الخارجية "));
            reportParameters.Add(new ReportParameter("DateFrom", ""));
            reportParameters.Add(new ReportParameter("DateTo", ""));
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