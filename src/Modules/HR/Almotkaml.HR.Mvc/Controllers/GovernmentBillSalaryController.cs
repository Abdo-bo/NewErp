using System.Web.Mvc;
using Almotkaml.HR.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using Almotkaml.Extensions;
using System.IO;
using Microsoft.Reporting.WebForms;

namespace Almotkaml.HR.Mvc.Controllers
{
	public class GovernmentBillSalaryController : BaseController //Accounting.Mvc.Controllers.GovernmentBillController
	{
		// GET: Bill
		public ActionResult Index()
		{
			var model = HumanResource.GovernmentBillSalary.Index();

			if (model == null)
				return HumanResourceState();

			SaveModel(model);
			return View(model);
		}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Index(GovernmentBillIndexModel model, FormCollection form)
		{
			var getDeport = IntValue((form["GetDeport"]));
		 
			if (getDeport == 1)
			{
				model.DeportStatus = true;
				model.BillGrid = model.BillGrid.Where(a => a.Deport == true);
			}
			else
			{
				model.DeportStatus = false;
				model.BillGrid = model.BillGrid.Where(a => a.Deport == false);
			}
	  

			if (model == null) return HumanResourceState();

			SaveModel(model);
		
			return View(model);
		}
	    public ActionResult Create()
		{
			var model = HumanResource.GovernmentBillSalary.Prepare();

			if (model == null)
				return HumanResourceState();

			return View(model);
		}
		// POST: Bill/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Create(GovernmentBillSalaryModel model, FormCollection form, string savedModel)
		{
			var model2 = model.Month != null && model.Year != null
				? HumanResource.GovernmentBillSalary.Prepare(model)
				: HumanResource.GovernmentBillSalary.Prepare();

			if (model == null)
				return HumanResourceState();

            //***********************************************************

            if (model.Month != null && model.Year != null && model2.SalaryBillItemsList.Count() > 0)
            {
               
                model2 = GetData(model2);
                model.AccountingSalaryFormList = model2.AccountingSalaryFormList;
                model.SalaryBillItemsList = model2.SalaryBillItemsList;
            }
            LoadModel(model,savedModel);
			if (!Request.IsAjaxRequest())
				return AjaxNotWorking();

			return AjaxCreate(model, form);
		}
		private PartialViewResult AjaxCreate(GovernmentBillSalaryModel model, FormCollection form)
		{
			HumanResource.GovernmentBillSalary.Refresh(model);                   


	

			if (!ModelState.IsValid)
				return PartialView("_FormCreate", model);

			if(!model.AccountingSalaryFormList.Any(a=>a.IsSelected==true))
				return PartialView("_FormCreate", model);

			if (!HumanResource.GovernmentBillSalary.Create(model))
				return AjaxHumanResourceState("_FormCreate", model);

			CallRedirect(model.BillId);
			return PartialView("_FormCreate", model);
		}
        public GovernmentBillSalaryModel GetData(GovernmentBillSalaryModel model)
        {
            model = HumanResource.GovernmentBillSalary.Prepare(model);
            var accountingSalaryFormList = new List<AccountingSalaryFormListItem>();
            var salariesFormTotal = new HashSet<SummaryList>();
            var salarySettlementReportModel = new SalarySettlementReportModel();
            //****************************************************************************************
            salarySettlementReportModel.Month = model.Month ?? 0;
            salarySettlementReportModel.Year = model.Year ?? 0;
            var Grid=HumanResource.SalarySettlementReport.GetSalaryImprovement(salarySettlementReportModel);
            //****************************************************************************************
            salariesFormTotal.Add(new SummaryList()
            {
                BasicSalaries = salarySettlementReportModel.Grid.Select(s => s.BasicSalary).Sum(),
                SocialSolidarityFund = salarySettlementReportModel.Grid.Select(s => s.SolidarityFund).Sum(),
                ContributionInSecurity = salarySettlementReportModel.Grid.Select(s => s.CompanyShare).Sum() + salarySettlementReportModel.Grid.Select(s => s.SafeShare).Sum(),
                CompanyShare = salarySettlementReportModel.Grid.Select(s => s.CompanyShare).Sum(),
                EmployeeShare = salarySettlementReportModel.Grid.Select(s => s.EmployeeShare).Sum(),
                SafeShare = salarySettlementReportModel.Grid.Select(s => s.SafeShare).Sum(),
                JihadTax = salarySettlementReportModel.Grid.Select(s => s.JihadTax).Sum(),
                Alimony = salarySettlementReportModel.Grid.Select(s => s.Alimony).Sum(),      // نفقة شرعية
                MawadaFund = salarySettlementReportModel.Grid.Select(s => s.PremiumListReport.Where(e => e.PremiumId == 3).Select(e => e.Value).Sum()).Sum(),    //صندوق المودة
                MawadaAdvancePayment = salarySettlementReportModel.Grid.Select(s => s.PremiumListReport.Where(e => e.PremiumId == 2 || e.PremiumId == 5).Select(e => e.Value).Sum()).Sum(),  //سلف المودة1+المودة2
                LibyanArmyAdvancePayment = salarySettlementReportModel.Grid.Select(s => s.PremiumListReport.Where(e => e.PremiumId == 4).Select(e => e.Value).Sum()).Sum(),  //سلف الجيش الليبي

            });

            foreach (var sal in model.SalaryBillItemsList)
            {
                if (sal.ID > 0)
                {
                    var SalaryFormValue = salariesFormTotal?.FirstOrDefault()?.GetType().GetProperty(sal.SalaryBill.ToString()) == null ? 0
                    : salariesFormTotal?.FirstOrDefault()?.GetType().GetProperty(sal.SalaryBill.ToString()).GetValue(salariesFormTotal?.FirstOrDefault(), null);
                    var isSelected = model.AccountingSalaryFormList.Count > 0 ? model.AccountingSalaryFormList.FirstOrDefault(a => a.ID == sal.ID).IsSelected : false;
                    accountingSalaryFormList.Add(new AccountingSalaryFormListItem()
                    {
                        ID = sal.ID,
                        Name = sal.Name,
                        Value = Convert.ToDecimal(SalaryFormValue),
                        AccountingManualId = sal.AccountingManualId,
                        ManualName = sal.AccountName,
                        SalaryForm = sal.SalaryBill,
                        IsSelected = isSelected,
                        PremiumId = sal.PremiumId,
                    });

                }
                else
                {
                    var SalaryFormValue = salarySettlementReportModel.Grid.Select(s => s.PremiumListReport.Where(e => e.PremiumId == sal.PremiumId).Select(e => e.Value).Sum()).Sum();
                    var isSelected = model.AccountingSalaryFormList.Count > 0 ? model.AccountingSalaryFormList.FirstOrDefault(a => a.PremiumId == sal.PremiumId).IsSelected : false;
                    accountingSalaryFormList.Add(new AccountingSalaryFormListItem()
                    {
                        ID = sal.ID,
                        Name = sal.Name,
                        Value = Convert.ToDecimal(SalaryFormValue),
                        AccountingManualId = sal.AccountingManualId,
                        ManualName = sal.AccountName,
                        SalaryForm = sal.SalaryBill,
                        IsSelected = isSelected,
                        PremiumId = sal.PremiumId,
                    });

                }

            }      
            model.AccountingSalaryFormList = accountingSalaryFormList;
            model.SalaryBillItemsList = model.SalaryBillItemsList;
            return model;
        }
        private PartialViewResult Save(GovernmentBillSalaryModel model)
		{
			if (!ModelState.IsValid)
				return PartialView("_Form", model);

 
			if (!HumanResource.GovernmentBillSalary.Save(model))
				return AjaxHumanResourceState("_Form", model);
			
			CallRedirect(true);
			ModelState.Clear();
			return PartialView("_Form", model);
		}      
        // GET: Bill/Edit/5
        public ActionResult Edit(int id)
		{
			var model = HumanResource.GovernmentBillSalary.Find(id);

			if (model == null)
				return HumanResourceState();

			return View(model);
		}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(GovernmentBillSalaryModel model, FormCollection form, string savedModel)
		{
            //***********************************************************
            if (form["build"] != null)
            {
                LoadModel2(model, savedModel);
                if (model.Month != null && model.Year != null)
                {
                    var model2 = HumanResource.GovernmentBillSalary.Prepare(model);
                    model2=GetData(model2);
                    model.AccountingSalaryFormList = model2.AccountingSalaryFormList;
                    model.SalaryBillItemsList = model2.SalaryBillItemsList;
                }
                model.CanChange = true;                
                return PartialView("_Form", model);
            }
            //***********************************************************
            if (!string.IsNullOrWhiteSpace(form["Update"]))
            {
                LoadModel2(model, savedModel);
                return EditDetail(model);
            }
            //***********************************************************
            var deleteBillDetailstId = IntValue(form["deleteBillDetailstId"]);
            // Delete
            if (deleteBillDetailstId > 0)
                return DeleteDetail(model, deleteBillDetailstId);
            //***********************************************************
            LoadModel2(model,savedModel);


			if (!Request.IsAjaxRequest())
				return AjaxNotWorking();

			return AjaxEdit(model, form);
		}
		private PartialViewResult AjaxEdit(GovernmentBillSalaryModel model, FormCollection form)
		{

            
            HumanResource.GovernmentBillSalary.Refresh(model);
         
            //if (!string.IsNullOrWhiteSpace(form["Update"]))
            //    return EditDetail(model);

            if (!string.IsNullOrWhiteSpace(form["save"]))
				return Save(model);

			if (!string.IsNullOrWhiteSpace(form["close"]))
				return Close(model);




			// CallRedirect();
			ModelState.Clear();
			return PartialView("_Form", model);
		}
        private ActionResult EditDetail(GovernmentBillSalaryModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);


