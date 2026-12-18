using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class CashflowstatementReport : Business, ICashflowstatementReport
    {
        internal CashflowstatementReport(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.EarnsAndLosses && permission;

        public CashflowstatementModel Prepare()
        {
            if (!HavePermission())
                return Null<CashflowstatementModel>(RequestState.NoPermission);

            return new CashflowstatementModel()
            {
                DateFrom = ApplicationUser.BeginOfYear.Year.ToString(),
                DateTo = ApplicationUser.LASTYear.ToString(),
                AccountingLevelCheckList = UnitOfWork.AccountingLevel.GetAll().ToCheckList(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList().ToList()

            };
        }


        public bool AddRow(CashflowstatementModel model)
        {
            model.DetailGrid.Add(new CashflowstatementDetailGridRow());
            return true;
        }

        public bool View(CashflowstatementReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var cashflowstatements = UnitOfWork.CashflowstatementDetails.GetCashflowstatementDetailBy(model.CashflowstatementId).ToList();

            if (cashflowstatements == null)
                return false;

            var grid = new HashSet<CashflowstatementReportGridRow>();
            foreach (var cashflowstatement in cashflowstatements)
            {
                var row = new CashflowstatementReportGridRow()
                {
                    Field1 = cashflowstatement.Rule1 ? CashflowstatementReportExtensions.Calculate(cashflowstatement.Field1
                    , cashflowstatement.CostCenterId1, UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field1,

                    Field2 = cashflowstatement.Rule2 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field2
                    ,Convert.ToInt32( cashflowstatement.Cashflowstatement.CostCenterId), UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field2,
                    Field3 = cashflowstatement.Rule3 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field3
                    , Convert.ToInt32(cashflowstatement.Cashflowstatement.CostCenterId), UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field3,
                    Field4 = cashflowstatement.Rule4 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field4
                    , Convert.ToInt32(cashflowstatement.Cashflowstatement.CostCenterId), UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field4,
                    //Field5 = cashflowstatement.Rule5 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field5
                    //, cashflowstatement.CostCenterId5, UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field5,
                    //Field6 = cashflowstatement.Rule6 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field6
                    //, estimatedBudget.CostCenterId6, UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field6,
                    //Field7 = estimatedBudget.Rule7 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field7
                    //, estimatedBudget.CostCenterId7, UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field7,
                    //Field8 = estimatedBudget.Rule8 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field8
                    //, estimatedBudget.CostCenterId8, UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field8,
                    //Field9 = estimatedBudget.Rule9 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field9
                    //, estimatedBudget.CostCenterId9, UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field9,
                    //Field10 = estimatedBudget.Rule10 ? EstimatedBudgetDetailExtensions.Calculate(cashflowstatement.Field10
                    //, estimatedBudget.CostCenterId10, UnitOfWork, Settings.SingleAnalyticalLevel) : cashflowstatement.Field10,

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        //public bool View(CashflowstatementReportModel model)
        //{
        //    if (!HavePermission())
        //        return Fail(RequestState.NoPermission);

        //    if (!ModelState.IsValid(model))
        //        return false;

        //    if (Settings.Expenses < 1 || Settings.Revenues < 1)
        //        return false;

        //    var manualExpenses = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(Settings.Expenses).OrderBy(e => e.Number));
        //    var manualRevenues = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(Settings.Revenues).OrderBy(e => e.Number));
        //    var grid = new List<CashflowstatementGridRow>();

        //    var max = manualExpenses.Count > manualRevenues.Count ? manualExpenses.Count : manualRevenues.Count;

        //    foreach (var item in manualExpenses)
        //    {
        //        var row = new CashflowstatementGridRow();

        //        row.ExpenseNumber = item.Number;
        //        row.ExpenseName = item.Name;
        //        row.DebtBalanceExpense = item.GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
        //        row.CreditBalanceExpense = item.GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
        //        row.LevelId = item.AccountingLevelId;
        //        grid.Add(row);
        //    }

        //    foreach (var item in manualRevenues)
        //    {
        //        var row = new CashflowstatementGridRow();

        //        row.RevenueNumber = item.Number;
        //        row.RevenueName = item.Name;
        //        row.DebtBalanceRevenues = item.GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
        //        row.CreditBalanceRevenues = item.GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
        //        row.LevelId = item.AccountingLevelId;
        //        grid.Add(row);
        //    }
        //    model.CashflowstatementGrid = grid;

        //    return true;
        //}

        public bool Save(CashflowstatementModel model) => model.CashflowstatementId > 0
            ? Edit(model)
            : Create(model);


        private bool CreateDetail(CashflowstatementModel model, Cashflowstatement cashflowstatement)
        {
            foreach (var row in model.GetBudgetDetails)
            {
                cashflowstatement.CashflowstatementDetails.Add(new Domain.CashflowstatementDetail()
                {
                    Field1 = row.Field1,
                    Field2 = row.Field2,
                    Field3 = row.Field3,
                    Field4 = row.Field4,
                    Field5 = row.Field5,
                    Field6 = row.Field6,
                    Field7 = row.Field7,
                    Field8 = row.Field8,
                    Field9 = row.Field9,
                    Field10 = row.Field10,
                    Rule1 = row.IsRule1,
                    Rule2 = row.IsRule2,
                    Rule3 = row.IsRule3,
                    Rule4 = row.IsRule4,
                    Rule5 = row.IsRule5,
                    Rule6 = row.IsRule6,
                    Rule7 = row.IsRule7,
                    Rule8 = row.IsRule8,
                    Rule9 = row.IsRule9,
                    Rule10 = row.IsRule10
                    //,
                    //CostCenterId1 = row.CostCenterId1,
                    //CostCenterId2 = row.CostCenterId2,
                    //CostCenterId3 = row.CostCenterId3,
                    //CostCenterId4 = row.CostCenterId4,
                    //CostCenterId5 = row.CostCenterId5,
                    //CostCenterId6 = row.CostCenterId6,
                    //CostCenterId7 = row.CostCenterId7,
                    //CostCenterId8 = row.CostCenterId8,
                    //CostCenterId9 = row.CostCenterId9,
                    //CostCenterId10 = row.CostCenterId10,
                });
            }

            return true;
        }

        private void UpdateGrid(CashflowstatementModel model, Cashflowstatement cashflowstatement, IUnitOfWork unitOfWork, bool calculate = false)

           => model.DetailGrid = cashflowstatement.CashflowstatementDetails.ToDetailGrid(unitOfWork, calculate, Settings.SingleAnalyticalLevel);

        private bool Create(CashflowstatementModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.EstimatedBudget_Create))
                return Fail(RequestState.NoPermission);

            var cashflowstatement = new Cashflowstatement(model.Titles, model.DateTo.ToString(), model.DateFrom.ToString(), (decimal)model.CostCenterId);

            if (!CreateDetail(model, cashflowstatement))
                return false;

            UpdateGrid(model, cashflowstatement, UnitOfWork);

            UnitOfWork.Cashflowstatements.Add(cashflowstatement);

            UnitOfWork.Complete(n => n.Cashflowstatement_Create);
            //return SuccessCreate();

            //UpdateGrid(model, cashflowstatement, UnitOfWork);

            model.CashflowstatementId = cashflowstatement.Cashflowstatementid;
            //model.DetailGrid = cashflowstatement.CashflowstatementDetails;
            //model.DetailGrid. = cashflowstatement.Cashflowstatementid;


            return SuccessCreate();
        }
        private bool Edit(CashflowstatementModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.EstimatedBudget_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var estimatedBudget = UnitOfWork.Cashflowstatements.Find(model.CashflowstatementId);

            if (estimatedBudget == null)
                return Fail(RequestState.NotFound);

            estimatedBudget.Modify(model.Titles, model.DateTo.ToString(), model.DateFrom.ToString());

            var isDone = model.DetailGrid.FirstOrDefault().CashflowstatementDetailId > 0 /////////////////////////////
                ? EditDetail(model, estimatedBudget)
                : CreateDetail(model, estimatedBudget);

            if (!isDone)
                return false;

            UnitOfWork.Complete(n => n.EstimatedBudget_Edit);
            UpdateGrid(model, estimatedBudget, UnitOfWork, true);

            return SuccessEdit();
        }
        public CashflowstatementModel Find(long id)
        {
            if (!HavePermission())
                return Null<CashflowstatementModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<CashflowstatementModel>(RequestState.BadRequest);

            var cashflowstatements = UnitOfWork.Cashflowstatements.Find(id);

            if (cashflowstatements == null)
                return Null<CashflowstatementModel>(RequestState.NotFound);

            return new CashflowstatementModel()
            {
                CanSubmit = ApplicationUser.Permissions.Cashflowstatement_Edit,
                DateFrom = cashflowstatements.DateFrom.ToString(),
                Titles = cashflowstatements.Title,
                CashflowstatementId = cashflowstatements.Cashflowstatementid,
                DetailGrid = cashflowstatements.CashflowstatementDetails.ToDetailGrid(UnitOfWork, true, Settings.SingleAnalyticalLevel),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList().ToList(),
                CashflowstatementReportModel = new CashflowstatementReportModel()
                {
                    Title = cashflowstatements.Title,
                    CashflowstatementId = (int)id
                }
            };
        }

        private bool EditDetail(CashflowstatementModel model, Cashflowstatement cashflowstatement)
        {
            foreach (var row in model.GetBudgetDetails)
            {
                var detail = cashflowstatement.CashflowstatementDetails
                    .FirstOrDefault(d => d.CashflowstatementDetailId == row.CashflowstatementDetailId);

                if (detail == null)
                {
                    cashflowstatement.CashflowstatementDetails.Add(new Domain.CashflowstatementDetail()
                    {
                        Field1 = row.Field1,
                        Field2 = row.Field2,
                        Field3 = row.Field3,
                        Field4 = row.Field4,
                        Field5 = row.Field5,
                        Field6 = row.Field6,
                        Field7 = row.Field7,
                        Field8 = row.Field8,
                        Field9 = row.Field9,
                        Field10 = row.Field10,
                        Rule1 = row.IsRule1,
                        Rule2 = row.IsRule2,
                        Rule3 = row.IsRule3,
                        Rule4 = row.IsRule4,
                        Rule5 = row.IsRule5,
                        Rule6 = row.IsRule6,
                        Rule7 = row.IsRule7,
                        Rule8 = row.IsRule8,
                        Rule9 = row.IsRule9,
                        Rule10 = row.IsRule10,
                        CostCenterId1 = row.CostCenterId,
                        //CostCenterId2 = row.CostCenterId2,
                        //CostCenterId3 = row.CostCenterId3,
                        //CostCenterId4 = row.CostCenterId4,
                        //CostCenterId5 = row.CostCenterId5,
                        //CostCenterId6 = row.CostCenterId6,
                        //CostCenterId7 = row.CostCenterId7,
                        //CostCenterId8 = row.CostCenterId8,
                        //CostCenterId9 = row.CostCenterId9,
                        //CostCenterId10 = row.CostCenterId10,
                    });
                    continue;
                }

                detail.Field1 = row.Field1;
                detail.Field2 = row.Field2;
                detail.Field3 = row.Field3;
                detail.Field4 = row.Field4;
                detail.Field5 = row.Field5;
                detail.Field6 = row.Field6;
                detail.Field7 = row.Field7;
                detail.Field8 = row.Field8;
                detail.Field9 = row.Field9;
                detail.Field10 = row.Field10;
                detail.Rule1 = row.IsRule1;
                detail.Rule2 = row.IsRule2;
                detail.Rule3 = row.IsRule3;
                detail.Rule4 = row.IsRule4;
                detail.Rule6 = row.IsRule6;
                detail.Rule5 = row.IsRule5;
                detail.Rule7 = row.IsRule7;
                detail.Rule8 = row.IsRule8;
                detail.Rule9 = row.IsRule9;
                detail.Rule10 = row.IsRule10;
                detail.CostCenterId1 = row.CostCenterId;
                //detail.CostCenterId2 = row.CostCenterId2;
                //detail.CostCenterId3 = row.CostCenterId3;
                //detail.CostCenterId4 = row.CostCenterId4;
                //detail.CostCenterId5 = row.CostCenterId5;
                //detail.CostCenterId6 = row.CostCenterId6;
                //detail.CostCenterId7 = row.CostCenterId7;
                //detail.CostCenterId8 = row.CostCenterId8;
                //detail.CostCenterId9 = row.CostCenterId9;
                //detail.CostCenterId10 = row.CostCenterId10;
            }

            return true;
        }

    }
}