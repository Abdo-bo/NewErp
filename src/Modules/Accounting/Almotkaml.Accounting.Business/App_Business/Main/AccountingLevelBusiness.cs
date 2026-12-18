using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Business.App_Business.Main
{
    public sealed class AccountingLevelBusiness : Business, IAccountingLevelBusiness
    {
        internal AccountingLevelBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.AccountingLevel && permission;

        public AccountingLevelModel Prepare()
        {
            if (!HavePermission())
                return Null<AccountingLevelModel>(RequestState.NoPermission);

            return new AccountingLevelModel()
            {
                Grid = UnitOfWork.AccountingLevel.GetAll().ToGrid(),
                CanCreate = ApplicationUser.Permissions.AccountingLevel_Create,
                CanEdit = ApplicationUser.Permissions.AccountingLevel_Edit,
                CanDelete = ApplicationUser.Permissions.AccountingLevel_Delete
            };
        }

        public void Refresh(AccountingLevelModel model)
        {

        }

        public bool Select(AccountingLevelModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (model.AccountingLevelId <= 0)
                return Fail(RequestState.BadRequest);

            var accountingLevel = UnitOfWork.AccountingLevel.Find(model.AccountingLevelId);

            if (accountingLevel == null)
                return Fail(RequestState.NotFound);

            model.Name = accountingLevel.Name;
            model.Digits = accountingLevel.Digits;

            return true;
        }

        public bool Create(AccountingLevelModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingLevel_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!IsValid(model))
                return false;

            var accountingLevel = AccountingLevel.New(model.Name, model.Digits);

            UnitOfWork.AccountingLevel.Add(accountingLevel);

            UnitOfWork.Complete(n => n.AccountingLevel_Create);

            Reload(model);

            return SuccessCreate();
        }

        public bool Edit(AccountingLevelModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingLevel_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (model.AccountingLevelId <= 0)
                return Fail(RequestState.BadRequest);

            var accountingLevel = UnitOfWork.AccountingLevel.Find(model.AccountingLevelId);

            if (accountingLevel == null)
                return Fail(RequestState.NotFound);

            if (!IsValid(model, accountingLevel))
                return false;

            accountingLevel.Modify(model.Name, model.Digits);

            UnitOfWork.Complete(n => n.AccountingLevel_Edit);

            Reload(model);

            return SuccessEdit();
        }

        public bool Delete(AccountingLevelModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingLevel_Delete))
                return Fail(RequestState.NoPermission);

            if (model.AccountingLevelId <= 0)
                return Fail(RequestState.BadRequest);

            var accountingLevel = UnitOfWork.AccountingLevel.Find(model.AccountingLevelId);

            if (accountingLevel == null)
                return Fail(RequestState.NotFound);

            if (UnitOfWork.AccountingManuals.Any(accountingLevel))
                return Fail(Messages.ThereIsAlreadyAccountsInThisLevel);

            UnitOfWork.AccountingLevel.Remove(accountingLevel);

            if (!UnitOfWork.TryComplete(n => n.AccountingLevel_Delete))
                return Fail(UnitOfWork.Message);

            Reload(model);

            return SuccessDelete();
        }


        private bool IsValid(AccountingLevelModel model)
        {
            if (UnitOfWork.AccountingLevel.NameOrDigitsExisted(model.Name, model.Digits))
                return ModelState.AddError(Messages.NameOrDigitsExisted);

            if (UnitOfWork.AccountingManuals.AnyAccountWithLongerDigits(model.Digits))
                return ModelState.AddError(m => model.Digits, Messages.SmallerLevelsUsed);

            if (!UnitOfWork.AccountingManuals.Any() || model.Confirm)
                return true;

            model.Confirm = true;
            return Fail(Messages.ConfirmAddLevel);
        }
        private bool IsValid(AccountingLevelModel model, AccountingLevel accountingLevel)
        {
            if (UnitOfWork.AccountingLevel.NameOrDigitsExisted(model.Name, model.Digits, accountingLevel.AccountingLevelId))
                return ModelState.AddError(Messages.NumberIsExisted);


            // if no change in digits then its ok ...
            if (model.Digits == accountingLevel.Digits)
                return true;

            if (UnitOfWork.AccountingManuals.Any(accountingLevel))
                return Fail(Messages.ThereIsAlreadyAccountsInThisLevel);

            return !UnitOfWork.AccountingManuals.AnyAccountWithLongerDigits(model.Digits)
                    || ModelState.AddError(m => model.Digits, Messages.SmallerLevelsUsed);
        }

        private void Reload(AccountingLevelModel model)
        {
            model.Grid = UnitOfWork.AccountingLevel.GetAll().ToGrid();
            model.Confirm = false;
            model.Digits = 0;
            model.Name = string.Empty;
        }
    }
}