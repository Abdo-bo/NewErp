using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Almotkaml.HR.Business;
using Almotkaml.HR.EntityCore;
namespace Almotkaml.HR.Mvc.Controllers
{

    public class SalariesFormReportController : BaseController
    {
        IList<decimal> dd = new List<decimal>();
        public string repType;
        // GET: SalariesFormReport
        public ActionResult Index()
        {
            var model = HumanResource.SalariesFormReport.Prepare();
            if (model == null)
                return HumanResourceState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SalariesFormReportModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            if (!Request.IsAjaxRequest())
                return Report(model);

            HumanResource.SalariesFormReport.Refresh(model);

            return AjaxIndex(model, search);
        }
        private PartialViewResult AjaxIndex(SalariesFormReportModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.SalariesFormReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(SalariesFormReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SalariesFormReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
            model.StaticOrDynamic = loadedModel.StaticOrDynamic;

        }
        public ActionResult Report(SalariesFormReportModel model)
        {
            if (model.PremiumCheck)
            {
                repType = "Excel";
                return ReportSalaryFormExcel(model);
            }
            else
            {
                
                if(!model.StaticOrDynamic)
                    return ReportSalaryForm(model);//إستمارة جهاز البحوث- Static
                else return ReportSalaryFormDynamic(model);//إستمارة جهاز البحوث- Static
            }

        }
        public ActionResult ReportSalaryFormDynamic(SalariesFormReportModel model)//إستمارة جهاز البحوث- Dynamic
        {

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryFormReport003.rdlc");//إستمارة جهاز البحوث- Dynamic
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }


            if (!HumanResource.SalariesFormReport.View(model))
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
                        CenterName = row.CenterName,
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
                            BankName = row.BankName,
                            BondNumber = row.BondNumber,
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
                    BankName = model.Grid.Where(e => e.EmployeeID == sf.EmployeeID.ToString()).FirstOrDefault().BankName,
                    BondNumber = model.Grid.Where(e => e.EmployeeID == sf.EmployeeID.ToString()).FirstOrDefault().BondNumber,
                };
                PremiumSalaryFormList.Add(dto);
            }

            var Department = HumanResource.StartUp.CompanyInfo.LongName;// القسم
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة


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
            reportParameters.Add(new ReportParameter("CompanyName", LongName));// اسم الشركة
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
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
        public ActionResult ReportSalaryFormExcel(SalariesFormReportModel model)
        {

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryForm.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }


            if (!HumanResource.SalariesFormReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new List<SalaryFormReport>();
            var PremiumCheckListHeader = new List<string[]>();
            var PremiumCheckListValues = new List<string[]>();



            var PremiumSettingSalaryFormList = new List<PremiumAllSalaryFormListItem>();
            var PremiumSalaryFormList = new List<PremiumSalaryFormListItemReport>();

            foreach (var row in model.Grid)
            {
                if (row.FinalySalary != 0)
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
                            BankName = row.BankName,
                            BondNumber = row.BondNumber,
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
                    BankName = model.Grid.Where(e => e.EmployeeID == sf.EmployeeID.ToString()).FirstOrDefault().BankName,
                    BondNumber = model.Grid.Where(e => e.EmployeeID == sf.EmployeeID.ToString()).FirstOrDefault().BondNumber,
                };
                PremiumSalaryFormList.Add(dto);
            }

            var Department = HumanResource.StartUp.CompanyInfo.LongName;// القسم

            //*************************************************************
            //var PremiumSalaryFormListRow1 = new List<PremiumSalaryFormListItemReport>();
            //var PremiumSalaryFormListRow2 = new List<PremiumSalaryFormListItemReport>();
            //var PremiumSalaryFormListRow3 = new List<PremiumSalaryFormListItemReport>();
            //var PremiumSalaryFormListRow4 = new List<PremiumSalaryFormListItemReport>();
            //var PremiumSalaryFormListRow5 = new List<PremiumSalaryFormListItemReport>();

            //for (var i = 1; i <= model2.Row; i++)
            //{
            //    var startLoca = (model2.Col * i) - model2.Col;
            //    var sf = PremiumSalaryFormList.Where(e => e.Location > startLoca && e.Location <= (model2.Col * i));

            //    if (i == 1)
            //        PremiumSalaryFormListRow1 = sf.ToList();
            //    else if (i == 2)
            //        PremiumSalaryFormListRow2 = sf.ToList();
            //    else if (i == 3)
            //        PremiumSalaryFormListRow3 = sf.ToList();
            //    else if (i == 4)
            //        PremiumSalaryFormListRow4 = sf.ToList();
            //    else if (i == 5)
            //        PremiumSalaryFormListRow5 = sf.ToList();

            //}

            //*************************************************************