            if (!HumanResource.GovernmentBillSalary.EditDetail(model))
                return AjaxHumanResourceState("_Form", model);

            SuccessNote();
            return RedirectToAction(nameof(Edit), new { id = model.BillId });
        }
        public PartialViewResult Delete(GovernmentBillSalaryModel model,long id)
        {
            ModelState.Clear();
            //HumanResource.GovernmentBillSalary.Find(id);
            model.BillId = id;
            if (!HumanResource.GovernmentBillSalary.Delete(model))
                return AjaxHumanResourceState("_Form", model);

            SuccessNote();
            return PartialView("_Form", model);
        }
        public ActionResult DeleteDetail(GovernmentBillSalaryModel model, int id)
        {
            //ModelState.Clear();
            //HumanResource.GovernmentBillSalary.Find(id);
            model.BillDetailId = id;
            if (!HumanResource.GovernmentBillSalary.DeleteDetail(model))
                return AjaxHumanResourceState("_Form", model);

            SuccessNote();

            return RedirectToAction(nameof(Edit), new { id = model.BillId });
        }
        public ActionResult Delete(int id)
		{
			var model = HumanResource.GovernmentBillSalary.Find(id);

			if (model == null)
				return HumanResourceState();

			return View(model);
		}
		// POST: Bill/Delete/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Delete(int id, bool? post)
		{
			ModelState.Clear();
			var model = HumanResource.GovernmentBillSalary.Find(id);

			if (!HumanResource.GovernmentBillSalary.Delete(model))
				return HumanResourceState(model);

			SuccessNote();

			return RedirectToAction(nameof(Index));
		}

