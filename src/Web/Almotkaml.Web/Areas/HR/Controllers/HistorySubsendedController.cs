using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class HistorySubsendedController : BaseController
    {
        // GET: HistorySubsended
        IList<decimal> dd = new List<decimal>();
        public ActionResult Index()
        {
            var model = HumanResource.HistorySubsended.Index();

            if (model == null)
                return HumanResourceState();

            return View(model);
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Index(HistorySubsendedModel model, FormCollection form)
        //{


        //   // LoadModel(model, savedModel);
        //   /* HumanResource.HistorySubsended.Refresh(model)*/;

        //    if (Request.IsAjaxRequest())
        //        return AjaxIndex(model, form);
        //    if (model == null)
        //        return HumanResourceState();

        //    return View(model);
        //}

        // GET: SalaryInfo/Edit/5
        public ActionResult Edit(int id)
        {
            var model = HumanResource.HistorySubsended.Find(id);

            if (model == null)
                return HumanResourceState();

            SaveModel(model);

            return View(model);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, HistorySubsendedModel model, string save, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxEdit(id, model, save);
        }

        private PartialViewResult AjaxEdit(int id, HistorySubsendedModel model, string save)
        {
            HumanResource.HistorySubsended.Refresh(model);

            if (save == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);
            //foreach (var row in model.TemporaryList)
            //{
            //    foreach (var row2 in model.TemporaryPremiumListItem.Where(s => s.PremiumId == row.PremiumId))
            //    {
            //        row2.ISAdvancePremmium = row.ISAdvancePremmium;
            //        row2.IsTemporary = row.IsTemporary;

            //        //row2.Value = row.Value;


            //    }
            //}
            //if (!ModelState.IsValid)
            //    return PartialView("_Form", model);
            //foreach (var row in model.AdvancPremiumList)
            //{
            //    foreach (var row2 in model.AdvancPremiumList.Where(s => s.PremiumId == row.PremiumId))
            //    {
            //        row2.Value = row.Value;
            //        row2.PremiumId = row.PremiumId;

            //    }
            //}
            //if (!HumanResource.HistorySubsended.Save(id, model))
            //    return AjaxHumanResourceState("_Form", model);

            //CallRedirect();

            return PartialView("_Form", model);

        }
        public ActionResult EndedSalary()
        {
            var model = HumanResource.HistorySubsended.EndedSalary();

            if (model == null)
                return HumanResourceState();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(HistorySubsendedModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);

            if (Request.IsAjaxRequest())
                return AjaxIndex(model, form);


            return AjaxNotWorking();
        }
        private PartialViewResult AjaxIndex(HistorySubsendedModel model, FormCollection form)
        {

            //if (form["update"] != null && !HumanResource.HistorySubsended.Update(model))
            //    return AjaxHumanResourceState("Index", model);

            if (form["close"] != null && !HumanResource.HistorySubsended.Close(model))
                return AjaxHumanResourceState("Index", model);
            var suspendedTrueSalaryId = LongValue(form["suspendedTrueSalaryId"]);


            if (suspendedTrueSalaryId > 0 && !HumanResource.HistorySubsended.CloseMonth(model, suspendedTrueSalaryId, model.SuspendedNote))
                return AjaxHumanResourceState("_IndexForm", model);

         
            model = HumanResource.HistorySubsended.Index();
            return PartialView("Index", model);
        }
        private void LoadModel(HistorySubsendedModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<HistorySubsendedModel>(savedModel);
            if (loadedModel == null)
                return;
            model.SingleSalaryGrid = loadedModel.SingleSalaryGrid;
            model.BankList = loadedModel.BankList;
            model.EmloyeeId = loadedModel.EmloyeeId;
        }

        public ActionResult SalaryForm(HistorySubsendedModel model, FormCollection form, long? salaryId)
        {
            //LoadModel(model, form["savedModel"]);

            model.SalarySettlementReportModel.SalaryId = salaryId ?? 0;
            return Report(model.SalarySettlementReportModel);
        }
        public ActionResult Report(SalarySettlementReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryFormReport001.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }


            if (!HumanResource.SalarySettlementReport.SearchByDateSalaryForm(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SalaryFormReport>();
            var datasources01 = new List<SalaryFormReport>();
            var PremiumCheckListHeader = new List<string[]>();
            var PremiumCheckListValues = new List<string[]>();

            var AdvancePaymentInside = model.Grid.Select(s => s.AdvancePaymentInside).Sum();
            var AdvancePaymentOutside = model.Grid.Select(s => s.AdvancePaymentOutside).Sum();


            datasources01.AddRange(
                   model.Grid.Where(g => g.BasicSalary > 0).Select(
                       row => new SalaryFormReport()
                       {
                           JobNumber = row.JobNumber,
                           Name = row.Name,
                           BasicSalary = row.BasicSalary,
                           Absence = row.Absence,
                           CompanyShare = row.CompanyShare + row.SafeShare,
                           EmployeeShare = row.EmployeeShare,
                           ExemptionTax = row.ExemptionTax,
                           ExtraWork = row.ExtraWork + row.ExtraWorkVacation,
                           ExtraWorkConst = row.ExtraWorkConst,
                           ExtraWorkVacation = row.ExtraWorkVacation,
                           IncomeTax = row.IncomeTax,
                           JihadTax = row.JihadTax,
                           NetSalary = row.NetSalary,
                           NationalNumber = row.NationalNumber,
                           MonyeNumber = row.JobNumber,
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
                           Degree = row.Degree,
                           Boun = row.Boun,
                           CenterName = row.CenterName,
                           RewardValue = row.RewardValue,
                           ExtraValue = row.ExtraValue,

                           TotalDiscount = row.DiscountTotal,
                           FinancialNumber = row.FinancialNumber,
                           BondNumber = row.BondNumber,
                           BankName = row.BankName + " " + row.BankBranchName,
                           DateSalary = "درجة " + row.Degree + " و علاوة " + row.Boun,
                           Catering = row.PremiumListReport.Where(e => e.PremiumId == 11).Select(e => e.Value).Sum(),    //علاوة تموين
                           Distinction = row.PremiumListReport.Where(e => e.PremiumId == 8).Select(e => e.Value).Sum(),  //علاوة التمييز
                           Retention = row.PremiumListReport.Where(e => e.PremiumId == 10).Select(e => e.Value).Sum(),   //علاوة إحتفاظ
                           Scarred = row.PremiumListReport.Where(e => e.PremiumId == 9).Select(e => e.Value).Sum(),      //علاوة ندب
                           Alimony = row.PremiumListReport.Where(e => e.PremiumId == 1).Select(e => e.Value).Sum(),      // نفقة شرعية
                           MawadaFund = row.PremiumListReport.Where(e => e.PremiumId == 3).Select(e => e.Value).Sum(),    //صندوق المودة
                           MawadaAdvancePayment = row.PremiumListReport.Where(e => e.PremiumId == 2 || e.PremiumId == 5).Select(e => e.Value).Sum(),  //سلف المودة1+المودة2
                           LibyanArmyAdvancePayment = row.PremiumListReport.Where(e => e.PremiumId == 4).Select(e => e.Value).Sum(),  //سلف الجيش الليبي
                       })
                    );

            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            var ReportMaker = HumanResource.StartUp.ApplicationUser.Title;

            ReportDataSource rdc = new ReportDataSource("SalaryForm", datasources01);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "استمارة المرتبات"));
            reportParameters.Add(new ReportParameter("Date", model.Year + " - " + model.Month));
            reportParameters.Add(new ReportParameter("Department", Department));
            reportParameters.Add(new ReportParameter("ReportMaker", ReportMaker));
            //*********************************************************************
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            //lr.DataSources.Add(rdc2);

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
        public ActionResult ClipordReport(HistorySubsendedModel model, FormCollection form, long? salaryId)
        {
            model.SalarySettlementReportModel.SalaryId = salaryId ?? 0;
            return ClipReport(model.SalarySettlementReportModel);
        }
        public ActionResult ClipReport(SalarySettlementReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ClipboardBankingReport.rdlc");


            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.ReportEmbeddedResource = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }



            if (!HumanResource.SalarySettlementReport.SearchByDateSalaryForm(model))
                return AjaxHumanResourceState("_Form", model);






            /// / // // //
            var datasources = new HashSet<ClipboardBanking>();
            foreach (var row in model.Grid.OrderBy(o => o.BankName))
            {
                if (row.FinalySalary != 0)
                {
                    dd.Add(row.FinalySalary);
                    datasources.Add(new ClipboardBanking()
                    {

                        CostCenterName = row.dateSalary,
                        CostCenterId = row.BankId,
                        JobNumber = row.JobNumber,
                        BondNumber = row.BondNumber,
                        EmployeeName = row.EmployeeName,
                        BankBranchId = row.BankId,
                        BankBranchName = row.BankName + " " + row.BankBranchName,
                        FinalySalary = row.FinalySalary,
                        NationalNumber = row.NationalNumber,


                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(s => s.BankBranchId == row.BankBranchId).Sum(r => r.FinalySalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    });
                }
            }


            var dsd = dd.Sum();

            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
                                                                              
            ReportDataSource rdc = new ReportDataSource("ClipboardBanking", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "الحافظة المصرفية"));
            reportParameters.Add(new ReportParameter("Department", Department));//القسم
            reportParameters.Add(new ReportParameter("CompanyName", LongName));// اسم الشركة
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            reportParameters.Add(new ReportParameter("References", References));// المراجع
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
            reportParameters.Add(new ReportParameter("InstrumentNumber", model.InstrumentNumber));
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            
            //  --حافظة مصرفية 8 / 8

            string reportType = "PDF";//PrintType;
            string mimeType;
            string encoding;
            string fileNameextention;
            if (reportType == "Excel")
            {
                fileNameextention = "xlsx";
            }
            else
            {
                fileNameextention = "pdf";
            }

            string deviceinfo =
                "<DeviceInfo>" +
                    "<OutPutFormat>" + fileNameextention + "</OutPutFormat>" +

                 "</DeviceInfo>";
            Warning[] warnings;
            string[] stream;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                reportType,
                deviceinfo,
                out mimeType,
               out encoding,
               out fileNameextention,
               out stream,
               out warnings);

            return File(renderedBytes, mimeType);
        }

    }
}