using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class EstimatedBudgetBusiness : Business, IEstimatedBudgetBusiness
    {
        internal EstimatedBudgetBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.EstimatedBudget && permission;

        public EstimatedBudgetIndexModel Index()
        {
            if (!HavePermission())
                return Null<EstimatedBudgetIndexModel>(RequestState.NoPermission);

            return new EstimatedBudgetIndexModel()
            {
                Grid = UnitOfWork.EstimatedBudgets.GetAll().ToGrid(),
                CanCreate = ApplicationUser.Permissions.EstimatedBudget_Create,
                CanEdit = ApplicationUser.Permissions.EstimatedBudget_Edit,
                CanDelete = ApplicationUser.Permissions.EstimatedBudget_Delete,
            };
        }

        public EstimatedBudgetFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.EstimatedBudget_Create))
                return Null<EstimatedBudgetFormModel>(RequestState.NoPermission);

            return new EstimatedBudgetFormModel()
            {
                Date = DateTime.Now.FormatToString(),
                CanSubmit = true,
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList().ToList()
            };
        }

        public EstimatedBudgetFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<EstimatedBudgetFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<EstimatedBudgetFormModel>(RequestState.BadRequest);

            var estimatedBudgets = UnitOfWork.EstimatedBudgets.Find(id);

            if (estimatedBudgets == null)
                return Null<EstimatedBudgetFormModel>(RequestState.NotFound);

            return new EstimatedBudgetFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.EstimatedBudget_Edit,
                Date = estimatedBudgets.Date.FormatToString(),
                Title = estimatedBudgets.Title,
                EstimatedBudgetId = estimatedBudgets.EstimatedBudgetId,
                DetailGrid = estimatedBudgets.EstimatedBudgetDetails.ToDetailGrid(UnitOfWork, true, Settings.SingleAnalyticalLevel),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList().ToList(),
                EstimatedBudgetReportModel = new EstimatedBudgetReportModel()
                {
                    Title = estimatedBudgets.Title,
                    EstimatedBudgetId = (int)id
                }
            };
        }

        public void Refresh(EstimatedBudgetFormModel model)
        {

        }

        public bool Save(EstimatedBudgetFormModel model) => model.EstimatedBudgetId > 0
            ? Edit(model)
            : Create(model);

        public bool AddRow(EstimatedBudgetFormModel model)
        {
            model.DetailGrid.Add(new EstimatedBudgetDetailGridRow());
            return true;
        }

        public bool RemoveRow(EstimatedBudgetFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.EstimatedBudget_Edit))
                return Fail(RequestState.NoPermission);

            if (model.EstimatedBudgetDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var estimatedBudget = UnitOfWork.EstimatedBudgets.Find(model.EstimatedBudgetId);

            if (estimatedBudget == null)
                return Fail(RequestState.NotFound);

            var detail = estimatedBudget.EstimatedBudgetDetails
                .FirstOrDefault(d => d.EstimatedBudgetDetailId == model.DetailGrid.FirstOrDefault().EstimatedBudgetDetailId);////////////////////

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.EstimatedBudgetDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.EstimatedBudget_Edit))
                return Fail(UnitOfWork.Message);

            UpdateGrid(model, estimatedBudget, UnitOfWork);

            return SuccessDelete();
        }

        private bool Create(EstimatedBudgetFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.EstimatedBudget_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (LimitExceeded(UnitOfWork.EstimatedBudgets))
                return false;

            var estimatedBudget = new EstimatedBudget(model.Title, model.Date.ToDateTime());

            if (!CreateDetail(model, estimatedBudget))
                return false;

            UnitOfWork.EstimatedBudgets.Add(estimatedBudget);

            UnitOfWork.Complete(n => n.EstimatedBudget_Create);
            UpdateGrid(model, estimatedBudget, UnitOfWork);

            model.EstimatedBudgetId = estimatedBudget.EstimatedBudgetId;

            return SuccessCreate();
        }
        private bool Edit(EstimatedBudgetFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.EstimatedBudget_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var estimatedBudget = UnitOfWork.EstimatedBudgets.Find(model.EstimatedBudgetId);

            if (estimatedBudget == null)
                return Fail(RequestState.NotFound);

            estimatedBudget.Modify(model.Title, model.Date.ToDateTime());

            var isDone = model.DetailGrid.FirstOrDefault().EstimatedBudgetDetailId > 0 /////////////////////////////
                ? EditDetail(model, estimatedBudget)
                : CreateDetail(model, estimatedBudget);

            if (!isDone)
                return false;

            UnitOfWork.Complete(n => n.EstimatedBudget_Edit);
            UpdateGrid(model, estimatedBudget, UnitOfWork, true);

            return SuccessEdit();
        }

        private bool CreateDetail(EstimatedBudgetFormModel model, EstimatedBudget estimatedBudget)
        {
            foreach (var row in model.GetBudgetDetails)
            {
                estimatedBudget.EstimatedBudgetDetails.Add(new Domain.EstimatedBudgetDetail()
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
                    CostCenterId1 = row.CostCenterId1,
                    CostCenterId2 = row.CostCenterId2,
                    CostCenterId3 = row.CostCenterId3,
                    CostCenterId4 = row.CostCenterId4,
                    CostCenterId5 = row.CostCenterId5,
                    CostCenterId6 = row.CostCenterId6,
                    CostCenterId7 = row.CostCenterId7,
                    CostCenterId8 = row.CostCenterId8,
                    CostCenterId9 = row.CostCenterId9,
                    CostCenterId10 = row.CostCenterId10,
                });
            }

            return true;
        }

        private bool EditDetail(EstimatedBudgetFormModel model, EstimatedBudget estimatedBudget)
        {
            foreach (var row in model.GetBudgetDetails)
            {
                var detail = estimatedBudget.EstimatedBudgetDetails
                    .FirstOrDefault(d => d.EstimatedBudgetDetailId == row.EstimatedBudgetDetailId);

                if (detail == null)
                {
                    estimatedBudget.EstimatedBudgetDetails.Add(new Domain.EstimatedBudgetDetail()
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
                        CostCenterId1 = row.CostCenterId1,
                        CostCenterId2 = row.CostCenterId2,
                        CostCenterId3 = row.CostCenterId3,
                        CostCenterId4 = row.CostCenterId4,
                        CostCenterId5 = row.CostCenterId5,
                        CostCenterId6 = row.CostCenterId6,
                        CostCenterId7 = row.CostCenterId7,
                        CostCenterId8 = row.CostCenterId8,
                        CostCenterId9 = row.CostCenterId9,
                        CostCenterId10 = row.CostCenterId10,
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
                detail.CostCenterId1 = row.CostCenterId1;
                detail.CostCenterId2 = row.CostCenterId2;
                detail.CostCenterId3 = row.CostCenterId3;
                detail.CostCenterId4 = row.CostCenterId4;
                detail.CostCenterId5 = row.CostCenterId5;
                detail.CostCenterId6 = row.CostCenterId6;
                detail.CostCenterId7 = row.CostCenterId7;
                detail.CostCenterId8 = row.CostCenterId8;
                detail.CostCenterId9 = row.CostCenterId9;
                detail.CostCenterId10 = row.CostCenterId10;
            }

            return true;
        }

        public bool Delete(EstimatedBudgetFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.EstimatedBudget_Delete))
                return Fail(RequestState.NoPermission);

            if (model.EstimatedBudgetId <= 0)
                return Fail(RequestState.BadRequest);

            var estimatedBudget = UnitOfWork.EstimatedBudgets.Find(model.EstimatedBudgetId);

            if (estimatedBudget == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.EstimatedBudgets.Remove(estimatedBudget);

            return UnitOfWork.TryComplete(n => n.EstimatedBudget_Delete)
                ? SuccessDelete()
                : Fail(UnitOfWork.Message);
        }

        public bool View(EstimatedBudgetReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var estimatedBudgets = UnitOfWork.EstimatedBudgetDetails.GetEstimatedBudgetDetailBy(model.EstimatedBudgetId).ToList();

            if (estimatedBudgets == null)
                return false;

            var grid = new HashSet<EstimatedBudgetReportGridRow>();
            foreach (var estimatedBudget in estimatedBudgets)
            {
                var row = new EstimatedBudgetReportGridRow()
                {
                    Field1 = estimatedBudget.Rule1 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field1
                    , estimatedBudget.CostCenterId1, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field1,

                    Field2 = estimatedBudget.Rule2 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field2
                    , estimatedBudget.CostCenterId2, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field2,
                    Field3 = estimatedBudget.Rule3 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field3
                    , estimatedBudget.CostCenterId3, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field3,
                    Field4 = estimatedBudget.Rule4 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field4
                    , estimatedBudget.CostCenterId4, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field4,
                    Field5 = estimatedBudget.Rule5 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field5
                    , estimatedBudget.CostCenterId5, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field5,
                    Field6 = estimatedBudget.Rule6 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field6
                    , estimatedBudget.CostCenterId6, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field6,
                    Field7 = estimatedBudget.Rule7 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field7
                    , estimatedBudget.CostCenterId7, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field7,
                    Field8 = estimatedBudget.Rule8 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field8
                    , estimatedBudget.CostCenterId8, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field8,
                    Field9 = estimatedBudget.Rule9 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field9
                    , estimatedBudget.CostCenterId9, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field9,
                    Field10 = estimatedBudget.Rule10 ? EstimatedBudgetDetailExtensions.Calculate(estimatedBudget.Field10
                    , estimatedBudget.CostCenterId10, UnitOfWork, Settings.SingleAnalyticalLevel) : estimatedBudget.Field10,

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        private void UpdateGrid(EstimatedBudgetFormModel model, EstimatedBudget estimatedBudget, IUnitOfWork unitOfWork, bool calculate = false)
            => model.DetailGrid = estimatedBudget.EstimatedBudgetDetails.ToDetailGrid(unitOfWork, calculate, Settings.SingleAnalyticalLevel);
    }
}