		private PartialViewResult Close(GovernmentBillSalaryModel model)
		{
			ModelState.Clear();

			if (!HumanResource.GovernmentBillSalary.Deport(model))
				return AjaxHumanResourceState("_Form", model);

			CallRedirect(true);
			TempData["GoToExternalEntries"] = true;
			return PartialView("_Form", model);
		}
		public ActionResult Deport(long id)
		{
			var model = HumanResource.GovernmentBillSalary.Find(id);

			if (model == null)
				return HumanResourceState();

			model.BillId = id;

			if (!HumanResource.GovernmentBillSalary.Deport(model))
				return RedirectToAction(nameof(Index));

			SuccessNote();
			TempData["GoToExternalEntries"] = true;
			return RedirectToAction(nameof(Index));
		}      	
		private void LoadModel(GovernmentBillSalaryModel model ,string savedModel)
		{
		  
			var loadedModel = LoadSavedModel<GovernmentBillSalaryModel>(savedModel);

			if (loadedModel == null)
				return;


            model.CanDelete = loadedModel.CanDelete;
            model.CanChange = loadedModel.CanChange;
            model.CanSubmit = loadedModel.CanSubmit;
			model.Confirm = loadedModel.Confirm;
			model.BillId = loadedModel.BillId;
			model.Number = loadedModel.Number;
			model.FundBook = loadedModel.FundBook;
			model.CanDeport = loadedModel.CanDeport;
			model.AccountingManualList = loadedModel.AccountingManualList;
			model.Branch = loadedModel.Branch;
			model.Division = loadedModel.Division;
			model.CreditManualForm.Grid = loadedModel.CreditManualForm.Grid;
			model.DebtManualForm.Grid = loadedModel.DebtManualForm.Grid;
            model.AccountingSalaryFormGrid = loadedModel.AccountingSalaryFormGrid;

        }
        private void LoadModel2(GovernmentBillSalaryModel model, string savedModel)
        {

            var loadedModel = LoadSavedModel<GovernmentBillSalaryModel>(savedModel);

            if (loadedModel == null)
                return;


            model.CanDelete = loadedModel.CanDelete;
            model.CanChange = loadedModel.CanChange;
            model.CanSubmit = loadedModel.CanSubmit;
            model.Confirm = loadedModel.Confirm;
            model.BillId = loadedModel.BillId;
            model.Number = loadedModel.Number;
            model.FundBook = loadedModel.FundBook;
            model.CanDeport = loadedModel.CanDeport;
            model.AccountingManualList = loadedModel.AccountingManualList;
            model.Branch = loadedModel.Branch;
            model.Division = loadedModel.Division;
            model.CreditManualForm.Grid = loadedModel.CreditManualForm.Grid;
            model.DebtManualForm.Grid = loadedModel.DebtManualForm.Grid;
            model.AccountingSalaryFormGrid = loadedModel.AccountingSalaryFormGrid;

            model.AccountingSalaryFormList = loadedModel.AccountingSalaryFormList
                       .Select(acc => new AccountingSalaryFormListItem()
                       {
                           ID = acc.ID,
                           Name = acc.Name,
                           IsSelected = (model.AccountingSalaryFormList.Count > 0 && acc.ID > 0) ?
                           model.AccountingSalaryFormList.FirstOrDefault(a => a.ID == acc.ID).IsSelected
                           : model.AccountingSalaryFormList.FirstOrDefault(a => a.PremiumId == acc.PremiumId).IsSelected,//acc.IsSelected,
                           AccountingManualId = acc.AccountingManualId,
                           ManualName = acc.ManualName,
                           SalaryForm = acc.SalaryForm,
                           Value = acc.Value,
                       }).ToList();
        }

