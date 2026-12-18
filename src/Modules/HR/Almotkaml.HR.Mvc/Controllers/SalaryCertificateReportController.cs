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
    
    public class SalaryCertificateReportController : BaseController
    {
        IList<decimal> dd = new List<decimal>();
        public string repType;
        // GET: SalaryCertificateReport
        public ActionResult Index()
        {
            var model = HumanResource.SalariesFormReport.PrepareCertificate();
            if (model == null)
                return HumanResourceState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SalaryCertificateReportModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);

           
            if (!Request.IsAjaxRequest())
                return Report(model);

            HumanResource.SalariesFormReport.Refresh(model);

            return AjaxIndex(model, search);
        }
        private PartialViewResult AjaxIndex(SalaryCertificateReportModel model, string search)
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

        private void LoadModel(SalaryCertificateReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SalaryCertificateReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }
       
        public ActionResult Report(SalaryCertificateReportModel model)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalaryCertificateReport.rdlc");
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

            var datasources = new HashSet<SalaryCertificatReport>();
            var SaveList = new HashSet<SalaryCertificatReport>();

            foreach (var row in model.Grid)
            {


                datasources.Add(new SalaryCertificatReport()
                {
                    Alimony=row.Alimony,
                    NationalNumber = row.NationalNumber,
                    EmployeeName = row.EmployeeName,
                    MawadaFund = row.MawadaFund,
                    BasicSalary = row.BasicSalary,
                    SolidarityFund = row.SolidarityFund,
                    SocialSecurityFund = row.SocialSecurityFund,
                    JihadTax = row.JihadTax,
                    NetSalary = row.NetSalary,
                    AdvancePaymentValue = row.AdvancePaymentValue,
                    DiscountTotal = row.TotalDiscounts,
                    Boun = row.Boun,
                    SalaryTotal = row.TotalSalary,
                    AdvancePaymentName = row.AdvancePaymentName,
                    Degree = row.Degree.ToString(),
                    DiscountName = row.DiscountName,
                    SalariesTotal=row.TotalSalary,
                    Absence = row.Absence,
                    CompanyShare = row.CompanyShare,
                    EmployeeShare = row.EmployeeShare,
                    ExtraWork = row.ExtraWork,
                    IncomeTax = row.IncomeTax,
                    Sanction = row.Sanction,
                    SickVacation = row.SickVacation,
                    StampTax = row.StampTax,
                    RewindValue = row.RewindValue,
                    AccumulatedValue = row.AccumulatedValue,
                    GroupLife = row.GroupLife,
                    TotalOtherAdvance = row.TotalOtherAdvance,
                    TotalOtherBonuses = row.TotalOtherBonuses,
                    TotalOtherDiscounts = row.TotalOtherDiscounts,
                });
            }

            if (datasources != null)
            {
                SaveList.Add(new SalaryCertificatReport()
                {ExtraWork=datasources.FirstOrDefault().ExtraWork,
                    Alimony=datasources.FirstOrDefault().Alimony,
                    Absence =datasources.FirstOrDefault().Absence,
                    NationalNumber = datasources.FirstOrDefault().NationalNumber,
                    EmployeeName = datasources.FirstOrDefault().EmployeeName,
                    MawadaFund = datasources.FirstOrDefault().MawadaFund,
                    BasicSalary = datasources.FirstOrDefault().BasicSalary,
                    SolidarityFund = datasources.FirstOrDefault().SolidarityFund,
                    SocialSecurityFund = datasources.FirstOrDefault().SocialSecurityFund,
                    JihadTax = datasources.FirstOrDefault().JihadTax,
                    NetSalary = datasources.FirstOrDefault().NetSalary,
                    AdvancePaymentValue = datasources.FirstOrDefault().AdvancePaymentValue,
                    DiscountTotal = datasources.FirstOrDefault().DiscountTotal,
                    Boun = datasources.FirstOrDefault().Boun,
                    SalaryTotal = datasources.FirstOrDefault().SalaryTotal,
                    AdvancePaymentName = datasources.FirstOrDefault().AdvancePaymentName,
                    Degree = datasources.FirstOrDefault().Degree.ToString(),
                    IncomeTax = datasources.FirstOrDefault().IncomeTax,
                    Sanction = datasources.FirstOrDefault().Sanction,
                    SickVacation = datasources.FirstOrDefault().SickVacation,
                    StampTax = datasources.FirstOrDefault().StampTax,
                    RewindValue = datasources.FirstOrDefault().RewindValue,
                    AccumulatedValue = datasources.FirstOrDefault().AccumulatedValue,
                    GroupLife = datasources.FirstOrDefault().GroupLife,
                    CompanyShare = datasources.FirstOrDefault().CompanyShare,
                    EmployeeShare = datasources.FirstOrDefault().EmployeeShare,
                    CompanyShareSocialSecurity = datasources.FirstOrDefault().CompanyShareSocialSecurity,
                });
            }
            //********************************************

            var _premiumCheckBounList = new List<PremiumCheckListItem>();
            foreach (var premium in model.PremiumCheckListItem.Where(e => e.DiscountOrBoun == DiscountOrBoun.Boun))
            {
                foreach (var premium2 in model.PremiumCheckBounList)
                {
                    if (premium2.PremiumId == premium.PremiumId && !_premiumCheckBounList.Any(s => s.PremiumId == premium2.PremiumId))
                        _premiumCheckBounList.Add(new PremiumCheckListItem()
                        {
                            PremiumId = model.PremiumCheckBounList.Where(p => p.PremiumId == premium.PremiumId).FirstOrDefault().PremiumId,
                            Name = model.PremiumCheckBounList.Where(p => p.PremiumId == premium.PremiumId).FirstOrDefault().Name,
                            Value = model.PremiumCheckBounList.Where(p => p.PremiumId == premium.PremiumId).Sum(p => p.Value),
                            IsSelected = model.PremiumCheckBounList.Where(p => p.PremiumId == premium.PremiumId).FirstOrDefault().IsSelected,
                        });

                }
            }

            var _premiumCheckDiscountList = new List<PremiumCheckListItem>();
            foreach (var premium in model.PremiumCheckListItem.Where(e => e.DiscountOrBoun != DiscountOrBoun.Boun))
            {
                foreach (var premium2 in model.PremiumCheckDiscountList)
                {
                    if (premium2.PremiumId == premium.PremiumId && !_premiumCheckDiscountList.Any(s => s.PremiumId == premium2.PremiumId))
                        _premiumCheckDiscountList.Add(new PremiumCheckListItem()
                        {
                            PremiumId = model.PremiumCheckDiscountList.Where(p => p.PremiumId == premium.PremiumId).FirstOrDefault().PremiumId,
                            Name = model.PremiumCheckDiscountList.Where(p => p.PremiumId == premium.PremiumId).FirstOrDefault().Name,
                            Value = model.PremiumCheckDiscountList.Where(p => p.PremiumId == premium.PremiumId).Sum(p => p.Value),
                            IsSelected = model.PremiumCheckDiscountList.Where(p => p.PremiumId == premium.PremiumId).FirstOrDefault().IsSelected,
                        });
                }
            }

            var word = new Maths.NumberToWord(SaveList.Sum(r => r.NetSalary)).ConvertToArabic();


            ReportDataSource rdc = new ReportDataSource("SalaryCertificate", SaveList);
            ReportDataSource rdc1 = new ReportDataSource("DataSet1", _premiumCheckBounList);
            ReportDataSource rdc2 = new ReportDataSource("DataSet2", _premiumCheckDiscountList);

            ReportParameterCollection reportParameters = new ReportParameterCollection
            {
                new ReportParameter("ReportParameter1", word),
            };

            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            lr.DataSources.Add(rdc1);
            lr.DataSources.Add(rdc2);
            string mimeType;
            string encoding;
            string filenameextention;
            string deviceinfo =
                "<DeviceInfo>" +
                "<OutPutFormat>" + "PDF" + "</OutPutFormat>" +
                "</DeviceInfo>";
            Warning[] warnings;
            string[] stream;
            var renderedBytes = lr.Render(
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