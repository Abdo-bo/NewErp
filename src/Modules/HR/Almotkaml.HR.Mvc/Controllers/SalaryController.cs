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
using System.Web.UI.WebControls;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class SalaryController : BaseController
    {

        // GET: Salary
        public ActionResult Index()
        {
          

               var model = HumanResource.Salary.Index();


            if (model == null)
                return HumanResourceState();
            //return RedirectToAction(nameof(ErrorController.PageNotFound), ControllerName(nameof(ErrorController)));


            return View(model);
        }
        // /// //ahmed alalem
        public ActionResult ClipordIndex(SalaryIndexModel model)
        {

            model = HumanResource.Salary.ClipordIndex(model);

            if (model == null)
                return HumanResourceState();
            return View(model);
        }
        public ActionResult SolidrtyFoundIndex(SalaryIndexModel model)
        {

            model = HumanResource.Salary.ClipordIndex(model);

            if (model == null)
                return HumanResourceState();
            return View(model);
        }
        public ActionResult CardIndex(SalaryIndexModel model)
        {

            model = HumanResource.Salary.ClipordIndex(model);

            if (model == null)
                return HumanResourceState();
            return View(model);
        }
        public ActionResult SocialSecurityFundIndex(SalaryIndexModel model)
        {

            model = HumanResource.Salary.ClipordIndex(model);

            if (model == null)
                return HumanResourceState();
            return View(model);
        }
        public ActionResult SalaryFormIndex(SalaryIndexModel model)
        {

            model = HumanResource.Salary.ClipordIndex(model);

            if (model == null)
                return HumanResourceState();
            return View(model);
        }
        //public ActionResult DifrancesIndex(SalaryIndexModel model, CheckDifrncess? Chceck, int? EmployeeId, string month)
        //{

        //    model = HumanResource.Salary.ClipordIndex(model);

        //    //if (model == null)
        //    //    return HumanResourceState();
        //    //if (Chceck == CheckDifrncess.Single)
        //    //{
        //    //    var model2 = HumanResource.Salary.UpdateDifrncess(EmployeeId ?? 0, month);
        //    //    ModelState.Clear();

        //    //    return View(model);


        //    //}
        //    //if (Chceck == CheckDifrncess.Single)

        //    //{
        //    //    return View(model);
        //    //}


        //    return View(model);
        //}
        [HttpPost]
        public ActionResult SummaryIndex(SalaryIndexModel model, FormCollection form, int? Month, int? Year)
        {



            LoadModel(model, form["savedModel"]);

            if (form["search"] != null)
            {
                model = HumanResource.Salary.SearchSummary(model);
            }
            if (form["Print"] != null)
            {

                return ReportSummary(model.summryreport, model);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult ClipordIndex(SalaryIndexModel model, FormCollection form, int? JubNumber, int? Month, int? Year)
        {

            LoadModel(model, form["savedModel"]);
            HumanResource.Salary.GetBranch(model);
            if (form["search"] != null)
            {
                model = HumanResource.Salary.Search(model);
            }
            if (form["PrintCheck"] != null)
            {
                return ReportCheck(model.ClipboardBankingReportModel, JubNumber.ToString(), model.BankId, model.BankBranchId ?? 0, Month ?? 0, Year ?? 0);
            }
            if (form["Print"] != null)
            {

                return ClipordIndexReport(model, JubNumber ?? 0, model.BankId, model.BankBranchId ?? 0, Month ?? 0, Year ?? 0);
            }
            return View(model);
        }
        public ActionResult ClipordIndexReport(SalaryIndexModel mmx, int JobNumber, int BankId, int BranchId, int? Month, int? Year)
        {

            var model = HumanResource.Salary.Index();

            if (model == null)
                return HumanResourceState();
            return ReportClipordIndex(model.ClipboardBankingReportModel, JobNumber.ToString(), Month ?? 0, Year ?? 0, BankId, BranchId);

        }
        [HttpPost]
        public ActionResult AdvancePaymentIndex(SalaryIndexModel model, FormCollection form, int? JobNumber, int? Month, int? Year)
        {

            LoadModel(model, form["savedModel"]);
            HumanResource.Salary.GetBranch(model);
            if (form["search"] != null)
            {
                model = HumanResource.Salary.SearchSalaryAdvPayement(model);
            }
            if (form["Print"] != null)
            {
                return AdvancePaymentIndexReport(model, JobNumber ?? 0, model.BankId, model.BankBranchId, model.Month, model.Year);
            }
            return View(model);
        }
        public ActionResult AdvancePaymentIndexReport(SalaryIndexModel mmx, int JobNumber, int? BankId, int? BranchId, int? Month, int? Year)
        {

            var model = HumanResource.Salary.Index();

            if (model == null)
                return HumanResourceState();
            return ReportAdvancePaymentIndex(model.AdvancePaymentReportModel, JobNumber.ToString(), BankId ?? 0, BranchId ?? 0, Month ?? 0, Year ?? 0);

        }
        [HttpPost]

        public ActionResult SolidrtyFoundIndex(SalaryIndexModel model, FormCollection form, int? JobNumber, int? Month, int? Year)
        {

            LoadModel(model, form["savedModel"]);
            HumanResource.Salary.GetBranch(model);
            if (form["search"] != null)
            {
                model = HumanResource.Salary.Search(model);
            }
            if (form["Print"] != null)
            {
                return SolidrtyFoundIndexReport(model, JobNumber, model.BankId, model.BankId, model.Month, model.Year);
            }
            return View(model);
        }
        public ActionResult SolidrtyFoundIndexReport(SalaryIndexModel mm, int? JobNumber, int? BranchId, int? BankId, int? month, int? year)
        {
            mm.BankId = 0;
            var model = HumanResource.Salary.Index();

            if (model == null)
                return HumanResourceState();
            return ReportSolidrtyFound(model.SolidarityFundReportModel, JobNumber.ToString(), BankId ?? 0, BranchId ?? 0, month ?? 0, year ?? 0);

        }
        [HttpPost]

        public ActionResult TaxIndex(SalaryIndexModel model, FormCollection form, int? JobNumber, int? Month, int? Year)
        {

            LoadModel(model, form["savedModel"]);
            HumanResource.Salary.GetBranch(model);
            if (form["search"] != null)
            {
                model = HumanResource.Salary.Search(model);
            }
            if (form["Print"] != null)
            {
                return TaxIndexReport(model, JobNumber, model.BankBranchId, model.BankId, Month, Year);
            }
            return View(model);
        }
        public ActionResult TaxIndexReport(SalaryIndexModel mm, int? JobNumber, int? BranchId, int? BankId, int? month, int? year)
        {
            mm.BankId = 0;
            var model = HumanResource.Salary.Index();

            if (model == null)
                return HumanResourceState();
            return TaxReport(model.TaxReportModel, JobNumber.ToString(), BankId ?? 0, BranchId ?? 0, month ?? 0, year ?? 0);

        }
        [HttpPost]

        public ActionResult SocialSecurityFundIndex(SalaryIndexModel model, FormCollection form, int? JobNumber, int? Month, int? Year)
        {

            LoadModel(model, form["savedModel"]);
            HumanResource.Salary.GetBranch(model);
            if (form["search"] != null)
            {
                model = HumanResource.Salary.Search(model);
            }
            if (form["Print"] != null)
            {
                return SocialSecurityFundIndexReport(model, JobNumber, model.BankBranchId, model.BankId, model.Month, model.Year);
            }
            return View(model);
        }
        public ActionResult SocialSecurityFundIndexReport(SalaryIndexModel mm, int? JobNumber, int? BranchId, int? BankId, int? month, int? year)
        {
            mm.BankId = 0;
            var model = HumanResource.Salary.Index();

            if (model == null)
                return HumanResourceState();
            return SocialFoundReport(model.SocialSecurityFundReportModel, JobNumber.ToString(), BankId ?? 0, BranchId ?? 0, month ?? 0, year ?? 0);

        }
        [HttpPost]

        public ActionResult CardIndex(SalaryIndexModel model, FormCollection form, int? JobNumber, int? Month, int? Year)
        {

            LoadModel(model, form["savedModel"]);
            HumanResource.Salary.GetBranch(model);
            if (form["search"] != null)
            {
                model = HumanResource.Salary.Search(model);
            }
            if (form["Print"] != null)
            {
                return CardIndexReport(model, JobNumber, model.BankBranchId, model.BankId, model.Month, model.Year);
            }
            return View(model);
        }
        public ActionResult CardIndexReport(SalaryIndexModel mm, int? JobNumber, int? BranchId, int? BankId, int? month, int? year)
        {

            var model = HumanResource.Salary.Index();

            if (model == null)
                return HumanResourceState();
            return ReportCardIndex(model.SalaryCardReportModel, JobNumber.ToString(), BankId ?? 0, BranchId ?? 0, month ?? 0, year ?? 0);

        }
        //[HttpPost]

        //public ActionResult DifrancesIndex(SalaryIndexModel model, FormCollection form, int? JobNumber, int? BankId, int? BranchId, int? Month, int? Year)
        //{

        //    LoadModel(model, form["savedModel"]);
        //    HumanResource.Salary.GetBranch(model);
        //    if (form["search"] != null)
        //    {
        //        model = HumanResource.Salary.SearchDifrancess(model);

        //    }
        //    if (form["Print"] != null)
        //    {
        //        return DifrancesReport(model, JobNumber ?? 0, model.BankId, model.BankBranchId ?? 0, model.Month, model.Year);
        //    }
        //    if (form["Zero"] != null)
        //    {
        //        model = HumanResource.Salary.Search(model);

        //    }
        //    return View(model);
        //}
        [HttpPost]
        public ActionResult SalaryFormIndex(SalaryIndexModel model, FormCollection form, int? JobNumber, int? BankId, int? BranchId, int? Month, int? Year)
        {

            LoadModel(model, form["savedModel"]);
            HumanResource.Salary.GetBranch(model);
            if (form["search"] != null)
            {
                model = HumanResource.Salary.Search(model);

            }
            if (form["Print"] != null)
            {
                return SalaryFormReport(model, JobNumber ?? 0, model.BankId, model.BankBranchId ?? 0, model.Month, model.Year);
            }
            return View(model);
        }
        public ActionResult AdvancePaymentIndex(SalaryIndexModel model)
        {

            model = HumanResource.Salary.ClipordIndex(model);

            if (model == null)
                return HumanResourceState();


            return View(model);
        }
        public ActionResult TaxIndex(SalaryIndexModel model)
        {

            model = HumanResource.Salary.ClipordIndex(model);

            if (model == null)
                return HumanResourceState();
            return View(model);
        }
        public ActionResult SummaryIndex(SalaryIndexModel model)
        {

            model = HumanResource.Salary.ClipordIndex(model);

            if (model == null)
                return HumanResourceState();
            return View(model);
        }

        public ActionResult SolidarityFund(SalaryIndexModel indexModel)
        {
            var model = HumanResource.Salary.Index();

            return Report(model.SolidarityFundReportModel, indexModel);
        }

        public ActionResult SalaryFormReport(SalaryIndexModel model, int JobNumber, int BankId, int BranchId, int? Month, int? Year)
        {
            HumanResource.Salary.Index();

            return ReportSalaryForm(model.SalaryFormReportModel, JobNumber.ToString(), BankId, BranchId, Month ?? 0, Year ?? 0);
        }
        //public ActionResult Tax(SalaryIndexModel indexModel)
        //{
        //    var model = HumanResource.Salary.Index();


        //    return Report(model.TaxReportModel, indexModel);
        //}
        //public ActionResult DifrancesReport(SalaryIndexModel indexModel, int JobNumber, int BankId, int BranchId, int? Month, int? Year)
        //{
        //    var model = HumanResource.Salary.Index();

        //    return ReportDifrances(model.DifrancesModel, JobNumber.ToString(), BankId, BranchId, Month ?? 0, Year ?? 0);
        //}
        /// // /  / /// // // // card
        public ActionResult ReportCardIndex(SalaryCardReportModel model, string JobNumber, int BankId, int BankBranchId, int month, int year)
        {

            model.Month = month;
            model.Year = year;

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryCardReport.rdlc");


            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.ReportEmbeddedResource = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }



            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);


            //   var BankBranchId2 = model.Grid.Select(r => r.JobNumber);

            var datasources = new HashSet<SalaryCard>();

            var grid =
                 model.Grid.Where(f => f.JobNumber == JobNumber.ToString());
            var grid2 =
             model.Grid.Where(f => f.BankId == BankId);
            var list2 = grid2.Select(n => n.BankId)
               .ToList();
            var grid3 =
              model.Grid.Where(f => f.BankId == BankId && f.BankBranchId == BankBranchId);
            var list3 = grid3.Select(n => n.BankId)
               .ToList();
            var list = grid.Select(n => n.JobNumber)
                .ToList();
            if (list != null && list.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list.Contains(r.JobNumber)))
                {
                    datasources.Add(new SalaryCard()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        BasicSalary = row.BasicSalary,
                        Absence = row.Absence,
                        CompanyShare = row.CompanyShare,
                        EmployeeShare = row.EmployeeShare,
                        ExemptionTax = row.ExemptionTax,
                        ExtraWork = row.ExtraWork,
                        ExtraWorkVacation = row.ExtraWorkVacation,
                        IncomeTax = row.IncomeTax,
                        JihadTax = row.JihadTax,
                        NetSalary = row.NetSalary,
                        //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                        Sanction = row.Sanction,
                        SickVacation = row.SickVacation,
                        SolidarityFund = row.SolidarityFund,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        Subject = row.Subject,
                        TotalSalary = row.TotalSalary,
                        WithoutPay = row.WithoutPay,
                        BondNumber = row.BondNumber,
                        BankName = row.BankName,
                        EmployeeName = row.EmployeeName,
                        ExtraWorkFixed = row.ExtraWorkFixed,
                        BankBranchName = row.BankBranchName,
                        //PrepaidSalaryAndAdvancePremium = ,
                        //SituationOnTotal = ,
                        BounName = row.BounName,
                        BounValue = row.BounValue,
                        FinancialNumber = row.FinancialNumber,
                        GuaranteeType = row.GuaranteeType,
                        SecurityNumber = row.SecurityNumber,
                        //EmployeeId = row.em


                    });
                }
            }
            else if (list3 != null && list3.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list3.Contains(r.BankBranchId)))
                {
                    datasources.Add(new SalaryCard()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        BasicSalary = row.BasicSalary,
                        Absence = row.Absence,
                        CompanyShare = row.CompanyShare,
                        EmployeeShare = row.EmployeeShare,
                        ExemptionTax = row.ExemptionTax,
                        ExtraWork = row.ExtraWork,
                        ExtraWorkVacation = row.ExtraWorkVacation,
                        IncomeTax = row.IncomeTax,
                        JihadTax = row.JihadTax,
                        NetSalary = row.NetSalary,
                        //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                        Sanction = row.Sanction,
                        SickVacation = row.SickVacation,
                        SolidarityFund = row.SolidarityFund,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        Subject = row.Subject,
                        TotalSalary = row.TotalSalary,
                        WithoutPay = row.WithoutPay,
                        BondNumber = row.BondNumber,
                        BankName = row.BankName,
                        EmployeeName = row.EmployeeName,
                        ExtraWorkFixed = row.ExtraWorkFixed,
                        BankBranchName = row.BankBranchName,
                        //PrepaidSalaryAndAdvancePremium = ,
                        //SituationOnTotal = ,
                        BounName = row.BounName,
                        BounValue = row.BounValue,
                        FinancialNumber = row.FinancialNumber,
                        GuaranteeType = row.GuaranteeType,
                        SecurityNumber = row.SecurityNumber,
                        //EmployeeId = row.em


                    });
                }
            }
            else
            {
                foreach (var row in model.Grid.Where(r => list2.Contains(r.BankId)))
                {
                    datasources.Add(new SalaryCard()
                    {

                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        BasicSalary = row.BasicSalary,
                        Absence = row.Absence,
                        CompanyShare = row.CompanyShare,
                        EmployeeShare = row.EmployeeShare,
                        ExemptionTax = row.ExemptionTax,
                        ExtraWork = row.ExtraWork,
                        ExtraWorkVacation = row.ExtraWorkVacation,
                        IncomeTax = row.IncomeTax,
                        JihadTax = row.JihadTax,
                        NetSalary = row.NetSalary,
                        Subject = row.Subject,
                        //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                        Sanction = row.Sanction,
                        SickVacation = row.SickVacation,
                        SolidarityFund = row.SolidarityFund,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        TotalSalary = row.TotalSalary,
                        WithoutPay = row.WithoutPay,
                        BondNumber = row.BondNumber,
                        BankName = row.BankName,
                        EmployeeName = row.EmployeeName,
                        ExtraWorkFixed = row.ExtraWorkFixed,
                        BankBranchName = row.BankBranchName,
                        //PrepaidSalaryAndAdvancePremium = ,
                        //SituationOnTotal = ,
                        BounName = row.BounName,
                        BounValue = row.BounValue,
                        FinancialNumber = row.FinancialNumber,
                        GuaranteeType = row.GuaranteeType,
                        SecurityNumber = row.SecurityNumber,
                        //EmployeeId = row.em

                    });
                }
            }

            ReportDataSource rdc = new ReportDataSource("SalaryCard", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "الحافظة المصرفية"));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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

        public ActionResult AdvancePayment()
        {
            var model = HumanResource.Salary.Index();

            return Report(model.AdvancePaymentReportModel);
        }
        public ActionResult SalaryForm()
        {
            var model = HumanResource.Salary.Index();

            return Report(model.SalaryFormReportModel);
        }
        public ActionResult SalaryCard(SalaryIndexModel model)
        {
            return Report(model.SalaryCardReportModel);
        }
        public ActionResult ClipboardBanking()
        {
            var model = HumanResource.Salary.Index();

            return Report(model.ClipboardBankingReportModel, model.SalaryCardReportModel);
        }
        // /// / reportcheck


        // // // social found report
        public ActionResult ReportCheck(ClipboardBankingReportModel model, string jobNumber, int? BankId, int? BankBranchId, int month, int year)
        {
            model.Month = month;
            model.Year = year;
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ReportExtForClipord.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);
            var datasources = new HashSet<ClipboardBanking>();

            var grid =
                 model.Grid.Where(f => f.JobNumber == jobNumber);
            var grid2 =
              model.Grid.Where(f => f.BankId == BankId && BankBranchId == 0);
            var list2 = grid2.Select(n => n.BankId)
               .ToList();
            var grid3 =
              model.Grid.Where(f => f.BankId == BankId && f.BankBranchId == BankBranchId);
            var list3 = grid3.Select(n => n.BankBranchId)
               .ToList();
            var list = grid.Select(n => n.JobNumber)
                .ToList();
            if (list != null && list.Count() != 0)
            {
                foreach (var row in grid)
                {
                    datasources.Add(new ClipboardBanking()
                    {
                        JobNumber = DateTime.Now.Date.ToString("yyyy-MM-dd"),
                        BankBranchId = row.BankBranchId,
                        BankBranchName = row.BankBranchName,
                        FinalySalary = row.FinalySalary,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BankBranchId == row.BankBranchId).Sum(r => r.FinalySalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    });
                }
            }
            else if (list2 != null && list2.Count() != 0)
            {
                foreach (var row in grid2)
                {
                    datasources.Add(new ClipboardBanking()
                    {
                        BankBranchName = row.BankBranchName,
                        JobNumber = DateTime.Now.Date.ToString("yyyy-MM-dd"),
                        BankBranchId = row.BankBranchId,
                        FinalySalary = row.FinalySalary,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BankBranchId == row.BankBranchId).Sum(r => r.FinalySalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    });
                }
            }
            else
            {
                foreach (var row in grid3)
                {
                    var sumSalary =
                    datasources.Add(new ClipboardBanking()
                    {
                        BankBranchName = row.BankBranchName,
                        JobNumber = DateTime.Now.Date.ToString("yyyy-MM-dd"),
                        BankBranchId = row.BankBranchId,
                        FinalySalary = row.FinalySalary,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BankBranchId == row.BankBranchId).Sum(r => r.FinalySalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    });
                }
            }
            /// //


            ReportDataSource rdc = new ReportDataSource("DataSet1", datasources);
            //   ReportParameterCollection reportParameters = new ReportParameterCollection();
            //reportParameters.Add(new ReportParameter("Title", "كشف التضمان الاجتماعي"));
            //reportParameters.Add(new ReportParameter("CompanyName", ""));
            //reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
            //lr.SetParameters(reportParameters);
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
        // /// //
        // // // social found report
        public ActionResult SocialFoundReport(SocialSecurityFundReportModel model, string JobNumber, int BankId, int BankBranchId, int? month, int? year)
        {
            model.Month = month ?? 0;
            model.Year = year ?? 0;
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SocialSecurityFund.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SocialSecurityFundReport1>();
            var grid =
                model.Grid.Where(f => f.JobNumber == JobNumber.ToString());
            var grid2 =
             model.Grid.Where(f => f.BankId == BankId && BankBranchId == 0);
            var list2 = grid2.Select(n => n.BankId)
               .ToList();
            var grid3 =
              model.Grid.Where(f => f.BankId == BankId && f.BranchId == BankBranchId);
            var list3 = grid3.Select(n => n.BranchId)
               .ToList();
            var list = grid.Select(n => n.JobNumber)
                .ToList();
            if (list != null && list.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list.Contains(r.JobNumber)))
                {
                    datasources.Add(new SocialSecurityFundReport1()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        TotalSalary = row.TotalSalary,
                        CompanyShare = row.CompanyShare,
                        EmployeeShare = row.EmployeeShare,
                        GuaranteeType = row.GuaranteeType,
                        SafeShare = row.SafeShare,
                        CostCenterName = row.CostCenterName,
                        CostCenterId = row.CostCenterId,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.JobNumber == row.JobNumber).Sum(r => r.SafeShare ?? 0), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()
                        //
                        //Date = //////
                    });
                }
            }
            else if (list2 != null && list2.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list2.Contains(r.BankId)))
                {
                    datasources.Add(new SocialSecurityFundReport1()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        TotalSalary = row.TotalSalary,
                        CompanyShare = row.CompanyShare,
                        EmployeeShare = row.EmployeeShare,
                        GuaranteeType = row.GuaranteeType,
                        SafeShare = row.SafeShare,
                        CostCenterName = row.CostCenterName,
                        CostCenterId = row.CostCenterId,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BranchId == row.BranchId).Sum(r => r.SafeShare ?? 0), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()
                        //
                        //Date = //////
                    });

                }
            }
            else if (list3 != null && list3.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list3.Contains(r.BranchId)))
                {
                    datasources.Add(new SocialSecurityFundReport1()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        TotalSalary = row.TotalSalary,
                        CompanyShare = row.CompanyShare,
                        EmployeeShare = row.EmployeeShare,
                        GuaranteeType = row.GuaranteeType,
                        SafeShare = row.SafeShare,
                        CostCenterName = row.CostCenterName,
                        CostCenterId = row.CostCenterId,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BranchId == row.BranchId).Sum(r => r.SafeShare ?? 0), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()
                        //
                        //Date = //////
                    });
                }
            }
            ReportDataSource rdc = new ReportDataSource("SocialSecurityFund", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف التضمان الاجتماعي"));
            reportParameters.Add(new ReportParameter("CompanyName", ""));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        // /// // /
        public ActionResult ReportSummary(SummaryReportModel model, SalaryIndexModel mm)
        {
            model.Month = mm.Month ?? 0;
            model.Year = mm.Year ?? 0;

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SummaryReport.rdlc");


            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.ReportEmbeddedResource = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            // //------
            // var grid =
            //model.Grid.Where(f => f.y == BankId && f.BranchId == BankBranchId);
            // var list3 = grid3.Select(n => n.BranchId)
            //    .ToList();

            //if (list != null && list.Count() != 0)
            //{
            //    foreach (var row in model.Grid.Where(r => list.Contains(r.JobNumber)))
            //    {

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SummaryReport>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new SummaryReport()
                {
                    Premiumdiscrimination = row.Premiumdiscrimination,
                    PremiumHome = row.PremiumHome,
                    PremiumOther = row.PremiumOther,
                    Premiumscar = row.Premiumscar,
                    PremiumTechar = row.PremiumTechar,
                    Reward = row.Reward,
                    Advanced = row.Advanced,
                    Basic = row.Basic,
                    EmployeeCount = row.EmployeeCount,
                    CompanySalary = row.CompanySalary,
                    EmployeeNet = row.EmployeeNet,
                    EmployeePremiumNet = row.EmployeePremiumNet,
                    EmployeeSalaryCount = row.EmployeeSalaryCount,
                    EmployeesalaryStop = row.EmployeesalaryStop,
                    Employeesetting =
                  row.SettingAbsence +
                row.Settingexpense +
                  row.SettingGuarantee +
                row.Settingin +
               row.Settinginsurance +
                row.SettingJihad +
             row.SettingMony +
               row.SettingOther +
              row.SettingPresented +
             row.SettingPunishment +
                  row.SettingSolidrty +
                  row.Settingstamp,


                    /////,
                    EmployeeStop = row.EmployeeStop,
                    SaveSalary = row.SaveSalary,
                    SettingAbsence = row.SettingAbsence,
                    Settingexpense = row.Settingexpense,
                    SettingGuarantee = row.SettingGuarantee,
                    Settingin = row.Settingin,
                    Settinginsurance = row.Settinginsurance,
                    SettingJihad = row.SettingJihad,
                    SettingMony = row.SettingMony,
                    SettingOther = row.SettingOther,
                    SettingPresented = row.SettingPresented,
                    SettingPunishment = row.SettingPunishment,
                    SettingSolidrty = row.SettingSolidrty,
                    Settingstamp = row.Settingstamp
                });
            }

            ReportDataSource rdc = new ReportDataSource("SumaryReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            //reportParameters.Add(new ReportParameter("Title", "الحافظة المصرفية"));
            //reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult ReportClipordIndex(ClipboardBankingReportModel model, string jobNumber, int month, int year, int? BankId, int? BankBranchId)
        {
            model.Month = month;
            model.Year = year;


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



            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);






            /// / // // //
            var datasources = new HashSet<ClipboardBanking>();

            var grid =
                 model.Grid.Where(f => f.JobNumber == jobNumber);
            var grid2 =
              model.Grid.Where(f => f.BankId == BankId && BankBranchId == 0).ToList();
            var list2 = grid2
               .ToList();
            var grid3 =
              model.Grid.Where(f => f.BankId == BankId && f.BankBranchId == BankBranchId);
            var list3 = grid3.Select(n => n.BankBranchId)
               .ToList();
            var list = grid.Select(n => n.JobNumber)
                .ToList();
            if (grid != null && grid.Count() != 0)
            {
                foreach (var row in grid)
                {
                    datasources.Add(new ClipboardBanking()
                    {
                        JobNumber = row.JobNumber,
                        BondNumber = row.BondNumber,
                        EmployeeName = row.EmployeeName,
                        BankBranchId = row.BankBranchId,
                        BankBranchName = row.BankBranchName,
                        FinalySalary = row.FinalySalary,
                        NationalNumber = row.NationalNumber,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.JobNumber == row.JobNumber).Sum(r => r.FinalySalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    });
                }
            }
            else if (grid2 != null && grid2.Count() != 0)
            {
                foreach (var row in grid2)
                {
                    datasources.Add(new ClipboardBanking()
                    {
                        JobNumber = row.JobNumber,
                        BondNumber = row.BondNumber,
                        EmployeeName = row.EmployeeName,
                        BankBranchId = row.BankBranchId,
                        BankBranchName = row.BankBranchName,
                        FinalySalary = row.FinalySalary,
                        NationalNumber = row.NationalNumber,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BankBranchId == row.BankBranchId).Sum(r => r.FinalySalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    });
                }
            }
            else
            {
                foreach (var row in grid3)
                {
                    datasources.Add(new ClipboardBanking()
                    {
                        JobNumber = row.JobNumber,
                        BondNumber = row.BondNumber,
                        EmployeeName = row.EmployeeName,
                        BankBranchId = row.BankBranchId,
                        BankBranchName = row.BankBranchName,
                        FinalySalary = row.FinalySalary,
                        NationalNumber = row.NationalNumber,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BankBranchId == row.BankBranchId).Sum(r => r.FinalySalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    });
                }
            }

            ReportDataSource rdc = new ReportDataSource("ClipboardBanking", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "الحافظة المصرفية"));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult ReportSolidrtyFound(SolidarityFundReportModel model, string JobNumber, int BankId, int BankBranchId, int month, int year)
        {
            model.Month = month;
            model.Year = year;
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SolidarityFundReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SolidarityFundReport>();

            var grid =
              model.Grid.Where(f => f.JobNumber == JobNumber.ToString());

            var grid2 =
              model.Grid.Where(f => f.BankId == BankId && f.BranchId == BankBranchId);
            var list2 = grid2.Select(n => n.BranchId)
               .ToList();
            var list = grid.Select(n => n.JobNumber)
                .ToList();
            var grid3 =
              model.Grid.Where(f => f.BankId == BankId);
            var list3 = grid3.Select(n => n.BankId)
               .ToList();
            if (list != null && list.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list.Contains(r.JobNumber)))
                {
                    datasources.Add(new SolidarityFundReport()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        TotalSalary = row.TotalSalary,
                        SolidarityFund = row.SolidarityFund,
                        CostCenterId = row.CostCenterId,
                        CostCenterName = row.CostCenterName,
                        Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.JobNumber == row.JobNumber).Sum(r => r.SolidarityFund), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()
                        //BondNumber = 
                        //Date = //////
                    });
                }
            }


            else if (list2 != null && list2.Count() != 0)
            {
                {
                    foreach (var row in model.Grid.Where(r => list2.Contains(r.BranchId)))

                        datasources.Add(new SolidarityFundReport()
                        {
                            JobNumber = row.JobNumber,
                            Name = row.Name,
                            TotalSalary = row.TotalSalary,
                            SolidarityFund = row.SolidarityFund,
                            CostCenterId = row.CostCenterId,
                            CostCenterName = row.CostCenterName,
                            Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BranchId == row.BranchId).Sum(r => r.SolidarityFund), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()
                            //BondNumber = 
                            //Date = //////
                        });
                }
            }
            else if (list3 != null && list3.Count() != 0)
            {
                {
                    foreach (var row in model.Grid.Where(r => list3.Contains(r.BankId)))

                        datasources.Add(new SolidarityFundReport()
                        {
                            JobNumber = row.JobNumber,
                            Name = row.Name,
                            TotalSalary = row.TotalSalary,
                            SolidarityFund = row.SolidarityFund,
                            CostCenterId = row.CostCenterId,
                            CostCenterName = row.CostCenterName,
                            Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BankId == row.BankId).Sum(r => r.SolidarityFund), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()
                            //BondNumber = 
                            //Date = //////
                        });
                }
            }



            ReportDataSource rdc = new ReportDataSource("SolidarityFund", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف التضامن"));
            //reportParameters.Add(new ReportParameter("BondNumber", indexModel.SolidarityFundBondNumber));
            //reportParameters.Add(new ReportParameter("CompanyName", ""));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult ReportSalaryForm(SalaryFormReportModel model, string JobNumber, int? BankId, int? BankBranchId, int month, int year)
        {
            model.Month = month;
            model.Year = year;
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

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SalaryFormReport>();

            var grid =
                 model.Grid.Where(f => f.JobNumber == JobNumber);
            var grid2 =
              model.Grid.Where(f => f.BankId == BankId && BankBranchId == 0);
            var list2 = grid2.Select(n => n.BankId)
               .ToList();
            var grid3 =
              model.Grid.Where(f => f.BankId == BankId && f.BranchId == BankBranchId);
            var list3 = grid3.Select(n => n.BranchId)
               .ToList();
            var list = grid.Select(n => n.JobNumber)
                .ToList();
            if (list != null && list.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list.Contains(r.JobNumber)))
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
                        //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                        Sanction = row.Sanction,
                        SickVacation = row.SickVacation,
                        SituationOnNet = row.SituationOnNet,
                        SituationOnTotal = row.SituationOnTotal,
                        SolidarityFund = row.SolidarityFund,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        Subject = row.Subject,
                        TotalSalary = row.TotalSalary,
                        WithoutPay = row.WithoutPay,
                        CostCenterId = row.CostCenterId,
                        CostCenterName = row.CostCenterName,
                        EmployeeStat = row.EmployeeStat,
                        AdvancePremiumInside = row.AdvancePremiumInside,
                        AdvancePremiumOutside = row.AdvancePremiumOutside,
                        FinalySalary = row.FinalSalary,
                        PrepaidPremium = row.PrepaidSalary,


                    });
                }
            }
            if (list2 != null && list2.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list2.Contains(r.BankId)))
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
                        //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                        Sanction = row.Sanction,
                        SickVacation = row.SickVacation,
                        SituationOnNet = row.SituationOnNet,
                        SituationOnTotal = row.SituationOnTotal,
                        SolidarityFund = row.SolidarityFund,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        Subject = row.Subject,
                        TotalSalary = row.TotalSalary,
                        WithoutPay = row.WithoutPay,
                        CostCenterId = row.CostCenterId,
                        CostCenterName = row.CostCenterName,
                        EmployeeStat = row.EmployeeStat,
                        AdvancePremiumInside = row.AdvancePremiumInside,
                        AdvancePremiumOutside = row.AdvancePremiumOutside,
                        FinalySalary = row.FinalSalary,
                        PrepaidPremium = row.PrepaidSalary,
                        RewindValue = row.RewindValue,
                        AccumulatedValue = row.AccumulatedValue


                    });
                }
            }
            else if (list3 != null && list3.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list3.Contains(r.BranchId)))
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
                        //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                        Sanction = row.Sanction,
                        SickVacation = row.SickVacation,
                        SituationOnNet = row.SituationOnNet,
                        SituationOnTotal = row.SituationOnTotal,
                        SolidarityFund = row.SolidarityFund,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        Subject = row.Subject,
                        TotalSalary = row.TotalSalary,
                        WithoutPay = row.WithoutPay,
                        CostCenterId = row.CostCenterId,
                        CostCenterName = row.CostCenterName,
                        EmployeeStat = row.EmployeeStat,
                        AdvancePremiumInside = row.AdvancePremiumInside,
                        AdvancePremiumOutside = row.AdvancePremiumOutside,
                        FinalySalary = row.FinalSalary,
                        PrepaidPremium = row.PrepaidSalary,
                        RewindValue = row.RewindValue,
                        AccumulatedValue = row.AccumulatedValue

                    });
                }
            }
            ReportDataSource rdc = new ReportDataSource("SalaryForm", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title",model.ReportTitel ));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        // // /// /// //
        /// /// /// /// /السلف والرواتب تقرير
        public ActionResult ReportAdvancePaymentIndex(AdvancePaymentReportModel model, string jobNumber, int BankId, int BankBranchId, int Month, int Year)
        {
            model.Month = Month;
            model.Year = Year;

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AdvancePaymentReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<AdvancePaymentReport>();
            var grid =
                 model.Grid.Where(f => f.JobNumber == jobNumber);
            var grid2 =
              model.Grid.Where(f => f.BankId == BankId && BankBranchId == 0);
            var list2 = grid2.Select(n => n.BankId)
               .ToList();
            var grid3 =
              model.Grid.Where(f => f.BankId == BankId && f.BranchId == BankBranchId);
            var list3 = grid3.Select(n => n.BranchId)
               .ToList();
            var list = grid.Select(n => n.JobNumber)
                .ToList();
            if (list != null && list.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list.Contains(r.JobNumber)))

                {
                    datasources.Add(new AdvancePaymentReport()
                    {
                        AdvancePremium = row?.AdvancePaymentInside ?? row.AdvancePaymentOutside,//////////////////////////


                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        PrepaidSalary = row.PrepaidSalary,
                        CostCenterName = row.CostCenterName,
                        CostCenterId = row.CostCenterId
                        //Date = //////
                    });
                }
            }
            else if (list2 != null && list2.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list2.Contains(r.BankId)))

                {
                    datasources.Add(new AdvancePaymentReport()
                    {
                        AdvancePremium = row?.AdvancePaymentInside == 0 ? row.AdvancePaymentOutside : row.AdvancePaymentInside,//////////////////////////

                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        PrepaidSalary = row.PrepaidSalary,
                        CostCenterName = row.CostCenterName,
                        CostCenterId = row.CostCenterId
                        //Date = //////
                    });
                }
            }
            else if (list3 != null && list3.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list3.Contains(r.BranchId)))

                {
                    datasources.Add(new AdvancePaymentReport()
                    {
                        AdvancePremium = row?.AdvancePaymentInside == 0 ? row.AdvancePaymentOutside : row.AdvancePaymentInside,//////////////////////////
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        PrepaidSalary = row.PrepaidSalary,
                        CostCenterName = row.CostCenterName,
                        CostCenterId = row.CostCenterId
                        //Date = //////
                    });
                }
            }
            ReportDataSource rdc = new ReportDataSource("AdvancePayment", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف والمرتبات المقدمة"));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        // // / tax index report
        public ActionResult TaxReport(TaxReportModel model, string JobNumber, int BankId, int BankBranchId, int month, int year)
        {
            model.Month = month;
            model.Year = year;
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "TaxReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<TaxReport>();

            var grid =
                 model.Grid.Where(f => f.JobNumber == JobNumber.ToString());
            var grid2 =
             model.Grid.Where(f => f.BankId == BankId && BankBranchId == 0);
            var list2 = grid2.Select(n => n.BankId)
               .ToList();
            var grid3 =
              model.Grid.Where(f => f.BankId == BankId && f.BranchId == BankBranchId);
            var list3 = grid3.Select(n => n.BranchId)
               .ToList();
            var list = grid.Select(n => n.JobNumber)
                .ToList();

            // /
            foreach (var row in model.Grid.Where(r => list.Contains(r.JobNumber)))
            {
                var tax = Math.Round(
                    model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.IncomeTax), 3,
                    MidpointRounding.AwayFromZero)
                        + Math.Round(
                            model.Grid.Where(r => r.CostCenterId == row.CostCenterId)
                                .Sum(r => r.JihadTax), 3, MidpointRounding.AwayFromZero)
                        + Math.Round(
                            model.Grid.Where(r => r.CostCenterId == row.CostCenterId)
                                .Sum(r => r.StampTax), 3, MidpointRounding.AwayFromZero);
            }
            if (list != null && list.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list.Contains(r.JobNumber)))
                {
                    var tax = Math.Round(
                  model.Grid.Where(r => r.JobNumber == row.JobNumber).Sum(r => r.IncomeTax), 3,
                  MidpointRounding.AwayFromZero)
                      + Math.Round(
                          model.Grid.Where(r => r.JobNumber == row.JobNumber)
                              .Sum(r => r.JihadTax), 3, MidpointRounding.AwayFromZero)
                      + Math.Round(
                          model.Grid.Where(r => r.JobNumber == row.JobNumber)
                              .Sum(r => r.StampTax), 3, MidpointRounding.AwayFromZero);
                    datasources.Add(new TaxReport()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        ExemptionTax = row.ExemptionTax,
                        IncomeTax = row.IncomeTax,
                        JihadTax = row.JihadTax,
                        NetSalary = row.NetSalary,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        Subject = row.Subject,
                        TotalSalary = row.TotalSalary,
                        TaxTotal = row.TaxSum,
                        CostCenterId = row.CostCenterId,
                        CostCenterName = row.CostCenterName,
                        Tafkeet = new Maths.NumberToWord(tax).ConvertToArabic()

                        //Date = //////
                    });
                }
            }
            else if (list2 != null && list2.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list2.Contains(r.BankId)))
                {
                    var tax = Math.Round(
              model.Grid.Where(r => r.BankId == row.BankId).Sum(r => r.IncomeTax), 3,
              MidpointRounding.AwayFromZero)
                  + Math.Round(
                      model.Grid.Where(r => r.BankId == row.BankId)
                          .Sum(r => r.JihadTax), 3, MidpointRounding.AwayFromZero)
                  + Math.Round(
                      model.Grid.Where(r => r.BankId == row.BankId)
                          .Sum(r => r.StampTax), 3, MidpointRounding.AwayFromZero);
                    datasources.Add(new TaxReport()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        ExemptionTax = row.ExemptionTax,
                        IncomeTax = row.IncomeTax,
                        JihadTax = row.JihadTax,
                        NetSalary = row.NetSalary,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        Subject = row.Subject,
                        TotalSalary = row.TotalSalary,
                        TaxTotal = row.TaxSum,
                        CostCenterId = row.CostCenterId,
                        CostCenterName = row.CostCenterName,
                        Tafkeet = new Maths.NumberToWord(tax).ConvertToArabic()

                        //Date = //////
                    });
                }
            }
            else if (list3 != null && list3.Count() != 0)
            {
                foreach (var row in model.Grid.Where(r => list3.Contains(r.BranchId)))
                {
                    var tax = Math.Round(
          model.Grid.Where(r => r.BranchId == row.BranchId).Sum(r => r.IncomeTax), 3,
          MidpointRounding.AwayFromZero)
              + Math.Round(
                  model.Grid.Where(r => r.BranchId == row.BranchId)
                      .Sum(r => r.JihadTax), 3, MidpointRounding.AwayFromZero)
              + Math.Round(
                  model.Grid.Where(r => r.BranchId == row.BranchId)
                      .Sum(r => r.StampTax), 3, MidpointRounding.AwayFromZero);
                    datasources.Add(new TaxReport()
                    {
                        JobNumber = row.JobNumber,
                        Name = row.Name,
                        ExemptionTax = row.ExemptionTax,
                        IncomeTax = row.IncomeTax,
                        JihadTax = row.JihadTax,
                        NetSalary = row.NetSalary,
                        StampTax = row.StampTax,
                        SubjectSalary = row.SubjectSalary,
                        Subject = row.Subject,
                        TotalSalary = row.TotalSalary,
                        TaxTotal = row.TaxSum,
                        CostCenterId = row.CostCenterId,
                        CostCenterName = row.CostCenterName,
                        Tafkeet = new Maths.NumberToWord(tax).ConvertToArabic()


                        //Date = //////
                    });

                }
            }
            ReportDataSource rdc = new ReportDataSource("TaxReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف الضرائب"));
            reportParameters.Add(new ReportParameter("CompanyName", ""));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        // /// // 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SalaryIndexModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);

            if (Request.IsAjaxRequest())
                return AjaxIndex(model, form);

            switch (form["reportType"])
            {
                case "tax":
                    return HumanResource.Salary.SaveBondNumber(model)
                        ? Tax(model)
                        : HumanResourceState(model);

                case "solidarityFund":
                    return HumanResource.Salary.SaveBondNumber(model)
                        ? SolidarityFund(model)
                        : HumanResourceState(model);

                case "socialSecurityFund":
                    return HumanResource.Salary.SaveBondNumber(model)
                        ? SocialSecurityFund(model)
                        : HumanResourceState(model);

                case "SalaryFormReport":
                    return Report(model.SalaryFormReportModel);

                case "SalaryCardReport":
                    return SalaryCard(model);

                case "salariesTotal":
                    return SalariesTotal();

                case "ClipboardBanking":
                    return Report(model.ClipboardBankingReportModel, model.SalaryCardReportModel);
            }

            return AjaxNotWorking();
        }

        private PartialViewResult AjaxIndex(SalaryIndexModel model, FormCollection form)
        {
            if (form["insideAdvancePremiumFrezh"] != null && !HumanResource.Salary.InsideAdvancePremiumFreeze(model))
                return AjaxHumanResourceState("_IndexForm", model);

            if (form["outsideAdvancePremiumFrezh"] != null && !HumanResource.Salary.OutsideAdvancePremiumFreeze(model))
                return AjaxHumanResourceState("_IndexForm", model);

            if (form["insideAdvancePremiumAllow"] != null && !HumanResource.Salary.InsideAdvancePremiumAllow(model))
                return AjaxHumanResourceState("_IndexForm", model);

            if (form["outsideAdvancePremiumAllow"] != null && !HumanResource.Salary.OutsideAdvancePremiumAllow(model))
                return AjaxHumanResourceState("_IndexForm", model);

            if (form["AdvancePremiumFreezeState"] != null && !HumanResource.Salary.AdvancePremiumFreeze(true))
                return AjaxHumanResourceState("_IndexForm", model);

            if (form["DEAdvancePremiumFreezeState"] != null && !HumanResource.Salary.AdvancePremiumFreeze(false))
                return AjaxHumanResourceState("_IndexForm", model);

            if (form["update"] != null && !HumanResource.Salary.Update(model))
                return AjaxHumanResourceState("_IndexForm", model);

            if (form["RealSalary_State"] != null && !HumanResource.Salary.ImportData(model))
                return AjaxHumanResourceState("_IndexForm", model);

            if (form["close"] != null && !HumanResource.Salary.Close(model))
                return AjaxHumanResourceState("_IndexForm", model);

            var suspendedTrueSalaryId = LongValue(form["suspendedTrueSalaryId"]);


            if (suspendedTrueSalaryId > 0 && !HumanResource.Salary.SuspendedTrue(model, suspendedTrueSalaryId, model.SuspendedNote))
                return AjaxHumanResourceState("_IndexForm", model);

            var suspendedFalseSalaryId = LongValue(form["suspendedFalseSalaryId"]);

            if (suspendedFalseSalaryId > 0 && !HumanResource.Salary.SuspendedFalse(model, suspendedFalseSalaryId))
                return AjaxHumanResourceState("_IndexForm", model);

            var advancePaymentSalaryId = LongValue(form["advancePaymentSalaryId"]);
            if (advancePaymentSalaryId > 0 && !HumanResource.Salary.AdvancePaymentFrozenS(model, advancePaymentSalaryId))
            {
                model = HumanResource.Salary.Index();
                return AjaxHumanResourceState("_IndexForm", model);
            }
            if (form["AdvancePaymentFrozen"] != null && !HumanResource.Salary.AdvancePaymentFrozenG(model))
            {
                model = HumanResource.Salary.Index();
                return AjaxHumanResourceState("_IndexForm", model);
            }
            model = HumanResource.Salary.Index();
            return PartialView("_IndexForm", model);
        }

        public ActionResult SalariesTotal()
        {
            var model = HumanResource.Salary.Index();

            return Report(model.SalariesTotalReportModel);
        }

        public ActionResult SocialSecurityFund(SalaryIndexModel indexModel)
        {
            var model = HumanResource.Salary.Index();

            return Report(model.SocialSecurityFundReportModel, indexModel);
        }

        public ActionResult Tax(SalaryIndexModel indexModel)
        {
            var model = HumanResource.Salary.Index();

            return Report(model.TaxReportModel, indexModel);
        }
        //public ActionResult AdvancePayment()
        //{
        //    var model = HumanResource.Salary.Index();

        //    return Report(model.AdvancePaymentReportModel);
        //}
        //public ActionResult SalaryForm()
        //{
        //    var model = HumanResource.Salary.Index();

        //    return Report(model.SalaryFormReportModel);
        //}
        //public ActionResult SalaryCard(SalaryIndexModel model)
        //{
        //    return Report(model.SalaryCardReportModel);
        //}
        //public ActionResult ClipboardBanking()
        //{
        //    var model = HumanResource.Salary.Index();

        //    return Report(model.ClipboardBankingReportModel, model.SalaryCardReportModel);
        //}
        //public ActionResult SalaryCard()
        //{
        //    var model = HumanResource.Salary.Index();

        //    return Report(model.SalaryCardReportModel);
        //}

        // GET: Salary/Spent
        public ActionResult Spent()
        {
            var model = HumanResource.Salary.Prepare();

            if (model == null)
                return HumanResourceState();

            SaveModel(model);

            return View(model);
        }

        // POST: Salary/Spent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Spent(SalaryFormModel model, string spent, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxSpent(model, spent);
        }

        public PartialViewResult AjaxSpent(SalaryFormModel model, string spent)
        {
            HumanResource.Salary.Refresh(model);

            if (spent == null)
            {
                ModelState.Clear();
                return PartialView("_FormSpent", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_FormSpent", model);

            if (!HumanResource.Salary.Spent(model))
                return AjaxHumanResourceState("_FormSpent", model);

            CallRedirect();

            return PartialView("_FormSpent", model);
        }

        public ActionResult Edit(long id)
        {
            var model = HumanResource.Salary.Find(id);

            if (model == null)
                return HumanResourceState();

            model.SalaryId = id;

            //foreach (var list in model.TemporaryList)
            //{
            //    if (!model.TemporaryPremiumList.Any(p => p.PremiumId == list.PremiumId))
            //    {
            //        var premium = model.SalaryPremiumList.FirstOrDefault(e => e.PremiumId == list.PremiumId);
            //        model.TemporaryPremiumList.Add(new TemSalaryPremiumListItem()
            //        {
            //            Value = premium?.Value ?? 0,
            //            PremiumId = premium.PremiumId,
            //            ISAdvancePremmium = premium.ISAdvancePremmium,
            //        });
            //    }

            //}
            SaveModel(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(long id, SalaryFormModel model, string save, string savePremium
            , string savedModel, int? editPremiumId, int? deleteTemporaryPremiumId)
        {
            LoadModel(model, savedModel);
            model.TemporaryPremiumList.ToList().AddRange(model.NotTemporaryPremiumList.ToList());
            foreach (var row in model.TemporaryPremiumList)
            {
                foreach (var row2 in model.TemporaryPremiumList.Where(s => s.PremiumId == row.PremiumId))
                {
                    row2.ISAdvancePremmium = row.ISAdvancePremmium;
                    row2.Value = row.Value;


                }

            }
            foreach (var list in model.SalaryAdvancPremiumList)
            {
                if (!model.TemporaryPremiumList.Any(p => p.PremiumId == list.PremiumId))
                {
                    var premium = model.SalaryAdvancPremiumList.FirstOrDefault(e => e.PremiumId == list.PremiumId);
                    model.TemporaryPremiumList.Add(new TemSalaryPremiumListItem()
                    {
                        Value = premium?.Value ?? 0,
                        PremiumId = premium.PremiumId,
                        ISAdvancePremmium = premium.ISAdvancePremmium,
                    });
                }

            }

            foreach (var row in model.PremiumList)
            {
                foreach (var row2 in model.TemporaryPremiumList.Where(s => s.PremiumId == row.PremiumId))
                {
                    row2.ISAdvancePremmium = row.ISAdvancePremmium;
                    row2.Inspect = row.ISValueInpect;
                }
            }
            return ManageRequest(model, save, savePremium, editPremiumId, deleteTemporaryPremiumId);
        }

        private PartialViewResult ManageRequest(SalaryFormModel model, string save, string savePremium
            , int? editPremiumId, int? deleteTemporaryPremiumId)
        {
            // Save
            if (save != null)
            {
                if (!HumanResource.Salary.Edit(model))
                    return AjaxHumanResourceState("_Form", model);
                model = HumanResource.Salary.Find(model.SalaryId);
            }
            else
            {
                // SelectPremium
                if (editPremiumId != null && editPremiumId > 0)
                    return SelectPremium(model, editPremiumId.Value);

                // DeletePremium
                if (deleteTemporaryPremiumId != null && deleteTemporaryPremiumId > 0)
                    return DeletePremium(model, deleteTemporaryPremiumId.Value);

                if (savePremium != null)
                {
                    if (model.TemporaryPremium.TemporaryPremiumId == 0)
                    {
                        if (!HumanResource.Salary.CreatePremium(model))
                            return AjaxHumanResourceState("_Form", model);
                    }

                    if (model.TemporaryPremium.TemporaryPremiumId > 0)
                    {
                        if (!HumanResource.Salary.EditPremium(model))
                            return AjaxHumanResourceState("_Form", model);
                    }
                    ModelState.Clear();
                }
            }

            //CallRedirect();
            return PartialView("_Form", model);
        }

        private PartialViewResult SelectPremium(SalaryFormModel model, int temporaryPremiumId)
        {
            ModelState.Clear();
            model.TemporaryPremium.TemporaryPremiumId = temporaryPremiumId;

            if (!HumanResource.Salary.SelectPremium(model))
            {
                return AjaxHumanResourceState("_Form", model);
            }

            return PartialView("_Form", model);
        }

        private PartialViewResult DeletePremium(SalaryFormModel model, int temporaryPremiumId)
        {
            ModelState.Clear();
            model.TemporaryPremium.TemporaryPremiumId = temporaryPremiumId;

            if (!HumanResource.Salary.DeletePremium(temporaryPremiumId, model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        public void LoadModel(SalaryFormModel model, string savedModel)
        {

            var loadedModel = LoadSavedModel<SalaryFormModel>(savedModel);

            if (loadedModel == null)
                return;
            model.Subject = loadedModel.Subject;
            model.SalaryId = loadedModel.SalaryId;
            model.TemporaryPremium.TemporaryPremiumGrid = loadedModel.TemporaryPremium.TemporaryPremiumGrid;
            model.CanSubmit = loadedModel.CanSubmit;
            model.MonthDate = loadedModel.MonthDate;
            model.BankName = loadedModel.BankName;
            model.EmployeeName = loadedModel.EmployeeName;
            model.SolidarityFund = loadedModel.SolidarityFund;
            model.Absence = loadedModel.Absence;
            //model.ExtraWork = loadedModel.ExtraWork;
            model.JihadTax = loadedModel.JihadTax;
            model.SickVacation = loadedModel.SickVacation;
            //model.ExtraWorkVacation = loadedModel.ExtraWorkVacation;
            model.EmployeeShare = loadedModel.EmployeeShare;
            model.StampTax = loadedModel.StampTax;
            model.ExemptionTax = loadedModel.ExemptionTax;
            model.NetSalary = loadedModel.NetSalary;
            model.BasicSalary = loadedModel.BasicSalary;
            model.CompanyShare = loadedModel.CompanyShare;
            model.SubjectSalary = loadedModel.SubjectSalary;
            model.TotalSalary = loadedModel.TotalSalary;
            model.IncomeTax = loadedModel.IncomeTax;
            model.BankBranchName = loadedModel.BankBranchName;
            //model.AbsenceDays = loadedModel.AbsenceDays;
            model.EmployeeId = loadedModel.EmployeeId;
            model.BankBranchId = loadedModel.BankBranchId;
            model.BankId = loadedModel.BankId;
            model.BoundNumber = loadedModel.BoundNumber;
            model.Date = loadedModel.Date;
            //model.ExtraWorkHoures = loadedModel.ExtraWorkHoures;
            //model.ExtraWorkVacationHoures = loadedModel.ExtraWorkVacationHoures;
            model.FinalSalary = loadedModel.FinalSalary;
            model.JobNumber = loadedModel.JobNumber;
            model.SalaryPremiumList = loadedModel.SalaryPremiumList.Select(s => new SalaryPremiumListItem()
            {
                PremiumId = s.PremiumId,
                Value = model.PremiumList.Any(p => p.PremiumId == s.PremiumId && p.IsTemporary == IsTemporary.IsTemporary)
                 ? model.SalaryPremiumList.FirstOrDefault(p => p.PremiumId == s.PremiumId)?.Value ?? 0
                 : s.Value
            }).ToList();

            model.AdvanseListItem = loadedModel.AdvanseListItem;
            model.TemporaryList = loadedModel.TemporaryList;
            model.NotTemporaryList = loadedModel.NotTemporaryList;
            model.NotTemporaryPremiumList = loadedModel.NotTemporaryPremiumList;

            loadedModel.TemporaryPremiumList = loadedModel.TemporaryPremiumList.Select(s => new TemSalaryPremiumListItem()
            {
                PremiumId = s.PremiumId,
                Value = model.TemporaryPremiumListNewValues.Any(p => p.PremiumId == s.PremiumId)
                    ? model.TemporaryPremiumListNewValues.FirstOrDefault(p => p.PremiumId == s.PremiumId)?.Value ?? 0
                    : s.Value
            }).ToList();
            foreach (var list in loadedModel.TemporaryList)
            {
                if (!loadedModel.TemporaryPremiumList.Any(p => p.PremiumId == list.PremiumId))
                {
                    var premium = model.TemporaryPremiumListNewValues.FirstOrDefault(e => e.PremiumId == list.PremiumId);
                    loadedModel.TemporaryPremiumList.Add(new TemSalaryPremiumListItem()
                    {
                        Value = premium?.Value ?? 0,
                        PremiumId = premium.PremiumId,
                        ISAdvancePremmium = premium.ISAdvancePremmium,
                    });
                }

            }
            model.TemporaryPremiumList = loadedModel.TemporaryPremiumList;
            //***********************************************************************
            loadedModel.SalaryAdvancPremiumList = loadedModel.SalaryAdvancPremiumList.Select(s => new SalaryAdvancePymentListItem()
            {
                PremiumId = s.PremiumId,
                Value = model.SalaryAdvancPremiumListNewValues.Any(p => p.PremiumId == s.PremiumId)
                    ? model.SalaryAdvancPremiumListNewValues.FirstOrDefault(p => p.PremiumId == s.PremiumId)?.Value ?? 0
                    : s.Value
            }).ToList();
            foreach (var list in loadedModel.AdvanseListItem)
            {
                if (!loadedModel.SalaryAdvancPremiumList.Any(p => p.PremiumId == list.PremiumId))
                {
                    var premium = model.SalaryAdvancPremiumListNewValues.FirstOrDefault(e => e.PremiumId == list.PremiumId);
                    loadedModel.SalaryAdvancPremiumList.Add(new SalaryAdvancePymentListItem()
                    {
                        Value = premium?.Value ?? 0,
                        PremiumId = premium.PremiumId,
                    });
                }

            }
            model.SalaryAdvancPremiumList = loadedModel.SalaryAdvancPremiumList;
        }
        public void LoadModel(SalaryIndexModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SalaryIndexModel>(savedModel);

            if (loadedModel == null)
                return;

            model.SalaryGrid = loadedModel.SalaryGrid;
            //model.SalaryGrid = loadedModel.SalaryGrid.Select(r => new SalaryGridRow()
            //{
            //    SuspendedNote = model.SalaryGrid.FirstOrDefault(m => m.SalaryId == r.SalaryId)?.SuspendedNote,
            //    SalaryId = r.SalaryId,
            //    JobNumber = r.JobNumber,
            //    BasicSalary = r.BasicSalary,
            //    EmployeeName = r.EmployeeName,
            //    FinalSalary = r.FinalSalary,
            //    IsSuspended = r.IsSuspended,
            //    TotalSalary = r.TotalSalary,
            //}).ToList();
            model.CanEdit = loadedModel.CanEdit;
            model.CanSpent = loadedModel.CanSpent;
            model.CanSuspended = loadedModel.CanSuspended;
            model.CanClose = loadedModel.CanClose;
            model.CanUpdate = loadedModel.CanUpdate;
            model.AdvancePaymentReportModel = loadedModel.AdvancePaymentReportModel;
            model.SocialSecurityFundReportModel = loadedModel.SocialSecurityFundReportModel;
            model.SolidarityFundReportModel = loadedModel.SolidarityFundReportModel;
            model.TaxReportModel = loadedModel.TaxReportModel;
            model.SalaryFormReportModel = loadedModel.SalaryFormReportModel;
            model.ClipboardBankingReportModel = loadedModel.ClipboardBankingReportModel;
            model.SalaryCardReportModel = loadedModel.SalaryCardReportModel;
            model.BankList = loadedModel.BankList;
        }
        public ActionResult Report(SolidarityFundReportModel model, SalaryIndexModel indexModel)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SolidarityFundReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SolidarityFundReport>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new SolidarityFundReport()
                {
                    JobNumber = row.JobNumber,
                    Name = row.Name,
                    TotalSalary = row.TotalSalary,
                    SolidarityFund = row.SolidarityFund,
                    CostCenterId = row.CostCenterId,
                    CostCenterName = row.CostCenterName,
                    Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.SolidarityFund), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()
                    //BondNumber = 
                    //Date = //////
                });
            }

            ReportDataSource rdc = new ReportDataSource("SolidarityFund", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف التضامن"));
            reportParameters.Add(new ReportParameter("BondNumber", indexModel.SolidarityFundBondNumber));
            reportParameters.Add(new ReportParameter("CompanyName", ""));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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

        public ActionResult Report(TaxReportModel model, SalaryIndexModel indexModel)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "TaxReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<TaxReport>();

            foreach (var row in model.Grid)
            {
                var tax = Math.Round(
                    model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.IncomeTax), 3,
                    MidpointRounding.AwayFromZero)
                        + Math.Round(
                            model.Grid.Where(r => r.CostCenterId == row.CostCenterId)
                                .Sum(r => r.JihadTax), 3, MidpointRounding.AwayFromZero)
                        + Math.Round(
                            model.Grid.Where(r => r.CostCenterId == row.CostCenterId)
                                .Sum(r => r.StampTax), 3, MidpointRounding.AwayFromZero);

                datasources.Add(new TaxReport()
                {
                    JobNumber = row.JobNumber,
                    Name = row.Name,
                    ExemptionTax = row.ExemptionTax,
                    IncomeTax = row.IncomeTax,
                    JihadTax = row.JihadTax,
                    NetSalary = row.NetSalary,
                    StampTax = row.StampTax,
                    SubjectSalary = row.SubjectSalary,
                    TotalSalary = row.TotalSalary,
                    TaxTotal = row.TaxSum,
                    CostCenterId = row.CostCenterId,
                    CostCenterName = row.CostCenterName,
                    Tafkeet = new Maths.NumberToWord(tax).ConvertToArabic()

                    //Date = //////
                });
            }

            ReportDataSource rdc = new ReportDataSource("TaxReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف الضرائب"));
            reportParameters.Add(new ReportParameter("BondNumber", indexModel.TaxBondNumber));
            reportParameters.Add(new ReportParameter("CompanyName", ""));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult Report(SocialSecurityFundReportModel model, SalaryIndexModel indexModel)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SocialSecurityFund.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SocialSecurityFundReport>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new SocialSecurityFundReport()
                {
                    JobNumber = row.JobNumber,
                    Name = row.Name,
                    TotalSalary = row.TotalSalary,
                    CompanyShare = row.CompanyShare,
                    EmployeeShare = row.EmployeeShare,
                    GuaranteeType = row.GuaranteeType,
                    SafeShare = row.SafeShare,
                    CostCenterName = row.CostCenterName,
                    CostCenterId = row.CostCenterId,
                    Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.SafeShare ?? 0), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()
                    //
                    //Date = //////
                });
            }

            ReportDataSource rdc = new ReportDataSource("SocialSecurityFund", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف الضمان الاجتماعي"));
            reportParameters.Add(new ReportParameter("BondNumber", indexModel.SocialSecurityFundBondNumber));
            reportParameters.Add(new ReportParameter("CompanyName", ""));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult Report(AdvancePaymentReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "AdvancePaymentReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<AdvancePaymentReport>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new AdvancePaymentReport()
                {
                    AdvancePremium = row.AdvancePaymentInside,//////////////////////////
                    JobNumber = row.JobNumber,
                    Name = row.Name,
                    PrepaidSalary = row.PrepaidSalary,
                    CostCenterName = row.CostCenterName,
                    CostCenterId = row.CostCenterId
                    //Date = //////
                });
            }

            ReportDataSource rdc = new ReportDataSource("AdvancePayment", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف والمرتبات المقدمة"));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult Report(SalariesTotalReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalariesTotalReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SalariesTotalReport>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new SalariesTotalReport()
                {
                    SolidarityFund = row.SolidarityFund,
                    JihadTax = row.JihadTax,
                    StampTax = row.StampTax,
                    ContributionInSecurity = row.ContributionInSecurity,
                    SocialSecurityFund = row.SocialSecurityFund,
                    SafeShareSocialSecurity = row.SafeShareSocialSecurity,
                    CompanyShareSocialSecurity = row.CompanyShareSocialSecurity,
                    DeducationTotal = row.DeducationTotal,
                    MawadaFund = row.MawadaFund,
                    SalariesNumber = row.SalariesNumber,
                    SalariesTotal = row.SalariesTotal,
                    SalariesNet = row.SalariesNet,
                    BasicSalaries = row.BasicSalaries
                });
            }

            ReportDataSource rdc = new ReportDataSource("SalariesTotal", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("ReportParameter1", "وزارة الدفاع جهاز البحوث التطبيقية والبحوث"));
            reportParameters.Add(new ReportParameter("ReportParameter2", "اجماليات المرتبات المدفوعة"));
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
        public ActionResult Report(SalaryFormReportModel model)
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

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SalaryFormReport>();

            foreach (var row in model.Grid)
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
                    //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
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
                    AdvancePremiumInside = row.AdvancePremiumInside,
                    AdvancePremiumOutside = row.AdvancePremiumOutside,
                    FinalySalary = row.FinalSalary,
                    PrepaidPremium = row.PrepaidSalary,


                });
            }

            ReportDataSource rdc = new ReportDataSource("SalaryForm", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "استمارة المرتبات"));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult Report(SalaryCardReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryCardReport.rdlc");



            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;

            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SalaryCard>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new SalaryCard()
                {
                    JobNumber = row.JobNumber,
                    Name = row.Name,
                    BasicSalary = row.BasicSalary,
                    Absence = row.Absence,
                    CompanyShare = row.CompanyShare,
                    EmployeeShare = row.EmployeeShare,
                    ExemptionTax = row.ExemptionTax,
                    ExtraWork = row.ExtraWork,
                    ExtraWorkVacation = row.ExtraWorkVacation,
                    IncomeTax = row.IncomeTax,
                    JihadTax = row.JihadTax,
                    NetSalary = row.NetSalary,
                    //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                    Sanction = row.Sanction,
                    SickVacation = row.SickVacation,
                    SolidarityFund = row.SolidarityFund,
                    StampTax = row.StampTax,
                    SubjectSalary = row.SubjectSalary,
                    TotalSalary = row.TotalSalary,
                    WithoutPay = row.WithoutPay,
                    BondNumber = row.BondNumber,
                    BankName = row.BankName,
                    EmployeeName = row.EmployeeName,
                    ExtraWorkFixed = row.ExtraWorkFixed,
                    BankBranchName = row.BankBranchName,
                    //PrepaidSalaryAndAdvancePremium = ,
                    //SituationOnTotal = ,
                    BounName = row.BounName,
                    BounValue = row.BounValue,
                    FinancialNumber = row.FinancialNumber,
                    GuaranteeType = row.GuaranteeType,
                    SecurityNumber = row.SecurityNumber,
                    //EmployeeId = row.em


                });
            }

            ReportDataSource rdc = new ReportDataSource("SalaryCard", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "بطاقة المرتب"));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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
        public ActionResult Report(ClipboardBankingReportModel model, SalaryCardReportModel smodel)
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

            //-----
            //List<string> lst = new List<string>();
            //lst.Add("ClipboardBankingReport.rdlc");
            //lst.Add("SalaryCardReport.rpt");
            //string reportpath = "";
            //foreach (string rpt in lst)
            //{
            //    // Refresh  report viewer
            //    reportpath = Path.Combine(Server.MapPath("~/Reports"), rpt);
            //    lr.ReportEmbeddedResource = reportpath;



            //}

            //------


            if (!HumanResource.Salary.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<ClipboardBanking>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new ClipboardBanking()
                {
                    JobNumber = row.JobNumber,
                    BondNumber = row.BondNumber,
                    EmployeeName = row.EmployeeName,
                    BankBranchId = row.BankBranchId,
                    BankBranchName = row.BankBranchName,
                    FinalySalary = row.FinalySalary,
                    NationalNumber = row.NationalNumber,
                    Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.BankBranchId == row.BankBranchId).Sum(r => r.FinalySalary), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                });
            }

            ReportDataSource rdc = new ReportDataSource("ClipboardBanking", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "الحافظة المصرفية"));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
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

            //------------------------
            //    LocalReport lr2 = new LocalReport();

            //    path = Path.Combine(Server.MapPath("~/Reports"), "SalaryCardReport.rdlc");


            //    if (System.IO.File.Exists(path))
            //    {
            //        lr2.ReportPath = path;
            //        lr2.ReportEmbeddedResource = path;
            //    }
            //    else
            //    {
            //        return RedirectToAction(nameof(Index));
            //    }

            //    if (!HumanResource.Salary.View(smodel))
            //        return AjaxHumanResourceState("_Form", model);

            //    var datasources1 = new HashSet<SalaryCard>();

            //    foreach (var row in smodel.Grid)
            //    {
            //        datasources1.Add(new SalaryCard()
            //        {
            //            JobNumber = row.JobNumber,
            //            Name = row.Name,
            //            BasicSalary = row.BasicSalary,
            //            Absence = row.Absence,
            //            CompanyShare = row.CompanyShare,
            //            EmployeeShare = row.EmployeeShare,
            //            ExemptionTax = row.ExemptionTax,
            //            ExtraWork = row.ExtraWork,
            //            ExtraWorkVacation = row.ExtraWorkVacation,
            //            IncomeTax = row.IncomeTax,
            //            JihadTax = row.JihadTax,
            //            NetSalary = row.NetSalary,
            //            //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
            //            Sanction = row.Sanction,
            //            SickVacation = row.SickVacation,
            //            SolidarityFund = row.SolidarityFund,
            //            StampTax = row.StampTax,
            //            SubjectSalary = row.SubjectSalary,
            //            TotalSalary = row.TotalSalary,
            //            WithoutPay = row.WithoutPay,
            //            BondNumber = row.BondNumber,
            //            BankName = row.BankName,
            //            EmployeeName = row.EmployeeName,
            //            ExtraWorkFixed = row.ExtraWorkFixed,
            //            BankBranchName = row.BankBranchName,
            //            //PrepaidSalaryAndAdvancePremium = ,
            //            //SituationOnTotal = ,
            //            BounName = row.BounName,
            //            BounValue = row.BounValue,
            //            FinancialNumber = row.FinancialNumber,
            //            GuaranteeType = row.GuaranteeType,
            //            SecurityNumber = row.SecurityNumber,
            //            //EmployeeId = row.em


            //        });
            //    }

            //    ReportDataSource rdc1 = new ReportDataSource("SalaryCard", datasources1);
            //    ReportParameterCollection reportParameters1 = new ReportParameterCollection();
            //    reportParameters1.Add(new ReportParameter("Title", "بطاقة المرتب"));
            //    reportParameters1.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
            //    lr2.SetParameters(reportParameters1);
            //    lr2.DataSources.Add(rdc1);


            //    //------------------------
            //    string mimeType2;
            //    string encoding2;
            //    string filenameextention2;
            //    string deviceinfo2 =
            //        "<DeviceInfo>" +
            //        "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
            //        "</DeviceInfo>";
            //    Warning[] warnings2;
            //    string[] stream2;
            //    byte[] renderedBytes2;
            //    renderedBytes2 = lr2.Render(
            //        "PDF",
            //        deviceinfo2,
            //        out mimeType2,
            //        out encoding2,
            //        out filenameextention2,
            //        out stream2,
            //        out warnings2);

            //    var rd = renderedBytes.ToList();
            //    rd.AddRange(renderedBytes2);

            //    return File(rd.ToArray(), mimeType + mimeType2);
        }

        private void LoadModel(importsalaryFormModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<importsalaryFormModel>(savedModel);

            if (loadedModel == null)
                return;
            model.ArabicFullName = loadedModel.ArabicFullName;
            model.financialnumberMinistry = loadedModel.financialnumberMinistry;
            model.JobNumber = loadedModel.JobNumber;
        }

        public ActionResult ImportSalary()
        {
            // var model = Accounting.AccountingManual.Prepare();
            var model = HumanResource.Employee.Prepare();

            if (model == null)
                return HumanResourceState();

            var viewModel = new ImportSalaryViewModel()
            {
                jobNumber = ExcelColumnType.A,
                ArabicFullName = ExcelColumnType.C,
                financialnumberMinistry = ExcelColumnType.D,
                Year = DateTime.Now.Year
            };

            if (model.ImportSalaryGrid.Count() <= 1)
                return View(viewModel);

            //    Accounting.Message = ModelMessage.AlreadyExistedManual;
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportSalary(ImportSalaryViewModel viewModel, HttpPostedFileBase file)
        {


            var G = new HashSet<ImportSalaryViewModel.importsalaryGridRow>();
            var H = new HashSet<ImportSalaryViewModel.importsalaryGridRow1>();
            var prepareModel = HumanResource.Employee.Prepare();
            if (prepareModel == null)
                return HumanResourceState();
            //if (prepareModel.ImportSalaryGrid.Count() > 1)
            //{
            //    HumanResource.Message = "لا يمكنك استيراد دليل حسابات جديد , هناك سجلات موجودة بالفعل ..";
            //    return View(viewModel);
            //}

            if (!viewModel.IsValid(ModelState))
                return View(viewModel);

            var fileName = "";
            var path = "";

            if (file != null && file.ContentLength > 0)
            {
                fileName = Path.GetFileName(file.FileName);

                if (fileName == null)
                {
                    HumanResource.Message = "FileNotFound";
                    return View(viewModel);
                }
                path = Path.Combine(Server.MapPath("~/Tempfiles/"), fileName);
                file.SaveAs(path);
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                HumanResource.Message = "file not uploaded";
                return View(viewModel);
            }
            using (var xlPackage = new ExcelPackage(new FileInfo(path)))
            {
                var myWorksheet = xlPackage.Workbook.Worksheets.First(); //select sheet here
                var totalRows = viewModel.EndRow ?? myWorksheet.Dimension.End.Row;
                var beginRow = viewModel.BeginRow ?? 1;

                List<importsalaryFormModel> testGrid = new List<importsalaryFormModel>();
                List<SalaryFormModel> testGrid2 = new List<SalaryFormModel>();

                for (var rowNum = beginRow; rowNum <= totalRows; rowNum++) //selet starting row here
                {
                    var viewmodel = new importsalaryFormModel()
                    {
                        JobNumber = myWorksheet.Cells[rowNum, (int)viewModel.jobNumber]?.Value?.ToString(),
                        ArabicFullName = myWorksheet.Cells[rowNum, (int)viewModel.ArabicFullName]?.Value?.ToString(),
                        financialnumberMinistry = myWorksheet.Cells[rowNum, (int)viewModel.financialnumberMinistry]?.Value?.ToString(),
                        //     Basicsalaryfi = myWorksheet.Cells[rowNum, (int)viewModel.BasicSalary]?.Value?.ToString(),
                        Year = viewModel.Year,
                        Confirm = true,
                    };

                    if (viewmodel.financialnumberMinistry == null && viewmodel.ArabicFullName == null)
                        continue;

                    testGrid.Add(viewmodel);

                    //if (HumanResource.Employee.CompreSalary(viewmodel))
                    //{
                    //var grid = 
                    G.Add(new ImportSalaryViewModel.importsalaryGridRow()
                    {
                        ArabicFullName = viewmodel.ArabicFullName,
                        financialnumberMinistry = viewmodel.financialnumberMinistry,
                    });


                    //}
                    //var modelsalary = HumanResource.Employee.IndexSalaryimport();
                    //if (modelsalary != null)
                    //{
                    //    foreach (var modelsalar in modelsalary.EmployeeSalaryGrid)
                    //    {
                    //        if (modelsalar.financialnumberMinistry != viewmodel.financialnumberMinistry)
                    //        {
                    //            var grid = new ImportSalaryViewModel.importsalaryGridRow1()
                    //            {
                    //                ArabicFullName = modelsalar.ArabicFullName,
                    //                JobNumber = modelsalar.JobNumber,
                    //                financialnumberMinistry = modelsalar.financialnumberMinistry
                    //            };
                    //            H.Add(grid);
                    //        }
                    //    }
                    //}
                }
                HumanResource.Employee.CompreSalary(testGrid, testGrid2);
                //   return View(viewModel);

                viewModel.IMPORTGRID = G;

                //  viewModel.IMPORTGRID1 = H;
            }
            return View(viewModel);
        }
        // GET: SalaryReport
        public ActionResult IndexSalaryReport()
        {

            var model = HumanResource.Salary.IndexSalaryReport();


            if (model == null)
                return HumanResourceState();

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexSalaryReport(SalaryReportModel model, FormCollection form)
        {
            LoadModel(model, form["savedModel"]);

            string id;

            switch (form["reportType"])
            {
                case "ExportELReport":
                    id = "Exel";

                    return SalaryReport(model,  form,id);
                case "Report":
                    //default:
                    id = "PDF";
                    if (!Request.IsAjaxRequest())
                        return SalaryReport(model, form ,id);
                    break;
            }

            //HumanResource.Salary.Refresh(model);

            //if (!Request.IsAjaxRequest())

            //    switch (form["reportType"])
            //    {
            //        case "Report":
            //            return SalaryReport(model, form);
            //    }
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
        public ActionResult SalaryReport(SalaryReportModel model,  FormCollection collection,string id=null)
        {
            int totalSelected = 0;
            foreach (string key in collection.AllKeys)
            {
                int subTotalSelected = collection.GetValues(key).Where(x => x.Contains("true")).Count();
                totalSelected += subTotalSelected;
              

            }
            return Report(model, totalSelected,id);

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
        public ActionResult Report(SalaryReportModel model, int numberSelect,string id=null)
        {
            var grid = new GridView();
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
                return AjaxHumanResourceState("_Form", model);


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
                        MonyeNumber = row.BondNumber,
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
                    });
                    grid.DataSource = datasources;
                    grid.DataBind();
                }
            }

            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            var i = 9.5;
            var selectedCheck = i - numberSelect;
            string par = BindColumnFilter(model);
            ReportDataSource rdc = new ReportDataSource("SalaryForm", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "تقرير المالية"));
            reportParameters.Add(new ReportParameter("Date", model.Year + "-" + model.Month));
            reportParameters.Add(new ReportParameter("Department", Department));
            reportParameters.Add(new ReportParameter("CompanyName", LongName));
            reportParameters.Add(new ReportParameter("FullNameSize", selectedCheck + "in"));
            reportParameters.Add(new ReportParameter("ColumnFilter", par));
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            if (id == "Exel")
            {

                string reportType = "Excel";//PrintType;
                string mimeType;
                string encoding;
                string fileNameextention = "xlsx";
                string deviceinfo =
                    "<DeviceInfo>" +
                        "<OutPutFormat>" + fileNameextention + "</OutPutFormat>" +
                        "<PageWidth>11.69in</PageWidth>" +
                        "<PageHeight>8.27in</PageHeight>" +
                        "<MarginTop>0.1in</MarginTop>" +
                        "<MarginLeft>0.1in</MarginLeft>" +
                        "<MarginRight>0.1in</MarginRight>" +
                        "<MarginBottom>0.1in</MarginBottom>" +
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
                //عرض كجدول

                //Response.ClearContent();
                //Response.Buffer = true;
                //Response.AddHeader("content-disposition", "attachment; filename=SummaryReport.xls");
                //Response.ContentType = "application/ms-excel";

                //Response.ContentEncoding = System.Text.Encoding.Unicode;
                //Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());

                //System.IO.StringWriter sw = new System.IO.StringWriter();
                //System.Web.UI.HtmlTextWriter hw = new HtmlTextWriter(sw);

                //grid.RenderControl(hw);

                //Response.Write(sw.ToString());
                //Response.End();



            }
            else
            {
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
        public string BindColumnFilter(SalaryReportModel model)
        {
            string[] str = new string[25];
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
                str[6] = "FinalSalary";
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
                str[14] = "Discount";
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

            return new JavaScriptSerializer().Serialize(str);
        }

    }
}