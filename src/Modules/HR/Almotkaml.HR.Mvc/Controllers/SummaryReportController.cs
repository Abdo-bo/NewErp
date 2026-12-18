using Almotkaml.HR.Models;
using Almotkaml.HR.Reports;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Almotkaml.HR.Mvc.Controllers
{
    
    public class SummaryReportController : BaseController
    {
        IList<decimal> dd = new List<decimal>();
        // GET: SocialSecurityFund
        public ActionResult Index()
        {
            var model = HumanResource.SummaryReport .Prepare();
            if (model == null)
                return HumanResourceState();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SummaryReportModel model, string search,  FormCollection form, string savedModel)
        {
            string id;
            //LoadModel(model, savedModel);
            LoadModel(model, form["savedModel"]);
            

                switch (form["reportType"])
            {
                case "ExportELReport":
                    id = "Exel";
                    
                    return Report(model, id);

                default:
                    id = "PDF";
                    if (!Request.IsAjaxRequest())
                        return Report(model, id);
                    break;
            }

           
            HumanResource.SummaryReport .Refresh(model);

            return AjaxIndex(model, search);
        }
        private PartialViewResult AjaxIndex(SummaryReportModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!HumanResource.SummaryReport .View(model))
                return AjaxHumanResourceState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(SummaryReportModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<SummaryReportModel>(savedModel);

            if (loadedModel == null)
                return;

            model.Grid = loadedModel.Grid;
        }

        public ActionResult Report(SummaryReportModel model,string id=null)
        {
            var grid = new GridView();
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "SalariesTotalReport.rdlc");


            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.ReportEmbeddedResource = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.SummaryReport.View(model))
                return AjaxHumanResourceState("_Form", model);

            var datasources = new HashSet<SalariesTotalReport>();
            var AdvancePaymentInside = model.Grid.Select(s => s.AdvancePaymentInside).Sum();
            var AdvancePaymentOutside = model.Grid.Select(s => s.AdvancePaymentOutside).Sum();


            datasources.Add(new SalariesTotalReport()//خلاصة جهاز البحوث
            {

                ExtraValue = model.Grid.Select(s => s.ExtraValue).Sum(),
                SalariesTotal = model.Grid.Select(s => s.TotalSalary).Sum(),
                BasicSalaries = model.Grid.Select(s => s.BasicSalary).Sum(),
                CompanyShare = model.Grid.Sum(s => s.CompanyShare),//.Sum() ,//* decimal.Parse("0.105"),
                EmployeeShare = model.Grid.Sum(s => s.EmployeeShare),//.Sum() ,//* decimal.Parse(" 0.0375"),
                SafeShare = model.Grid.Sum(s => s.SafeShare),//.Sum()*decimal.Parse(" 0.0075"),
                ContributionInSecurity = model.Grid.Select(s => s.SafeShare + s.CompanyShare).Sum(),
                DeducationTotal = model.Grid.Select(s => s.DiscountTotal).Sum(),
                JihadTax = model.Grid.Select(s => s.JihadTax).Sum(),
                IncomeTax = model.Grid.Select(s => s.IncomeTax).Sum(),
                AdvancePayment = model.PremiumCheckDiscountList.Where(e => e.PremiumId == 2 || e.PremiumId == 5).Select(e => e.Value).Sum(),//سلف المودة1+المودة2// AdvancePaymentInside + AdvancePaymentOutside,
                Alimony = model.Grid.Select(s => s.Alimony).Sum(),
                SalariesNet = model.Grid.Select(s => s.FinalySalary).Sum(),
                SalariesNumber = model.Grid.Where(s => s.EmployeeID != null).Count(),
                SolidarityFund = model.Grid.Sum(s => s.SolidarityFund),//.Sum() * decimal.Parse("0.01"),
                StampTax = model.Grid.Select(s => s.StampTax).Sum(),
                Sanction = model.Grid.Select(s => s.Sanction).Sum(),
                Absence = model.Grid.Select(s => s.Absence).Sum(),
                Clamp = model.Grid.Select(s => s.Clamp * 40 / 100).Sum(),
                Subsistence = model.Grid.Select(s => s.Subsistence).Sum(),
                Premium = model.Grid.Select(s => s.Premium).Sum(),
                Mwada = model.PremiumCheckDiscountList.Where(e => e.PremiumId == 3 && model.IsSubsended == false).Select(e => e.Value).Sum(),
                ExtraWork = model.Grid.Select(s => s.ExtraWork).Sum(),
                ExtraGeneralValue = model.Grid.Select(s => s.ExtraGeneralValue).Sum(),
                RewardValue = model.Grid.Select(s => s.RewardValue).Sum(),
                PremiumActive = model.Grid.Select(s => s.Discound).Sum(),

                OtherDiscount = model.PremiumCheckDiscountList.Where(e => e.PremiumId == 4 && model.IsSubsended == false).Select(e => e.Value).Sum(),
                TotalOtherAdvance = model.Grid.Select(s => s.TotalOtherAdvance).Sum(),
                TotalOtherBonuses = model.Grid.Select(s => s.TotalOtherBonuses).Sum(),
                TotalOtherDiscounts = model.Grid.Select(s => s.TotalOtherDiscounts).Sum(),
                BonusesIsNotSubject = model.BonusesIsNotSubject,
                DiscountsIsNotSubject = model.DiscountsIsNotSubject,
                MawadaFund = model.PremiumCheckDiscountList.Where(h=>model.IsSubsended==false).Select(p => p.Value).Sum(),
            });
            grid.DataSource = datasources;
            grid.DataBind();
            //********************************************
            var _premiumCheckBounList = new List<PremiumCheckListItem>();
            foreach (var premium in model.PremiumCheckSettingReport.Where(e => e.DiscountOrBoun == DiscountOrBoun.Boun))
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
            foreach (var premium in model.PremiumCheckSettingReport.Where(e => e.DiscountOrBoun != DiscountOrBoun.Boun))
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

            ////********************************************

            var PayrollUnit = HumanResource.StartUp.CompanyInfo.PayrollUnit;// وحدة المرتبات
            var References = HumanResource.StartUp.CompanyInfo.References;//المراجع
            var FinancialAuditor = HumanResource.StartUp.CompanyInfo.FinancialAuditor;//المراقب المالي
            var FinancialAffairs = HumanResource.StartUp.CompanyInfo.FinancialAffairs;// الشئون المالية
            var LongName = HumanResource.StartUp.CompanyInfo.LongName;// اسم الشركة
            var Department = HumanResource.StartUp.CompanyInfo.Department;// القسم
            var UserName = HumanResource.StartUp.ApplicationUser.Title;


            ReportDataSource rdc = new ReportDataSource("SalariesTotal", datasources);
            ReportDataSource rdc2 = new ReportDataSource("DataSetPremium", _premiumCheckBounList);
            ReportDataSource rdc3 = new ReportDataSource("DataSetPremium2", _premiumCheckDiscountList);

            ReportParameterCollection reportParameters = new ReportParameterCollection();
            reportParameters.Add(new ReportParameter("Title", "إجمالي المرتبات المدفوعة"));
            reportParameters.Add(new ReportParameter("Month", model.Year + "-" + model.Month));//
            reportParameters.Add(new ReportParameter("UserTitle", UserName));
            reportParameters.Add(new ReportParameter("FinancialAffairs", FinancialAffairs));// الشئون المالية
            reportParameters.Add(new ReportParameter("FinancialAuditor", FinancialAuditor));//المراقب المالي
            reportParameters.Add(new ReportParameter("PayrollUnit", PayrollUnit));//وحدة المرتبات
            reportParameters.Add(new ReportParameter("References", References));// المراجع
            reportParameters.Add(new ReportParameter("ClampTitle", "الهيئات القضائية"));
            reportParameters.Add(new ReportParameter("SubsistenceTitle", "الإعاشة"));
            reportParameters.Add(new ReportParameter("PremiumTitle", "مكافئات والعمل الإضافي"));
            lr.SetParameters(reportParameters);
            lr.DataSources.Add(rdc);
            lr.DataSources.Add(rdc2);
            lr.DataSources.Add(rdc3);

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

                //lr.SetParameters(reportParameters);
                //lr.DataSources.Add(rdc);
                //lr.DataSources.Add(rdc2);
                //lr.DataSources.Add(rdc3);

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
            //return null;

        }
    }
}