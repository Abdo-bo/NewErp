using System.Collections.Generic;
using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class PastSuspendedBondBusiness : Business, IPastSuspendedBondBusiness
    {
        internal PastSuspendedBondBusiness(Accounting accounting) : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.PastSuspendedBond && permission;

        public PastSuspendedBondModel Index() => Index(0);

        public PastSuspendedBondModel Index(int bankAccountId)
        {
            if (!HavePermission())
                return Null<PastSuspendedBondModel>(RequestState.NoPermission);

            return new PastSuspendedBondModel()
            {
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanCreate = ApplicationUser.Permissions.PastSuspendedBond_Create,
                CanEdit = ApplicationUser.Permissions.PastSuspendedBond_Edit,
                CanDelete = ApplicationUser.Permissions.PastSuspendedBond_Delete,
                Date = ApplicationUser.NowDate.FormatToString(),
                Grid = bankAccountId > 0
                    ? UnitOfWork.PastSuspendedBonds.GetByBankAccountId(bankAccountId).ToGrid()
                    : new HashSet<PastSuspendedBondGridRow>(),
                BankAccountId = bankAccountId
            };
        }

        public PastSuspendedBondModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingManual_Create))
                return Null<PastSuspendedBondModel>(RequestState.NoPermission);

            return new PastSuspendedBondModel()
            {
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanCreate = ApplicationUser.Permissions.PastSuspendedBond_Create,
                CanEdit = ApplicationUser.Permissions.PastSuspendedBond_Edit,
                CanDelete = ApplicationUser.Permissions.PastSuspendedBond_Delete,
                Date = ApplicationUser.NowDate.FormatToString(),
                Grid = UnitOfWork.PastSuspendedBonds.GetAll().ToGrid()
            };
        }

        public void Refresh(PastSuspendedBondModel model)
        {
            model.Grid = model.BankAccountId > 0
                ? UnitOfWork.PastSuspendedBonds.GetByBankAccountId(model.BankAccountId).ToGrid()
                : new HashSet<PastSuspendedBondGridRow>();
        }

        public bool Save(PastSuspendedBondModel model) => model.PastSuspendedBondId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(PastSuspendedBondModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.PastSuspendedBond_Create))
                return Fail(RequestState.NoPermission);

            //if (!ModelState.IsValid(model))
            //    return false;

            //if (UnitOfWork.BankReconciliations.BondNumberExisted(model.BondNumber))
            //    return Fail(Messages.BondNumberUsed);

            var pastSuspendedBond = PastSuspendedBond.New()
                .WithBankAccountId(model.BankAccountId)
                .WithBondNumber(model.BondNumber)
                .WithValue(model.Value)
                .OnDate(model.Date.ToDateTime())
                .WithNote(model.Note)
                .Build();

            UnitOfWork.PastSuspendedBonds.Add(pastSuspendedBond);

            UnitOfWork.Complete(n => n.PastSuspendedBond_Create);

            return SuccessCreate();
        }

        private bool Edit(PastSuspendedBondModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.PastSuspendedBond_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var pastSuspendedBond = UnitOfWork.PastSuspendedBonds.Find(model.PastSuspendedBondId);

            if (pastSuspendedBond == null)
                return Fail(RequestState.NotFound);

            if (UnitOfWork.PastSuspendedBonds.BondNumberExisted(model.BondNumber, model.PastSuspendedBondId))
                return Fail(Messages.BondNumberUsed);

            if (pastSuspendedBond.IsReconciled && model.Confirm == false)
            {
                model.Confirm = true;
                return Fail(Messages.PastSuspendedBondIsReconciled);
            }

            pastSuspendedBond.Modify()
                .Value(model.Value)
                .BondNumber(model.BondNumber)
                .Date(model.Date.ToDateTime())
                .Note(model.Note)
                .Confirm();

            UnitOfWork.Complete(n => n.PastSuspendedBond_Edit);

            return SuccessEdit();
        }

        public bool Select(PastSuspendedBondModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.PastSuspendedBond_Edit))
                return Fail(RequestState.NoPermission);

            if(model.PastSuspendedBondId <= 0)
                return Fail(RequestState.BadRequest);

            var pastSuspendedBond = UnitOfWork.PastSuspendedBonds.Find(model.PastSuspendedBondId);

            if (pastSuspendedBond == null)
                return Fail(RequestState.NotFound);

            model.Value = pastSuspendedBond.Value;
            model.BankAccountId = pastSuspendedBond.BankAccountId;
            model.BondNumber = pastSuspendedBond.BondNumber;
            model.Date = pastSuspendedBond.Date.FormatToString();
            model.Note = pastSuspendedBond.Note;

            return true;
        }

        public bool Delete(PastSuspendedBondModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.PastSuspendedBond_Delete))
                return Fail(RequestState.NoPermission);

            if (model.PastSuspendedBondId <= 0)
                return Fail(RequestState.BadRequest);

            var pastSuspendedBond = UnitOfWork.PastSuspendedBonds.Find(model.PastSuspendedBondId);

            if (pastSuspendedBond == null)
                return Fail(RequestState.NotFound);

            if (pastSuspendedBond.IsReconciled && model.Confirm == false)
            {
                model.Confirm = true;
                return Fail(Messages.PastSuspendedBondIsReconciled);
            }

            UnitOfWork.PastSuspendedBonds.Remove(pastSuspendedBond);

            if (!UnitOfWork.TryComplete(n => n.PastSuspendedBond_Delete))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

        // add by ali alherabde 23-07-2019
        public bool Cansel(BankReconciliationReportModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.PastSuspendedBond_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;
            return true;
        }
    }
}