        // GET: Bill/Search
        [HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Search(GovernmentBillIndexModel model, string search)
		{
			if (search == null)
			{
				ModelState.Clear();
				return PartialView("_Form", model);
			}

			if (!ModelState.IsValid)
				return PartialView("_Form", model);

			if (!HumanResource.GovernmentBillSalary.Search(model))
				return AjaxHumanResourceState("_Form", model);

			return PartialView("_Form", model);
		}
        public ActionResult GovenrmentReportById(long id)
        {
            var lr = new LocalReport();
            var path = Path.Combine(Server.MapPath("~/Reports"), "GovernmentBill-noAuthoriztion.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

            var model = HumanResource.GovernmentBillSalary.Find(id);

            var datasource = model.EntryGrid.Select(r => new EntryReportView()
            {
                AccountingManualId = r.InfoReport.AccountingManualId,
                Credit = r.Credit,
                Date = model.Date,
                Statement = model.Statement,
                EntryId = 0,
                FatherAccountingLevelId = r.InfoReport.FatherAccountingLevelId,
                FatherName = r.InfoReport.GrandFatherName != null ? r.InfoReport.FatherName : r.InfoReport.SonName,
                FatherNumber = r.InfoReport.GrandFatherName != null ? r.InfoReport.FatherNumber : r.InfoReport.SonNumber,
                GrandFatherAccountingLevelId = r.InfoReport.GrandFatherAccountingLevelId,
                GrandFatherName = r.InfoReport.GrandFatherName ?? r.InfoReport.FatherName,
                GrandFatherNumber = r.InfoReport.GrandFatherNumber ?? r.InfoReport.FatherNumber,
                Number = "",
                SonAccountingLevelId = r.InfoReport.SonAccountingLevelId,
                SonName = r.InfoReport.GrandFatherName != null ? r.InfoReport.SonName : "",
                SonNumber = r.InfoReport.GrandFatherName != null ? r.InfoReport.SonNumber : "",
                //Type = typeof(EntryType).DisplayFieldName(r.InfoReport.Type.ToString()),
                FatherType = r.InfoReport.FatherType == AccountingType.Debt
                            ? 1
                            : 2,
                Debt = r.Debt,
                GrandFatherType = r.InfoReport.GrandFatherType == AccountingType.Debt
                            ? 1
                            : 2,
                Name = r.CostCenterName,
                DocumentNumber = r.DocumentNumber,
                EntryDetailId = r.EntryDetailId,
                IsDeported = r.IsDeported
            });

            var rdc = new ReportDataSource("EntryReport", datasource);

            var reportParameters = new ReportParameterCollection
            {
                new ReportParameter("RegistrationNumber", model.RecordNumber.ToString()),
                new ReportParameter("FundBook", model.FundBook.ToString()),
                new ReportParameter("Date", model.Date),
                new ReportParameter("Number", model.Number.ToString()),
                new ReportParameter("Division", model.Division),
                new ReportParameter("Branch", model.Branch),
                new ReportParameter("Door", "الأول"),//model.AccountingManualList.FirstOrDefault(a => a.AccountingManualId == model.GrandManualId)?.Name),
                new ReportParameter("Clause", model.DebtManualForm.AccountingManualName/*model.DebtManualForm.Grid.FirstOrDefault().ToString()*/),
                new ReportParameter("DistractedTo", model.Receiver),
                new ReportParameter("Statement", model.Statement),//.Contains("\n") ? model.Statement.Ellipsis(250) : model.Statement.Ellipsis(295)),
                new ReportParameter("Value1", model.Value.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham1", model.Value.ToLyd(DecimalPart.Second)),
                new ReportParameter("Value2", model.ExtraValue?.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham2", model.ExtraValue?.ToLyd(DecimalPart.Second)),
                new ReportParameter("ExtraAccount2", model.TaxStampAccount),
                new ReportParameter("Value3", model.TaxStamp?.ToLyd(DecimalPart.First)),
                new ReportParameter("Dirham3", model.TaxStamp?.ToLyd(DecimalPart.Second)),
                new ReportParameter("Tafkeet", new Maths.NumberToWord(model.TotalValue).ConvertToArabic()),
                new ReportParameter("TotalValue", model.TotalValue.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalDirham", model.TotalValue.ToLyd(DecimalPart.Second)),
                new ReportParameter("BondNumber", model.BondNumber + " / " + model.CreditManualForm.AccountingManualName),
                new ReportParameter("TotalAuthorizedAmount", model.TotalAuthorizedAmount.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalAuthorizedAmountDirham", model.TotalAuthorizedAmount.ToLyd(DecimalPart.Second)),
                new ReportParameter("TotalAuthorizationsToDate", model.TotalAuthorizationsToDate.ToLyd(DecimalPart.First)),
                new ReportParameter("TotalAuthorizationsToDateDirham", model.TotalAuthorizationsToDate.ToLyd(DecimalPart.Second)),
                new ReportParameter("BalanceAfter", model.BalanceAfter.ToLyd(DecimalPart.First)),
                new ReportParameter("BalanceAfterDirham", model.BalanceAfter.ToLyd(DecimalPart.Second)),
                new ReportParameter("AuthorizationsRecordPaper", model.AuthorizationsRecordPaper.ToLyd(DecimalPart.First)),
                new ReportParameter("AuthorizationsRecordPaperDirham", model.AuthorizationsRecordPaper.ToLyd(DecimalPart.Second)),
                new ReportParameter("Authorization",""), //model.AuthorizationList.FirstOrDefault(a => a.AuthorizationId == model.AuthorizationId)?.AuthorizationNumber),
                new ReportParameter("ExtraAccount", model.TaxAccount),
            };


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