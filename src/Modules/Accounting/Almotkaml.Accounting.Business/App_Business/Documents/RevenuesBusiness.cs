using System.Collections.Generic;
using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class RevenuesBusiness : Business, IRevenuesBusiness
    {
        internal RevenuesBusiness(Accounting accounting) : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Revenues && permission;

        public RevenuesModel Index() => Index(0);

        public RevenuesModel Index(int bankAccountId)
        {
            if (!HavePermission())
                return Null<RevenuesModel>(RequestState.NoPermission);
            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();
            return new RevenuesModel()
            {
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CreditAccountList = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                CanCreate = ApplicationUser.Permissions.Revenues_Create,
                CanEdit = ApplicationUser.Permissions.Revenues_Edit,
                CanDelete = ApplicationUser.Permissions.Revenues_Delete,
                CanClose = ApplicationUser.Permissions.Revenues_Close,
                Date = ApplicationUser.NowDate.FormatToString(),
                BankAccountId = bankAccountId,
                RevenuesGrid = UnitOfWork.Revenues.GetAll().ToGrid(),
                CreditManualForm =
                {
                     Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
            };
        }

        public RevenuesModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Revenues_Create))
                return Null<RevenuesModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            return new RevenuesModel()
            {
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CreditAccountList = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                CanCreate = ApplicationUser.Permissions.Revenues_Create,
                CanEdit = ApplicationUser.Permissions.Revenues_Edit,
                CanDelete = ApplicationUser.Permissions.Revenues_Delete,
                CanClose = ApplicationUser.Permissions.Revenues_Close,
                Date = ApplicationUser.NowDate.FormatToString(),
                RevenuesGrid = UnitOfWork.Revenues.GetAll().ToGrid(),
                CreditManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
            };
        }

        public void Refresh(RevenuesModel model)
        {
            model.RevenuesGrid = model.RevenuesType > 0
                    ? UnitOfWork.Revenues.GetByType(model.RevenuesType).ToGrid()
                    : UnitOfWork.Revenues.GetAll().ToGrid();
            model.RevenuesGrid = model.RevenuesType > 0
                    ? UnitOfWork.Revenues.GetByBankAccountId(model.BankAccountId).ToGrid()
                    : UnitOfWork.Revenues.GetAll().ToGrid();
        }

        public bool Save(RevenuesModel model) => model.RevenueId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(RevenuesModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Revenues_Create))
                return Fail(RequestState.NoPermission);

            //if (!ModelState.IsValid(model))
            //    return false;

            //if (UnitOfWork.BankReconciliations.BondNumberExisted(model.BondNumber))
            //    return Fail(Messages.BondNumberUsed);
            var revenue = Revenue.New(model.RevenuesType,model.RecordNumber, Convert.ToDateTime(model.Date), model.Value, model.Note, model.Statement, model.BankAccountId,model.CreditAccountManualId,1);
 
            UnitOfWork.Revenues.Add(revenue);

            UnitOfWork.Complete(n => n.Revenues_Create);

            return SuccessCreate();
        }

        private bool Edit(RevenuesModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Revenues_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var Revenues = UnitOfWork.Revenues.Find(model.RevenueId);

            if (Revenues == null)
                return Fail(RequestState.NotFound);

            Revenues.Modify(model.RevenuesType,model.RecordNumber, Convert.ToDateTime(model.Date), model.Value, model.Note, model.Statement, model.BankAccountId,model.CreditAccountManualId,null);

            UnitOfWork.Complete(n => n.Revenues_Edit);

            return SuccessEdit();
        }

        public bool Select(RevenuesModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Revenues_Edit))
                return Fail(RequestState.NoPermission);

            if(model.RevenueId <= 0)
                return Fail(RequestState.BadRequest);

            var Revenues = UnitOfWork.Revenues.Find(model.RevenueId);

            if (Revenues == null)
                return Fail(RequestState.NotFound);
            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();
            model.Value = Revenues.Value;
            model.BankAccountId = Revenues.BankAccountId;
            model.Date = Revenues.Date.FormatToString();
            model.Note = Revenues.Note;
            model.RevenuesType = Revenues.RevenuesType;
            model.Statement = Revenues.Statement;
            model.RecordNumber = Revenues.RecordNumber;
            model.CreditManualForm.AccountingManualId = Revenues.CreditAccountId ?? 0;
            model.BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList();
            model.CreditAccountList = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList();
            model.CostCenterList = UnitOfWork.CostCenters.GetAll().ToList();
            model.CreditManualForm.Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid();
            model.CreditManualForm.SingleAnalyticalLevel = Settings.SingleAnalyticalLevel;

            return true;
        }

        public bool Delete(RevenuesModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Revenues_Delete))
                return Fail(RequestState.NoPermission);

            if (model.RevenueId <= 0)
                return Fail(RequestState.BadRequest);

            var Revenues = UnitOfWork.Revenues.Find(model.RevenueId);

            if (Revenues == null)
                return Fail(RequestState.NotFound);

            if (Revenues.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);

            UnitOfWork.Revenues.Remove(Revenues);

            if (!UnitOfWork.TryComplete(n => n.Revenues_Delete))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

        public bool Close(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.Revenues_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var revenues = UnitOfWork.Revenues.Find(id);

            if (revenues == null)
                return Fail(RequestState.NotFound);

            if (revenues.IsClosed)
                Fail(Messages.ErrorClose);

            revenues.Close(UnitOfWork.Entries.GetMaxNumber(revenues.Date));

            UnitOfWork.Complete(n => n.Revenues_Close);

            return Success(Messages.SuccessClose);
        }
    }
}