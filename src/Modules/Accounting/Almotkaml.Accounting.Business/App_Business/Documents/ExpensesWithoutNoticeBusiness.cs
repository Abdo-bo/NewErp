using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class ExpensesWithoutNoticeBusiness : Business, IExpensesWithoutNoticeBusiness
    {
        internal ExpensesWithoutNoticeBusiness(Accounting accounting) : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.BankReconciliation && permission;

        public BankReconciliationIndexModel Index() => Index(0);

        public BankReconciliationIndexModel Index(int bankAccountId)
        {
            if (!HavePermission())
                return Null<BankReconciliationIndexModel>(RequestState.NoPermission);

            var bankReconciliations = bankAccountId > 0
                ? UnitOfWork.BankReconciliations.GetByBankAccountId(bankAccountId)
                : UnitOfWork.BankReconciliations.GetWithAccounts();

            return new BankReconciliationIndexModel()
            {
                AccountingManualList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanCreate = ApplicationUser.Permissions.BankReconciliation_Create,
                CanEdit = ApplicationUser.Permissions.BankReconciliation_Edit,
                CanDelete = ApplicationUser.Permissions.BankReconciliation_Delete,
                Grid = bankReconciliations.ToGrid()
            };
        }

        public BankReconciliationFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.BankReconciliation_Create))
                return Null<BankReconciliationFormModel>(RequestState.NoPermission);

            return new BankReconciliationFormModel()
            {
                AccountingManualList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanSave = true,
                DateFrom = ApplicationUser.BeginOfYear.FormatToString(),
                DateTo = ApplicationUser.NowDate.FormatToString()
            };
        }

        public BankReconciliationFormModel Find(int bankReconciliationId)
        {
            if (!HavePermission())
                return Null<BankReconciliationFormModel>(RequestState.NoPermission);

            if(bankReconciliationId <= 0)
                return Null<BankReconciliationFormModel>(RequestState.BadRequest);

            var bankReconciliation = UnitOfWork.BankReconciliations.GetWithDetails(bankReconciliationId);

            if(bankReconciliation == null)
                return Null<BankReconciliationFormModel>(RequestState.NotFound);

            return new BankReconciliationFormModel()
            {
                BankReconciliationId = bankReconciliationId,
                AccountingManualList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                DateFrom = bankReconciliation.DateFrom.FormatToString(),
                DateTo = bankReconciliation.DateTo.FormatToString(),
                FirstBalance = bankReconciliation.FirstDurationBalance,
                LastBalance = bankReconciliation.LastDurationBalance,
                BankAccountId = bankReconciliation.BankAccountId,
                DetailGrid = bankReconciliation.BankReconciliationDetails.ToGrid(),
                CanSave = ApplicationUser.Permissions.BankReconciliation_Edit,
            };
        }

        public BankReconciliationFormModel Report(int bankReconciliationId)
        {
            if (!HavePermission())
                return Null<BankReconciliationFormModel>(RequestState.NoPermission);

            if (bankReconciliationId <= 0)
                return Null<BankReconciliationFormModel>(RequestState.BadRequest);

            var bankReconciliation = UnitOfWork.BankReconciliations.GetWithDetails(bankReconciliationId);

            if (bankReconciliation == null)
                return Null<BankReconciliationFormModel>(RequestState.NotFound);

            var model = new BankReconciliationFormModel()
            {
                BankReconciliationId = bankReconciliationId,
                AccountingManualList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                DateFrom = bankReconciliation.DateFrom.FormatToString(),
                DateTo = bankReconciliation.DateTo.FormatToString(),
                FirstBalance = bankReconciliation.FirstDurationBalance,
                LastBalance = bankReconciliation.LastDurationBalance,
                BankAccountId = bankReconciliation.BankAccountId,
                DetailGrid = bankReconciliation.BankReconciliationDetails.ToGrid(),
                CanSave = ApplicationUser.Permissions.BankReconciliation_Edit,
            };

            Reconcil(model);

            var reconcilables = UnitOfWork.BankReconciliations
                .GetReconcilables(model.BankAccountId, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .AsIList();

            model.ReportForm = new BankReconciliationReportForm()
            {
                SystemGrid = reconcilables.ToReportGrid(),

                BankGrid = model.DetailGrid.Select(d => new BankReconciliationReportGridRow()
                {
                    Value = d.Value,
                    BondNumber = d.BondNumber?.ToString(),
                }).AsIList(),

                DepositsWithoutNotifyGrid = model.BankComparisonGrid
                    .Where(d => d.Value < 0)
                    .ToReportGrid(),

                ExcludedBondsGrid = reconcilables
                    .Where(d => d.IsReconciled == false && d.VirtualValue > 0)
                    .ToReportGrid(),

                ExcludedDepositsGrid = reconcilables
                    .Where(d => d.IsReconciled == false && d.VirtualValue < 0)
                    .ToReportGrid(),

                ExpensesWithoutNotifyGrid = model.BankComparisonGrid
                    .Where(d => d.Value < 0)
                    .ToReportGrid(),
            };

            return model;
        }

        public bool Save(BankReconciliationFormModel model) => model.BankReconciliationId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(BankReconciliationFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BankReconciliation_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var bankReconciliation = BankReconciliation.New()
                .WithBankAccountId(model.BankAccountId)
                .WithFirstDurationBalance(model.FirstBalance)
                .WithLastDurationBalance(model.LastBalance)
                .FromDate(model.DateFrom.ToDateTime())
                .ToDate(model.DateTo.ToDateTime())
                .Build();

            foreach (var row in model.DetailGrid)
                bankReconciliation.BankReconciliationDetails
                    .Add(BankReconciliationDetail.New(bankReconciliation, row.BondNumber, row.Value));

            UnitOfWork.BankReconciliations.Add(bankReconciliation);

            UnitOfWork.Complete(n => n.BankReconciliation_Create);

            Reconcil(model);

            ReloadGrid(bankReconciliation, model);

            if (ModelState.ModelIsValid)
            {
                UnitOfWork.Complete(null);
                return Success(Messages.ReconciliationDone);
            }

            return false;
        }

        private bool Edit(BankReconciliationFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BankReconciliation_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var bankReconciliation = UnitOfWork.BankReconciliations.GetWithDetails(model.BankReconciliationId);

            if (bankReconciliation == null)
                return Fail(RequestState.NotFound);

            bankReconciliation.Modify()
                .FirstDurationBalance(model.FirstBalance)
                .LastDurationBalance(model.LastBalance)
                .FromDate(model.DateFrom.ToDateTime())
                .ToDate(model.DateTo.ToDateTime())
                .Confirm();

            foreach (var row in model.DetailGrid)
            {
                if (row.BankReconciliationDetailId == 0)
                {
                    bankReconciliation.BankReconciliationDetails
                        .Add(BankReconciliationDetail.New(bankReconciliation, row.BondNumber, row.Value));
                    continue;
                }

                var detail = bankReconciliation.BankReconciliationDetails.FirstOrDefault(
                    r => r.BankReconciliationDetailId == row.BankReconciliationDetailId);

                if (!detail?.IsCanceled ?? false)
                    detail?.Modify(row.BondNumber, row.Value);
            }

            UnitOfWork.Complete(n => n.BankReconciliation_Edit);

            ReloadGrid(bankReconciliation, model);

            Reconcil(model);

            ReloadGrid(bankReconciliation, model);

            if (ModelState.ModelIsValid && !model.SystemComparisonGrid.Any() && !model.BankComparisonGrid.Any())
            {
                UnitOfWork.Complete(null);
                return Success(Messages.ReconciliationDone);
            }

            return false;
        }

        private void Reconcil(BankReconciliationFormModel model)
        {
            model.SystemComparisonGrid = new List<ReconciliationSystemComparisonGridRow>();
            model.BankComparisonGrid = new List<ReconciliationBankComparisonGridRow>();
            var ignoredList = new List<IReconcilable>();

            foreach (var row in model.DetailGrid.Where(r => !r.IsCanceled))
            {
                if (row.BondNumber == null)
                {
                    var nullBonds = UnitOfWork.BankReconciliations
                        .GetBondsByValue(model.BankAccountId, row.Value, model.DateTo.ToDateTime())
                        .Except(ignoredList)
                        .AsIList();

                    var firstOrDefault = nullBonds.FirstOrDefault();

                    if (firstOrDefault != null && firstOrDefault.IsReconciled)
                    {
                        // there is a record with unknown bondNumber with the same value
                        // dont add it to the comparison grid because its reconciliated
                        nullBonds.Remove(firstOrDefault);
                        ignoredList.Add(firstOrDefault);
                        continue;
                    }

                    model.SystemComparisonGrid.AddRange(nullBonds.ToGrid());
                    AddToBankComparisonGrid(model.BankComparisonGrid, row);
                    continue;
                }

                var reconcilables = UnitOfWork.BankReconciliations
                    .GetByBondNumber(model.BankAccountId, row.BondNumber, model.DateTo.ToDateTime())
                    .AsIList();

                if (!reconcilables.Any())
                {
                    var nullBonds = UnitOfWork.BankReconciliations
                       .GetBondsByValue(model.BankAccountId, row.Value, model.DateTo.ToDateTime());

                    model.SystemComparisonGrid.AddRange(nullBonds.ToGrid());
                    AddToBankComparisonGrid(model.BankComparisonGrid, row);
                    continue;
                }

                var count = reconcilables.Count(r => r.VirtualValue == row.Value);

                if (count == 0)
                {
                    model.SystemComparisonGrid.AddRange(reconcilables.ToGrid());
                    AddToBankComparisonGrid(model.BankComparisonGrid, row);
                    continue;
                }

                // more than one bondNumber with the same value and no similar duplication in the model
                if (count > 1 && model.DetailGrid.Count(c => c.Value == row.Value && c.BondNumber == row.BondNumber) != count)
                {
                    model.SystemComparisonGrid.AddRange(reconcilables.ToGrid());
                    AddToBankComparisonGrid(model.BankComparisonGrid, row);
                    continue;
                }

                // more than one bondNumber with the same value , with similar duplication in the model
                if (count > 1)
                {
                    foreach (var source in reconcilables.Where(r => r.VirtualValue == row.Value))
                        source.UpdateReconciled(true);
                    continue;
                }

                var reconcilable = reconcilables.First();

                reconcilable.UpdateReconciled(true);
            }
        }

        public bool Recheck(BankReconciliationFormModel model)
        {
            if (!model.BankComparisonGrid.Any() && !model.SystemComparisonGrid.Any())
                return Fail(Messages.NoItemsInComparisonGrid);

            var bankRows = model.BankComparisonGrid.Where(r => r.IsSelected).AsIList();

            var count = bankRows.Count;

            if (count == 0)
                return Fail(Messages.ShouldSelect2Items);

            if(count > 2)
                return Fail(Messages.CannotSelectMoreThan2ReconciliationItems);

            if (count == 2)
            {
                var firstItem = bankRows.First();
                var secondItem = bankRows.First(r => r != firstItem);

                if (firstItem.Value + secondItem.Value != 0)
                    return Fail(Messages.SelectedItemsHaveNoSimilarValues);

                var first = UnitOfWork.BankReconciliationDetails.Find(firstItem.BankReconciliationDetailId);
                var second = UnitOfWork.BankReconciliationDetails.Find(secondItem.BankReconciliationDetailId);

                if (first == null || second == null || first == second)
                    return Fail(RequestState.NotFound);

                if(first.BondNumber != null && UnitOfWork.BankReconciliations.BondNumberExisted(first.BondNumber.ToString()))
                    return Fail(string.Format(Messages.SelectedItemHaveExistedBondNumber, first.BondNumber));

                if (second.BondNumber != null && UnitOfWork.BankReconciliations.BondNumberExisted(second.BondNumber.ToString()))
                    return Fail(string.Format(Messages.SelectedItemHaveExistedBondNumber, second.BondNumber));

                if (first.IsCanceled || second.IsCanceled)
                    return Fail(Messages.OneOfItemsAlreadyCanceled);

                if (first.Value + second.Value != 0)
                    return Fail(Messages.SelectedItemsHaveNoSimilarValues);

                first.Cancel(second);

                model.BankComparisonGrid.Remove(firstItem);
                model.BankComparisonGrid.Remove(secondItem);
            }

            if (count == 1)
            {
                var bankItem = bankRows.First();
                var systemItems = model.SystemComparisonGrid
                    .Where(r => r.IsSelected)
                    .AsIList();

                if (systemItems.Count == 0)
                    return Fail(Messages.ShouldSelect2Items);

                if(systemItems.Count > 1)
                    return Fail(Messages.CannotSelectMoreThan2ReconciliationItems);

                var systemItem = systemItems.First();

                if (!string.IsNullOrWhiteSpace(systemItem.BondNumber))
                    return Fail(Messages.CannotSelectItemWithValidBondNumber);

                if (bankItem.Value != systemItem.Value)
                    return Fail(Messages.SelectedItemsHaveNoSimilarValues);

                var first = UnitOfWork.BankReconciliationDetails.Find(bankItem.BankReconciliationDetailId);

                if(first == null)
                    return Fail(RequestState.NotFound);

                if (first.IsCanceled)
                    return Fail(Messages.OneOfItemsAlreadyCanceled);

                var seconds = UnitOfWork.BankReconciliations
                    .GetBondsByValue(model.BankAccountId, systemItem.Value, model.DateTo.ToDateTime())
                    .Where(r => r.Id == systemItem.Id && r.Type == systemItem.Type)
                    .AsIList();

                if(!seconds.Any())
                    return Fail(RequestState.NotFound);

                if (seconds.Count > 1)
                    throw new Exception("cannot have more than 2 items with the same Id with the same Table !!!");

                var second = seconds.First();

                if (second == null)
                    return Fail(RequestState.NotFound);

                if (first.Value != second.Value)
                    return Fail(Messages.SelectedItemsHaveNoSimilarValues);

                // same value and both have no Ids , correct ...
                if (first.BondNumber == null)
                {
                    second.UpdateReconciled(true);
                }
                else
                {
                    second.UpdateReconciled(true);
                    second.UpdateBondNumber(first.BondNumber.ToString());
                }

                model.BankComparisonGrid.Remove(bankItem);
                model.SystemComparisonGrid.Remove(systemItem);
            }

            UnitOfWork.Complete(null);
            return Success(Messages.MatchingIsDone);
        }

        public bool Restore(BankReconciliationFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BankReconciliation_Edit))
                return Fail(RequestState.NoPermission);

            var count = model.DetailGrid.Count(r => r.IsSelected);

            if (count == 0)
                return Fail(Messages.ShouldSelect2Items);

            if(count != 2)
                return Fail(Messages.CannotRestoreMoreThan2Items);

            var bankReconciliation = UnitOfWork.BankReconciliations.GetWithDetails(model.BankReconciliationId);

            if (bankReconciliation == null)
                return Fail(RequestState.NotFound);

            var firstItem = model.DetailGrid.First(r => r.IsSelected);
            var secondItem = model.DetailGrid.First(r => r.IsSelected && r != firstItem);

            var first =
                bankReconciliation.BankReconciliationDetails.FirstOrDefault(
                    d => d.BankReconciliationDetailId == firstItem.BankReconciliationDetailId);

            var second =
                bankReconciliation.BankReconciliationDetails.FirstOrDefault(
                    d => d.BankReconciliationDetailId == secondItem.BankReconciliationDetailId);

            if(first == null || second == null)
                return Fail(RequestState.NotFound);

            if(!first.IsCanceled || !second.IsCanceled)
                return Fail(Messages.OneOfItemsAlreadyRestored);

            if (first.Value + second.Value != 0)
                return Fail(Messages.SelectedItemsHaveNoSimilarValues);

            first.UnCancel(second);

            UnitOfWork.Complete(null);
            return Success(Messages.SuccessRestoreReconciliationItems);
        }

        public bool DeleteDetail(int bankReconciliationDetailId)
        {
            if (!HavePermission(ApplicationUser.Permissions.BankReconciliation_Edit))
                return Fail(RequestState.NoPermission);

            if (bankReconciliationDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var detail = UnitOfWork.BankReconciliationDetails.Find(bankReconciliationDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            if(detail.IsCanceled)
                return Fail(Messages.CannotDeleteCanceledRow);

            UnitOfWork.BankReconciliationDetails.Remove(detail);

            return UnitOfWork.TryComplete(n => n.BankReconciliation_Edit)
                ? SuccessDelete()
                : Fail(UnitOfWork.Message);
        }

        public bool Delete(int bankReconciliationId)
        {
            if (!HavePermission(ApplicationUser.Permissions.BankReconciliation_Delete))
                return Fail(RequestState.NoPermission);

            if (bankReconciliationId <= 0)
                return Fail(RequestState.BadRequest);

            var bankReconciliation = UnitOfWork.BankReconciliations.Find(bankReconciliationId);

            if (bankReconciliation == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.BankReconciliations.Remove(bankReconciliation);

            return UnitOfWork.TryComplete(n => n.BankReconciliation_Delete)
                ? SuccessDelete()
                : Fail(UnitOfWork.Message);
        }

        private void ReloadGrid(BankReconciliation bankReconciliation, BankReconciliationFormModel model)
        {
            model.BankReconciliationId = bankReconciliation.BankReconciliationId;

            model.DetailGrid = bankReconciliation.BankReconciliationDetails.ToGrid();
        }

        private void AddToBankComparisonGrid(ICollection<ReconciliationBankComparisonGridRow> grid, BankReconciliationDetailGridRow row)
        {
            var detail = UnitOfWork.BankReconciliationDetails.Find(row.BankReconciliationDetailId);

            if (detail == null || detail.IsCanceled)
                return;

            grid.Add(row.ToBankComparisonRow());
        }
    }
}