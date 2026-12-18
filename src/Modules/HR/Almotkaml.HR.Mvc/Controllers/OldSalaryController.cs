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
    public class OldSalaryController : BaseController
    {
        // GET: OldSalary
        public ActionResult Index(SalaryIndexModel fromModel)
        {
            var model = fromModel.Month != null && fromModel.Year != null
                ? HumanResource.OldSalary.Index(fromModel)
                : HumanResource.OldSalary.Index();

            if (model == null)
                return HumanResourceState();

            ModelState.Clear();
            return View(model);
        }
        public ActionResult Edit(int id)
        {
            var model = HumanResource.OldSalary.Find(id);

            if (model == null)
                return HumanResourceState();

            model.SalaryId = id;

            SaveModel(model);

            return View(model);
        }


        public void LoadModel(SalaryIndexModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SalaryIndexModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Month = loadedModel.Month;
            model.Year = loadedModel.Year;
            model.SalaryGrid = loadedModel.SalaryGrid;

        }

        public void LoadModel(SalaryFormModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SalaryFormModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Month = loadedModel.Month;
            model.Year = loadedModel.Year;

        }

        public ActionResult SolidarityFund(SalaryIndexModel indexModel)
        {
            var model = HumanResource.OldSalary.Index(indexModel);

            return Report(model.SolidarityFundReportModel, indexModel);
        }
        public ActionResult SocialSecurityFund(SalaryIndexModel indexModel)
        {
            var model = HumanResource.OldSalary.Index(indexModel);

            return Report(model.SocialSecurityFundReportModel);
        }
        public ActionResult Tax(SalaryIndexModel indexModel)
        {
            var model = HumanResource.OldSalary.Index(indexModel);

            return Report(model.TaxReportModel);
        }
        public ActionResult AdvancePayment(SalaryIndexModel indexModel)
        {
            var model = HumanResource.OldSalary.Index(indexModel);

            return Report(model.AdvancePaymentReportModel);
        }
        public ActionResult SalaryForm(SalaryIndexModel indexModel)
        {
            var model = HumanResource.OldSalary.Index(indexModel);
            model.SalaryFormModel.Month = model.Month??0;
            model.SalaryFormModel.Year = model.Year??0;
            return Report(model.SalaryFormModel);
        }
        //public ActionResult SalaryCard(SalaryFormModel fromModel, int id, string savedModel)
        //{
        public ActionResult SalaryCard(int id)
        {
            //LoadModel(fromModel, savedModel);
            var model = HumanResource.OldSalary.Find(id);

            return Report(model.SalaryCardReportModel, id);
        }
        //public ActionResult ClipboardBanking()
        //{
        //    var model = HumanResource.Salary.Index();

        //    return Report(model.ClipboardBankingReportModel);
        //}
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

        public ActionResult Report(TaxReportModel model)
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
                    Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.IncomeTax), 3, MidpointRounding.AwayFromZero)
                    + Math.Round(model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.JihadTax), 3, MidpointRounding.AwayFromZero)
                    + Math.Round(model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.StampTax), 3, MidpointRounding.AwayFromZero)).ConvertToArabic()

                    //Date = //////
                });
            }

            ReportDataSource rdc = new ReportDataSource("TaxReport", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف الضرائب"));
            reportParameters.Add(new ReportParameter("BondNumber", ""));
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
        public ActionResult Report(SocialSecurityFundReportModel model)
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
                    Tafkeet = new Maths.NumberToWord(Math.Round(model.Grid.Where(r => r.CostCenterId == row.CostCenterId).Sum(r => r.SafeShare??0), 3, MidpointRounding.AwayFromZero)).ConvertToArabic(),
                    SecurityNumber = row.SecurityNumber,
                    NationalNumber = row.NationalNumber,
                    SocialSecurityFundBondNumber = row.SocialSecurityFundBondNumber
                });
            }

            ReportDataSource rdc = new ReportDataSource("SocialSecurityFund", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف الضمان الاجتماعي"));
            reportParameters.Add(new ReportParameter("BondNumber", ""));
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
            string path = Path.Combine(Server.MapPath("~/Reports"), "AdvanceDetectionReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.OldSalary.View(model))
                return AjaxHumanResourceState("_Form", model);

            //var datasources = new HashSet<AdvancePaymentReport>();

            //foreach (var row in model.Grid)
            //{
            //    datasources.Add(new AdvancePaymentReport()
            //    {
            //        AdvancePremium = row.AdvancePayment,
            //        JobNumber = row.JobNumber,
            //        Name = row.Name,
            //        PrepaidSalary = row.PrepaidSalary,
            //        CostCenterName = row.CostCenterName,
            //        CostCenterId = row.CostCenterId
            //        //Date = //////
            //    });
            //}

            var datasources = new HashSet<AdvanceDetection>();

            foreach (var row in model.Grid)
            {
                datasources.Add(new AdvanceDetection()
                {
                    TafKeet = row.PremiumumName,

                    JobNumber = row.JobNumber,
                    EmployeeName = row.EmployeeName,
                    Value = row.Value,
                    Date = row.Date,
                    InstallmentValue = row.InstallmentValue,
                    Rest = row.Rest
                });
            }

            var _dateMonth = "حتى شهر " + HumanResource.Salary.GetMonthDate();
            //add by ali alherbade 26-05-2019
            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            var _advanceName = "";//model2.AdvanseNameID > 0 ? datasources.FirstOrDefault()?.TafKeet : "";
            // end add 

            ReportDataSource rdc = new ReportDataSource("AdvanceDetection", datasources);
            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "كشف بالسلف والمرتبات المقدمة"));
            reportParameters.Add(new ReportParameter("DateFrom", _dateMonth));
            reportParameters.Add(new ReportParameter("DateTo", ""));
            reportParameters.Add(new ReportParameter("Department", Department));//القسم
            reportParameters.Add(new ReportParameter("CompanyName", LongName));// اسم الشركة
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            reportParameters.Add(new ReportParameter("References", References));// المراجع
            reportParameters.Add(new ReportParameter("AdvanceName", _advanceName));// السلفة
            //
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
                    PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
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
                    EmployeeStat = row.EmployeeStat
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
        public ActionResult Report(SalaryFormModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryFormReport003.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            //model.SalarySettlement = SalarySettlement.SalaryForm;
            if (!HumanResource.OldSalary.SearchByDate(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new List<SalaryFormReport>();
            var PremiumCheckListHeader = new List<string[]>();
            var PremiumCheckListValues = new List<string[]>();


            var AdvancePaymentInside = model.Grid.Select(s => s.AdvancePaymentInside).Sum();
            var AdvancePaymentOutside = model.Grid.Select(s => s.AdvancePaymentOutside).Sum();

            var PremiumSettingSalaryFormList = new List<PremiumAllSalaryFormListItem>();
            var PremiumSalaryFormList = new List<PremiumSalaryFormListItemReport>();

            foreach (var row in model.Grid)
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
                        PremiumCheckListItemReport = row.PremiumListReport.ToList(),
                        TotalOtherAdvance = row.TotalOtherAdvance,
                        TotalOtherBonuses = row.TotalOtherBonuses,
                        TotalOtherDiscounts = row.TotalOtherDiscounts,
                        TotalDiscounts = row.TotalDiscounts,
                    });


                    foreach (var prem in model.PremiumCheckSettingSalaryFormReport.Where(p => p.SalaryForm != 0))
                    {
                        var SalaryFormValue = row.GetType().GetProperty(prem.SalaryForm.ToString()) == null ? 0 : row.GetType().GetProperty(prem.SalaryForm.ToString()).GetValue(row, null);
                        var dto = new PremiumSalaryFormListItemReport()
                        {
                            EmployeeID = Convert.ToInt32(row.EmployeeID),
                            PremiumId = prem.PremiumId,
                            Name = prem.Name,
                            Value = Convert.ToDecimal(SalaryFormValue),
                            DiscountOrBoun = prem.DiscountOrBoun,
                            ISAdvancePremmium = prem.ISAdvancePremmium,
                            IsSelected = prem.IsSelected,
                            Location = prem.Location,
                            LocationXY = prem.LocationXY,
                            SalaryForm = prem.SalaryForm,
                            EmployeeFullName = row.Name,
                            JobNumber = row.JobNumber,
                        };
                        PremiumSalaryFormList.Add(dto);
                    }



                }

            }

            var PremiumCheckListItem = model.PremiumCheckListItem;
            foreach (var sf in model.PremiumCheckListItem)
            {

                var dto = new PremiumSalaryFormListItemReport()
                {
                    EmployeeID = sf.EmployeeID,
                    PremiumId = sf.PremiumId,
                    Name = sf.Name,
                    Value = sf.Value,
                    DiscountOrBoun = sf.DiscountOrBoun,
                    ISAdvancePremmium = sf.ISAdvancePremmium,
                    IsSelected = sf.IsSelected,
                    Location = sf.Location,
                    LocationXY = sf.LocationXY,
                    SalaryForm = sf.SalaryForm,
                    EmployeeFullName = model.Grid.Where(e => e.EmployeeID == sf.EmployeeID.ToString()).FirstOrDefault().Name,
                    JobNumber = model.Grid.Where(e => e.EmployeeID == sf.EmployeeID.ToString()).FirstOrDefault().JobNumber,

                };
                PremiumSalaryFormList.Add(dto);
            }

            var Department = HumanResource.StartUp.CompanyInfo.LongName;// القسم

            //*************************************************************
            var PremiumSalaryFormListRow1 = new List<PremiumSalaryFormListItemReport>();
            var PremiumSalaryFormListRow2 = new List<PremiumSalaryFormListItemReport>();
            var PremiumSalaryFormListRow3 = new List<PremiumSalaryFormListItemReport>();
            var PremiumSalaryFormListRow4 = new List<PremiumSalaryFormListItemReport>();
            var PremiumSalaryFormListRow5 = new List<PremiumSalaryFormListItemReport>();

            for (var i = 1; i <= model.Row; i++)
            {
                var startLoca = (model.Col * i) - model.Col;
                var sf = PremiumSalaryFormList.Where(e => e.Location > startLoca && e.Location <= (model.Col * i));

                if (i == 1)
                    PremiumSalaryFormListRow1 = sf.ToList();
                else if (i == 2)
                    PremiumSalaryFormListRow2 = sf.ToList();
                else if (i == 3)
                    PremiumSalaryFormListRow3 = sf.ToList();
                else if (i == 4)
                    PremiumSalaryFormListRow4 = sf.ToList();
                else if (i == 5)
                    PremiumSalaryFormListRow5 = sf.ToList();

            }

            //*************************************************************

            ReportDataSource rdc = new ReportDataSource("SalaryForm", datasources);
            ReportDataSource rdc1 = new ReportDataSource("DataSetPremium1", PremiumSalaryFormListRow1.OrderByDescending(e => e.Location));
            ReportDataSource rdc2 = new ReportDataSource("DataSetPremium2", PremiumSalaryFormListRow2.OrderByDescending(e => e.Location));
            ReportDataSource rdc3 = new ReportDataSource("DataSetPremium3", PremiumSalaryFormListRow3.OrderByDescending(e => e.Location));
            ReportDataSource rdc4 = new ReportDataSource("DataSetPremium4", PremiumSalaryFormListRow4.OrderByDescending(e => e.Location));
            ReportDataSource rdc5 = new ReportDataSource("DataSetPremium5", PremiumSalaryFormListRow5.OrderByDescending(e => e.Location));

            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "استمارة المرتبات"));
            reportParameters.Add(new ReportParameter("Date", model.Year + " - " + model.Month));
            reportParameters.Add(new ReportParameter("Department", Department));

            reportParameters.Add(new ReportParameter("ColCount1", model.Row.ToString()));
            reportParameters.Add(new ReportParameter("ColCount2", model.Col.ToString()));

            //*********************************************************************

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            lr.DataSources.Add(rdc1);
            lr.DataSources.Add(rdc2);
            lr.DataSources.Add(rdc3);
            lr.DataSources.Add(rdc4);
            lr.DataSources.Add(rdc5);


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

        public ActionResult Report(SalaryCardReportModel model, int id)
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

            if (!HumanResource.OldSalary.View(model, id))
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
    }
}