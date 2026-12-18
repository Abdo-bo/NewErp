

using Almotkaml.HR.Models;
using Almotkaml.HR.Mvc.ViewModels;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class SalaryReportController : BaseController
    {

        // GET: SalaryReport
        public ActionResult Index()
        {

            var model = HumanResource.Salary.IndexSalaryReport();


            if (model == null)
                return HumanResourceState();

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SalaryReportModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);

            HumanResource.Salary.Refresh(model);

            if (!Request.IsAjaxRequest())

                switch (form["reportType"])
                {
                    case "Report":
                        return SalaryReport(model, form);
                }
            return AjaxIndex(model, form);
        }
        private PartialViewResult AjaxIndex(SalaryReportModel model, FormCollection form)
        {
            if (form["search"] == null)
            {
                ModelState.Clear();
                return PartialView("_FormSalaryReport", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_FormSalaryReport", model);

            // Search
            if (!HumanResource.SalarySettlementReport.Search(model))
                return AjaxHumanResourceState("_FormSalaryReport", model);

            return PartialView("_FormSalaryReport", model);
        }
        public ActionResult SalaryReport(SalaryReportModel model, FormCollection collection)
        {
            int totalSelected = 0;
            foreach (string key in collection.AllKeys)
            {
                int subTotalSelected = collection.GetValues(key).Where(x => x.Contains("true")).Count();
                totalSelected += subTotalSelected;

            }
            if (totalSelected < 7)
            {
                SuccessNote("يجب ان تكون الخيارات على الاقل 6 خيارات");                
                return View(model);
            }
            if (totalSelected > 12)
            {
                SuccessNote("يجب ان لا تكون الخيارات اكثر من 12 خياراً");
                return View(model);
            }
            return Report(model, totalSelected);

        }
        private void LoadModel(SalaryReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SalaryReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.EmployeeGrid = loadedModel.EmployeeGrid;
            model.BankList = loadedModel.BankList;
            model.BankBranchList = loadedModel.BankBranchList;

        }
        public ActionResult Report(SalaryReportModel model, int numberSelect)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryFormReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.SalarySettlementReport.Search(model))
                return AjaxHumanResourceState("_FormSalaryReport", model);


            var datasources = new HashSet<SalaryFormReport>();

            foreach (var row in model.ReportGrid)
            {
                if (row.BasicSalary != 0)
                {
                    datasources.Add(new SalaryFormReport()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        BasicSalary = row.BasicSalary,
                        Absence = row.Absence,
                        CompanyShare = row.CompanyShare,
                        EmployeeShare = row.EmployeeShare,
                        ExemptionTax = row.ExemptionTax,
                        ExtraWork = row.ExtraWork,
                        ExtraWorkConst = row.ExtraWorkConst,
                        ExtraWorkVacation = row.ExtraWorkVacation,
                        IncomeTax = row.IncomeTax,
                        JihadTax = row.JihadTax,
                        NetSalary = row.NetSalary,
                        NationalNumber = row.NationalNumber,
                        MonyeNumber = row.financialnumberMinistry,
                        Sanction = row.Sanction,
                        SickVacation = row.SickVacation,
                        SituationOnNet = row.SituationOnNet,
                        SituationOnTotal = row.SituationOnTotal,
                        SolidarityFund = row.SolidarityFund,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        TotalSalary = row.TotalSalary,
                        WithoutPay = row.WithoutPay,
                        CostCenterId = row.CostCenterId,
                        CostCenterName = row.CostCenterName,
                        EmployeeStat = row.EmployeeStat,
                        AdvancePremiumInside = row.AdvancePaymentInside,
                        AdvancePremiumOutside = row.AdvancePaymentOutside,
                        FinalySalary = row.FinalySalary,
                        PrepaidPremium = row.PrepaidSalary,
                        RewindValue = row.RewindValue,
                        AccumulatedValue = row.AccumulatedValue,
                        GroupLife = row.GroupLife,
                        AllBouns = row.AllBouns,
                        Discound = row.Discound,
                        PremiumCheckListItemReport = row.PremiumListReport.ToList(),
                        TotalOtherAdvance = row.TotalOtherAdvance,
                        TotalOtherBonuses = row.TotalOtherBonuses,
                        TotalOtherDiscounts = row.TotalOtherDiscounts,
                        TotalDiscounts = row.TotalDiscounts,
                        DateSalary = row.DateSalary,
                        FinancialNumber = row.FinancialNumber,
                        ExtraValue=row.ExtraValue,
                        ExtraGeneralValue=row.ExtraGeneralValue,
                        SickLeave=row.SickLeave,
                        Subsistence=row.Subsistence,
                        SafeShare=row.SafeShare,
                        FileNumber=row.FileNumber,
                        BankName=row.BankName,
                        BankBranch=row.BankBranchName,
                        BoundNumber=row.BoundNumber,
                        BondNumber=row.BondNumber,
                    });
                }
            }

            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            var i = 13;
            var selectedCheck = i - numberSelect;
            string par = BindColumnFilter(model);
            ReportDataSource rdc = new ReportDataSource("SalaryForm", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", model.ReportTitel?.ToString()));//"تقرير المالية"
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
            reportParameters.Add(new ReportParameter("Department", Department));
            reportParameters.Add(new ReportParameter("CompanyName", LongName));
            reportParameters.Add(new ReportParameter("FullNameSize", selectedCheck + "in"));
            reportParameters.Add(new ReportParameter("ColumnFilter", par));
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
        public string BindColumnFilter(SalaryReportModel model)
        {
            string[] str = new string[40];
            if (model.MonthDateCheck)
                str[0] = "DateSalary";
            if (model.AbsenceCheck)
                str[1] = "Absence";
            if (model.SanctionCheck)
                str[2] = "Sanction";
            if (model.SickVacationCheck)
                str[3] = "SickVacation";
            if (model.SickLeaveCheck)
                str[4] = "SickLeave";
            if (model.TotalSalaryCheck)
                str[5] = "TotalSalary";
            if (model.FinalSalaryCheck)
                str[6] = "FinalySalary";
            if (model.NetSalaryCheck)
                str[7] = "NetSalary";
            if (model.EmployeeShareCheck)
                str[8] = "EmployeeShare";
            if (model.CompanyShareCheck)
                str[9] = "CompanyShare";
            if (model.StampTaxCheck)
                str[10] = "StampTax";
            if (model.ExemptionTaxCheck)
                str[11] = "ExemptionTax";
            if (model.BasicSalaryCheck)
                str[12] = "BasicSalary";
            if (model.BoundNumberCheck)
                str[13] = "BoundNumber";
            if (model.TotalDiscountCheck)
                str[14] = "Discound";
            if (model.AllBounsCheck)
                str[15] = "AllBouns";
            if (model.CheckNumberCheck)
                str[16] = "CheckNumber";
            if (model.AccumulatedValueCheck)
                str[17] = "AccumulatedValue";
            if (model.JihadTaxCheck)
                str[18] = "JihadTax";
            if (model.IncomeTaxCheck)
                str[19] = "IncomeTax";
            if (model.RewindValueCheck)
                str[20] = "RewindValue";
            if (model.SubjectSalaryCheck)
                str[21] = "SubjectSalary";
            if (model.BondNumberCheck)
                str[22] = "BondNumber";
            if (model.ExtraWorkCheck)
                str[23] = "ExtraWorkNurmal";
            if (model.ExtraGeneralValueCheck)
                str[24] = "ExtraGeneralValue";
            if (model.BankCheck)
                str[25] = "Bank";
            if (model.BankBranchCheck)
                str[26] = "BankBranch";
            if (model.FinancialNumberCheck)
                str[27] = "MonyeNumber";
            if (model.FileNumberCheck)
                str[28] = "FileNumber";
            if (model.ExtraValueCheck)
                str[29] = "ExtraValue";
            if (model.SubsistenceCheck)
                str[30] = "Subsistence";
            if (model.ExtraWorkVacationCheck)
                str[31] = "ExtraWorkVacation";
            if (model.SolidarityFundCheck)
                str[32] = "SolidarityFund";
            if (model.SafeShareCheck)
                str[33] = "SafeShare";
            if (model.EmployeeCheck)
                str[34] = "EmployeeName";
            if (model.JobNumberCheck)
                str[35] = "JobNumber";
            return new JavaScriptSerializer().Serialize(str);
        }
    }
}