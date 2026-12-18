using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Main
{
    public sealed class AccountingManualBusiness : Business, IAccountingManualBusiness
    {
        internal AccountingManualBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private static IEnumerable<AccountingManualGridRow> GetGridWithMainAccount(IEnumerable<AccountingManualGridRow> grid)
        {
            var main = new AccountingManualGridRow()
            {
                AccountingManualId = 0,
                ManualName = Almotkaml.Accounting.Resources.Phrases.MainAccount,
            };

            var accountingManualGrid = grid as IList<AccountingManualGridRow> ?? grid.ToList();
            accountingManualGrid.Insert(0, main);

            return accountingManualGrid;
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.AccountingManual && permission;

        public AccountingManualIndexModel Index() => Index(0);

        public AccountingManualIndexModel Index(short accountingLevelId)
        {
            if (!HavePermission())
                return Null<AccountingManualIndexModel>(RequestState.NoPermission);

            var grid = UnitOfWork.AccountingManuals
                .GetManualsWithLevels(accountingLevelId)
                .Select(a => new AccountingManualGridRow()
                {
                    AccountingManualId = a.AccountingManualId,
                    ManualName = a.Name,
                    LevelName = a.Level.Name,
                    Number = a.Number,
                    AccountingLevelId = a.AccountingLevelId
                }).ToList();

            var levelList = UnitOfWork.AccountingLevel
                .GetAll()
                .Select(l => new AccountingLevelListItem()
                {
                    AccountingLevelId = l.AccountingLevelId,
                    Name = l.Name
                });

            return new AccountingManualIndexModel()
            {
                AccountingLevelList = levelList,
                AccountingManualGrid = grid,
                CanCreate = ApplicationUser.Permissions.AccountingManual_Create,
                CanEdit = ApplicationUser.Permissions.AccountingManual_Edit,
                CanDelete = ApplicationUser.Permissions.AccountingManual_Delete,
                ChildLevelId = UnitOfWork.AccountingLevel.GetLastLevel().AccountingLevelId
            };
        }

        public bool CreateChildAccount(AccountingManualIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingManual_Create))
                return Fail(RequestState.NoPermission);

            if (model.AccountingManualId <= 0)
                return Fail(RequestState.BadRequest);

            var accountingManual = UnitOfWork.AccountingManuals.GetManualWithLevel(model.AccountingManualId);

            if (accountingManual == null)
                return Fail(RequestState.NotFound);

            if (accountingManual.AccountingManuals.Any())
                return Fail(Messages.ChildAccountExisted);

            if (YearNotExistedOrClosed(accountingManual.Year))
                return false;

            if (LimitExceeded(UnitOfWork.AccountingManuals, RepositoryLimit.Fifty))
                return false;

            var level = UnitOfWork.AccountingLevel.GetChildLevelFromManual(accountingManual.AccountingManualId);

            if (level == null)
                return Fail(Messages.NoMoreLevel);

            var childAccount = accountingManual.GetSimilarChild(level);

            if (UnitOfWork.AccountingManuals.NumberIsExisted(childAccount.Number))
                return Fail(Messages.NumberIsExisted);

            accountingManual.AccountingManuals.Add(childAccount);

            UnitOfWork.Complete(n => n.AccountingManual_Create);

            return SuccessCreate();
        }

        public void Refresh(AccountingManualFormModel model, bool parentChaned)
        {
            if (model == null)
                return;

            if (parentChaned)
                model.Number = UnitOfWork.AccountingManuals.GetNumber(model.ParentManualId ?? 0);

            else if (!string.IsNullOrWhiteSpace(model.Number))
                model.ParentManualId = UnitOfWork.AccountingManuals
                    .GetParentByNumber(model.Number)
                    ?.AccountingManualId ?? 0;

            model.CanEditYear = ApplicationUser.Permissions.AccountingManual_EditYear;
            model.CanDebtOrCredit = true;

            var parent = UnitOfWork.AccountingManuals.GetManualWithLevel(model.ParentManualId ?? 0);


            if (parent != null)
            {
                model.CanDebtOrCredit = false;
                model.DebtOrCredit = parent.DebtOrCredit;
            }

            if (model.ParentManualId == 0)
            {
                // throw null exception if no levels found ...
                model.AccountingLevelName = UnitOfWork.AccountingLevel
                    .GetFirstLevel()
                    .Name;

                return;
            }

            var accountingLevel = UnitOfWork.AccountingLevel.GetChildLevelFromManual(model.ParentManualId ?? 0);

            if (accountingLevel == null)
                ModelState.AddError(m => model.ParentManualId, Messages.NoMoreLevel);

            model.AccountingLevelName = accountingLevel?.Name;
        }

        public AccountingManualReportModel Report() => Report(0);

        public AccountingManualReportModel Report(short accountingLevelId)
        {
            if (!HavePermission())
                return Null<AccountingManualReportModel>(RequestState.NoPermission);

            var grid = UnitOfWork.AccountingManuals
                .GetManualsWithLevels(accountingLevelId)
                .Select(a => new AccountingManualReportGridRow()
                {
                    AccountingManualId = a.AccountingManualId,
                    ManualName = a.Name,
                    LevelName = a.Level.Name,
                    Number = a.Number,
                    Year = a.Year,
                    Balance = a.Balance,
                    DebtOrCredit = a.DebtOrCredit,
                    OldNumber = a.OldNumber
                });

            var levelList = UnitOfWork.AccountingLevel
                .GetAll()
                .Select(l => new AccountingLevelListItem()
                {
                    AccountingLevelId = l.AccountingLevelId,
                    Name = l.Name
                });

            return new AccountingManualReportModel()
            {
                AccountingLevelList = levelList,
                AccountingLevelId = accountingLevelId,
                Grid = grid,
            };
        }


        public void Refresh(AccountingManualFormModel model) => Refresh(model, false);

        public AccountingManualFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingManual_Create))
                return Null<AccountingManualFormModel>(RequestState.NoPermission);

            var grid = UnitOfWork.AccountingManuals
                .GetManualsWithLevels(0).ToGrid();

            return new AccountingManualFormModel()
            {
                // throw null exception if no levels found ...
                AccountingLevelName = UnitOfWork.AccountingLevel.GetFirstLevel().Name,
                AccountingManualGrid = GetGridWithMainAccount(grid),
                CanEditYear = ApplicationUser.Permissions.AccountingManual_EditYear,
                Year = ApplicationUser.Year,
                CanDebtOrCredit = true,
                CanSubmit = true,
                YearsList = UnitOfWork.FiscalYears.GetAll().ToYearList()
            };
        }

        public bool Create(AccountingManualFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingManual_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Year))
                return false;

            if (LimitExceeded(UnitOfWork.AccountingManuals, RepositoryLimit.Fifty))
                return false;

            var level = model.ParentManualId.GetValueOrDefault() == 0
                ? UnitOfWork.AccountingLevel.GetFirstLevel()
                : UnitOfWork.AccountingLevel.GetChildLevelFromManual(model.ParentManualId ?? 0);

            if (level == null)
                return ModelState.AddError(m => model.ParentManualId, Messages.NoMoreLevel);

            if (!UnitOfWork.AccountingLevel.NumberIsInRange(model.Number, level))
                return ModelState.AddError(m => model.Number, Messages.NumberOutOfRange);

            var parent = model.ParentManualId > 0
                ? UnitOfWork.AccountingManuals.Find(model.ParentManualId)
                : null;

            if (model.ParentManualId > 0 && parent == null)
                return ModelState.AddError(m => model.ParentManualId, Messages.ParentNotFound);

            if (parent != null && !parent.ChildNumberIsValid(model.Number))
                return ModelState.AddError(m => model.Number, Messages.InvalidAccountingNumber);

            if (UnitOfWork.AccountingManuals.NumberIsExisted(model.Number))
                return ModelState.AddError(m => model.Number, Messages.NumberIsExisted);

            if (model.Confirm == false && UnitOfWork.AccountingManuals.NameIsExisted(model.Name))
            {
                model.Confirm = true;
                return ModelState.AddError(m => model.Name, Messages.ConfirmNameIsExisted);
            }

            var accountingManual = AccountingManual.New()
                .WithName(model.Name)
                .WithNumber(model.Number)
                .OnLevelOf(level)
                .HaveAParent(parent)
                .WithBalance(model.Balance)
                .WithOldNumber(model.OldNumber)
                .InYear(ApplicationUser.Year)
                .DebtOrCredit(model.DebtOrCredit)
                .Build();

            UnitOfWork.AccountingManuals.Add(accountingManual);

            UnitOfWork.Complete(n => n.AccountingManual_Create);

            return SuccessCreate();
        }

        public AccountingManualFormModel Find(int id)
        {
            if (!HavePermission())
                return Null<AccountingManualFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<AccountingManualFormModel>(RequestState.BadRequest);

            var accountingManual = UnitOfWork.AccountingManuals.GetManualWithLevel(id);

            if (accountingManual == null)
                return Null<AccountingManualFormModel>(RequestState.NotFound);

            var grid = UnitOfWork.AccountingManuals
                .GetManualsWithLevels(0)
                .Select(a => new AccountingManualGridRow()
                {
                    AccountingManualId = a.AccountingManualId,
                    LevelName = a.Level.Name,
                    ManualName = a.Name,
                    Number = a.Number
                });

            return new AccountingManualFormModel()
            {
                Name = accountingManual.Name,
                Number = accountingManual.Number,
                AccountingManualGrid = GetGridWithMainAccount(grid),
                AccountingLevelName = accountingManual.Level.Name,
                Balance = accountingManual.Balance,
                CanEditYear = ApplicationUser.Permissions.AccountingManual_EditYear,
                DebtOrCredit = accountingManual.DebtOrCredit,
                OldNumber = accountingManual.OldNumber,
                ParentManualId = accountingManual.ParentId ?? 0,
                Year = accountingManual.Year,
                CanDebtOrCredit = accountingManual.ParentId == null,
                CanSubmit = ApplicationUser.Permissions.AccountingManual_Edit,
                YearsList = UnitOfWork.FiscalYears.GetAll().ToYearList()
            };
        }

        public bool Edit(int id, AccountingManualFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingManual_Edit))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Year))
                return false;

            var accountingManual = UnitOfWork.AccountingManuals.Find(id);

            var level = model.ParentManualId.GetValueOrDefault() == 0
                ? UnitOfWork.AccountingLevel.GetFirstLevel()
                : UnitOfWork.AccountingLevel.GetChildLevelFromManual(model.ParentManualId.GetValueOrDefault());

            if (level == null)
                return ModelState.AddError(m => model.ParentManualId, Messages.NoMoreLevel);

            if (!UnitOfWork.AccountingLevel.NumberIsInRange(model.Number, level))
                return ModelState.AddError(m => model.Number, Messages.NumberOutOfRange);

            var parent = model.ParentManualId > 0
                ? UnitOfWork.AccountingManuals.Find(model.ParentManualId)
                : null;

            if (model.ParentManualId > 0 && parent == null)
                return ModelState.AddError(m => model.ParentManualId, Messages.ParentNotFound);

            if (parent != null && !parent.ChildNumberIsValid(model.Number))
                return ModelState.AddError(m => model.Number, Messages.InvalidAccountingNumber);

            if (UnitOfWork.AccountingManuals.NumberIsExisted(model.Number, id))
                return ModelState.AddError(m => model.Number, Messages.NumberIsExisted);

            if (model.Confirm == false && UnitOfWork.AccountingManuals.NameIsExisted(model.Name, id))
            {
                model.Confirm = true;
                return ModelState.AddError(m => model.Name, Messages.ConfirmNameIsExisted);
            }

            if (UnitOfWork.AccountingManuals.ManualIsUsed(accountingManual))
                accountingManual.Modify()
                    .Name(model.Name)
                    .Balance(model.Balance)
                    .OldNumber(model.OldNumber)
                    .Confirm();
            else
                accountingManual.Modify()
                    .Name(model.Name)
                    .Balance(model.Balance)
                    .Level(level)
                    .Number(model.Number)
                    .OldNumber(model.OldNumber)
                    .Parent(parent)
                    .Year(model.Year, ApplicationUser.Permissions)
                    .DebtOrCredit(model.DebtOrCredit)
                    .Confirm();


            UnitOfWork.Complete(n => n.AccountingManual_Edit);

            return SuccessEdit();
        }

        public bool Delete(int id, AccountingManualFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingManual_Delete))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var accountingManual = UnitOfWork.AccountingManuals.Find(id);

            if (accountingManual == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.AccountingManuals.Remove(accountingManual);

            return UnitOfWork.TryComplete(n => n.AccountingManual_Delete) ? SuccessDelete() : Fail(UnitOfWork.Message);
        }
    }
}