            ReportDataSource rdc = new ReportDataSource("SalaryForm", datasources);
            ReportDataSource rdc1 = new ReportDataSource("DataSetPremium2", PremiumSalaryFormList.OrderByDescending(e => e.Location));
            //ReportDataSource rdc2 = new ReportDataSource("DataSetPremium2", PremiumSalaryFormListRow2.OrderByDescending(e => e.Location));
            //ReportDataSource rdc3 = new ReportDataSource("DataSetPremium3", PremiumSalaryFormListRow3.OrderByDescending(e => e.Location));
            //ReportDataSource rdc4 = new ReportDataSource("DataSetPremium4", PremiumSalaryFormListRow4.OrderByDescending(e => e.Location));
            //ReportDataSource rdc5 = new ReportDataSource("DataSetPremium5", PremiumSalaryFormListRow5.OrderByDescending(e => e.Location));

            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "استمارة المرتبات"));
            reportParameters.Add(new ReportParameter("Date", model.Year + " - " + model.Month));
            reportParameters.Add(new ReportParameter("Department", Department));

            //reportParameters.Add(new ReportParameter("ColCount1", model2.Row.ToString()));
            //reportParameters.Add(new ReportParameter("ColCount2", model2.Col.ToString()));
            //*********************************************************************
            //if(model2.PremiumListReport.Count < 0)
            //{
            //    return RedirectToAction(nameof(Index));
            //}
            //PremiumCheckListHeader.Add(new string[]
            // {
            //                model2.PremiumListReport.FirstOrDefault().Name,
            // });
            //string[] premiums = (PremiumCheckListHeader.ToList().FirstOrDefault()[0]).Split(',');
            //reportParameters.Add(new ReportParameter("PremiumName1", premiums[0]));
            //reportParameters.Add(new ReportParameter("PremiumName2", premiums[1]));
            //reportParameters.Add(new ReportParameter("PremiumName3", premiums[2]));
            //reportParameters.Add(new ReportParameter("PremiumName4", premiums[3]));
            //reportParameters.Add(new ReportParameter("PremiumName5", premiums[4]));
            //reportParameters.Add(new ReportParameter("PremiumName6", premiums[5]));
            //reportParameters.Add(new ReportParameter("PremiumName7", premiums[6]));
            //reportParameters.Add(new ReportParameter("PremiumName8", premiums[7]));
            //reportParameters.Add(new ReportParameter("PremiumName9", premiums[8]));
            ////********************************
            //reportParameters.Add(new ReportParameter("HiddenCol1", Boolean.FalseString, false));
            //reportParameters.Add(new ReportParameter("HiddenCol2", Boolean.FalseString, false));
            //reportParameters.Add(new ReportParameter("HiddenCol3", Boolean.FalseString, false));
            //reportParameters.Add(new ReportParameter("HiddenColsPremium", Boolean.FalseString, false));
            //*********************************************************************

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            lr.DataSources.Add(rdc1);
            //lr.DataSources.Add(rdc2);
            //lr.DataSources.Add(rdc3);
            //lr.DataSources.Add(rdc4);
            //lr.DataSources.Add(rdc5);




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

        }
        public ActionResult ReportSalaryForm(SalariesFormReportModel model)//إستمارة جهاز البحوث- Static
        {
            var test = HumanResource.Salary.test();

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryFormReport001.rdlc");//إستمارة جهاز البحوث- Static
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }


            if (!HumanResource.SalariesFormReport.ViewStatic(model))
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
                           ExtraValue = row.PremiumListReport.Where(e => e.PremiumId == 6).Select(e => e.Value).Sum(),
                           Subsistence = row.Subsistence ,
                           TotalDiscount = row.TotalDiscounts,
                           FinancialNumber = row.FinancialNumber,
                           BondNumber = row.BondNumber,
                           BankName = row.BankName + " " + row.BankBranchName,
                           DateSalary = "درجة " + row.Degree + " و علاوة " + row.Boun,
                           Catering = row.PremiumListReport.Where(e => e.PremiumId == 11).Select(e => e.Value).Sum(),    //علاوة تموين
                           Distinction = row.PremiumListReport.Where(e => e.PremiumId == 8).Select(e => e.Value).Sum(),  //علاوة التمييز
                           Retention = row.PremiumListReport.Where(e => e.PremiumId == 10).Select(e => e.Value).Sum(),   //علاوة إحتفاظ
                           Scarred = row.PremiumListReport.Where(e => e.PremiumId == 9).Select(e => e.Value).Sum(),      //علاوة ندب
                           Alimony = row.Alimony,      // نفقة شرعية
                           MawadaFund =  row.PremiumListReport.Where(e => e.PremiumId == 7).Select(e => e.Value).Sum(),    //صندوق المودة
                           MawadaAdvancePayment = row.PremiumListReport.Where(e => e.PremiumId == 3 ).Select(e => e.Value).Sum(),  //سلف المودة1+المودة2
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

    }
}