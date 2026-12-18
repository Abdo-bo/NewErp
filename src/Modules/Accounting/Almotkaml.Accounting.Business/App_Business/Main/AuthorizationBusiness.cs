using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Main
{
    public sealed class AuthorizationBusiness : Business, IAuthorizationBusiness
    {
        internal AuthorizationBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Authorization && permission;

        public AuthorizationModel View()
        {
            if (!HavePermission())
                return Null<AuthorizationModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            return new AuthorizationModel()
            {
                Year = ApplicationUser.Year,
                CanSave = ApplicationUser.Permissions.Authorization_Create,
                CanDelete = ApplicationUser.Permissions.Authorization_Delete,
                BaseAccounts = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                CanChangeBaseAccount = true
            };
        }

        public bool ChangeBaseAccount(AuthorizationModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            model.AuthorizationSheets.Clear();
            Refresh(model);

            var accountingManual = UnitOfWork.AccountingManuals.GetManualWithLevel(model.BaseAccountId);

            if (accountingManual == null)
                return Fail(RequestState.NotFound);

            var baseAuthorization =
                UnitOfWork.Authorizations.GetByAccountAndYear(accountingManual.AccountingManualId, ApplicationUser.Year);

            if (baseAuthorization != null)
            {
                Load(model, baseAuthorization);
                return true;
            }

            model.CanSave = ApplicationUser.Permissions.Authorization_Create;
            return true;
        }

        private void Load(AuthorizationModel model, BaseAuthorization baseAuthorization)
        {
            model.CanSave = ApplicationUser.Permissions.Authorization_Edit;

            var accountingManuals = UnitOfWork.AccountingManuals
                .GetChildrenFromManual(model.BaseAccountId, true)
                .AsIList();

            model.AuthorizationSheets.Add(new AuthorizationSheet()
            {
                ForWholeYear = true,
                AuthorizedForAccounts = accountingManuals
                        .ToAuthorizedAccounts(baseAuthorization),
                CanChange = !UnitOfWork.Authorizations.BaseAuthorizationIsUsed(baseAuthorization),
            });

            foreach (var authorization in baseAuthorization.Authorizations)
            {
                model.AuthorizationSheets.Add(new AuthorizationSheet()
                {
                    Number = authorization.Number,
                    ForWholeYear = false,
                    MonthFrom = authorization.MonthFrom,
                    MonthTo = authorization.MonthTo,
                    AuthorizedForAccounts = accountingManuals.ToAuthorizedAccounts(authorization.AuthorizationDetails.AsIList()),
                    AuthorizationId = authorization.AuthorizationId,
                    CanChange = !UnitOfWork.Authorizations.AuthorizationIsUsed(authorization)
                });
            }
        }

        public bool AddColumn(AuthorizationModel model)
        {
            if (!HavePermission(model.CanSave))
                return Fail(RequestState.NoPermission);

            model.CanChangeBaseAccount = false;
            Refresh(model);

            if (model.AuthorizationSheets.Any())
            {
                foreach (var authorizationSheet in model.AuthorizationSheets)
                    authorizationSheet.CanChange = false;

                model.AuthorizationSheets.Add(new AuthorizationSheet()
                {
                    ForWholeYear = false,
                    AuthorizedForAccounts = model.AuthorizationSheets[0].AuthorizedForAccounts.ToSimilarList(),
                    CanChange = true,
                });
                return true;
            }


            model.AuthorizationSheets = new List<AuthorizationSheet>()
            {
                new AuthorizationSheet()
                {
                    ForWholeYear = true,
                    AuthorizedForAccounts = UnitOfWork.AccountingManuals
                        .GetChildrenFromManual(model.BaseAccountId, true)
                        .ToAuthorizedAccounts(),
                    CanChange = true,
                }
            };

            return true;
        }

        public bool RemoveColumn(AuthorizationModel model)
        {
            if (!HavePermission(model.CanSave))
                return Fail(RequestState.NoPermission);

            Refresh(model);

            if (model.IndexToBeRemoved > 0)
                return RemoveIndex(model);

            var authorizationSheet
                = model.AuthorizationSheets.FirstOrDefault(a => a.AuthorizationId == model.AuthorizationIdToBeRemoved);

            if (authorizationSheet == null)
                return Fail("Authorization not found");

            var baseAuthorization = UnitOfWork.Authorizations.GetByAccountAndYear(model.BaseAccountId, ApplicationUser.Year);

            if (baseAuthorization == null)
                return Fail(RequestState.NotFound);

            if (model.BaseAuthorizationRemove)
                return DeleteBaseAuthorization(model, baseAuthorization);

            var authorization
                = baseAuthorization.Authorizations.FirstOrDefault(a => a.AuthorizationId == model.AuthorizationIdToBeRemoved);

            if (authorization == null)
                return Fail("Authorization not found");

            UnitOfWork.Authorizations.Remove(authorization);

            if (!UnitOfWork.TryComplete(n => n.Authorization_Edit))
                return Fail(UnitOfWork.Message);

            model.AuthorizationSheets.Remove(authorizationSheet);
            ReCheckAbilityToChange(model);
            return SuccessDelete();
        }

        private bool RemoveIndex(AuthorizationModel model)
        {
            if (model.AuthorizationSheets.Count > model.IndexToBeRemoved + 1)
                return false;

            model.AuthorizationSheets.Remove(model.AuthorizationSheets[model.IndexToBeRemoved]);
            ReCheckAbilityToChange(model);
            return SuccessDelete();
        }

        private bool DeleteBaseAuthorization(AuthorizationModel model, BaseAuthorization baseAuthorization)
        {
            if (UnitOfWork.Authorizations.BaseAuthorizationIsUsed(baseAuthorization))
                return Fail(Messages.CannotDeleteBaseAuthorization);

            UnitOfWork.Authorizations.Remove(baseAuthorization);

            if (!UnitOfWork.TryComplete(n => n.Authorization_Delete))
                return Fail(UnitOfWork.Message);

            model.AuthorizationSheets.Clear();
            return SuccessDelete();
        }

        private void ReCheckAbilityToChange(AuthorizationModel model)
        {
            foreach (var authorizationSheet in model.AuthorizationSheets.Where(r => r.ForWholeYear == false))
                authorizationSheet.CanChange =
                    !UnitOfWork.Authorizations.AuthorizationIsUsed(authorizationSheet.AuthorizationId);

            var sheet = model.AuthorizationSheets.FirstOrDefault(r => r.ForWholeYear);

            if (sheet != null)
                sheet.CanChange = !UnitOfWork.Authorizations.BaseAuthorizationIsUsed(model.BaseAccountId);
        }

        public bool Save(AuthorizationModel model)
        {
            if (!HavePermission(model.CanSave))
                return Fail(RequestState.NoPermission);

            Refresh(model);

            var accountingManual = UnitOfWork.AccountingManuals.GetManualWithLevel(model.BaseAccountId);

            if (accountingManual == null)
                return Fail(RequestState.NotFound);

            var baseAuthorization =
                UnitOfWork.Authorizations.GetByAccountAndYear(accountingManual.AccountingManualId, ApplicationUser.Year);

            return baseAuthorization == null ? Create(model) : Edit(model, baseAuthorization);
        }

        private bool Create(AuthorizationModel model)
        {
            if (!ApplicationUser.Permissions.Authorization_Create)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var baseAuthorization = BaseAuthorization.New(model.BaseAccountId, ApplicationUser.Year);

            foreach (var authorizationSheet in model.AuthorizationSheets)
            {
                if (authorizationSheet.ForWholeYear)
                {
                    foreach (var account in authorizationSheet.AuthorizedForAccounts)
                    {
                        var accountingManual = UnitOfWork.AccountingManuals.GetManualWithLevel(account.AccountingManualId);

                        if (accountingManual == null)
                            return Fail("Error getting accountingManual Id = " + account.AccountingManualId);

                        if (accountingManual.ParentId != model.BaseAccountId)
                            return Fail("Error, this account doesn't belong to base account, Id = " + account.AccountingManualId);

                        var baseAuthorizationDetail
                            = new BaseAuthorizationDetail(baseAuthorization, accountingManual, account.Value);

                        baseAuthorization.BaseAuthorizationDetails.Add(baseAuthorizationDetail);
                    }

                    continue;
                }

                var authorization
                    = new Authorization(baseAuthorization, authorizationSheet.Number, authorizationSheet.MonthFrom ?? 0, authorizationSheet.MonthTo ?? 0);

                foreach (var authorizedForAccount in authorizationSheet.AuthorizedForAccounts)
                {
                    var baseAuthorizationDetail = baseAuthorization.BaseAuthorizationDetails
                        .FirstOrDefault(d => d.AccountId == authorizedForAccount.AccountingManualId);

                    if (baseAuthorizationDetail == null)
                        continue;

                    var detail = new AuthorizationDetail(authorization, baseAuthorizationDetail, authorizedForAccount.Value);
                    authorization.AuthorizationDetails.Add(detail);
                }

                baseAuthorization.Authorizations.Add(authorization);
            }

            UnitOfWork.Authorizations.Add(baseAuthorization);
            UnitOfWork.Complete(n => n.Authorization_Create);
            model.CanChangeBaseAccount = true;
            return SuccessCreate();
        }

        private bool Edit(AuthorizationModel model, BaseAuthorization baseAuthorization)
        {
            if (!ApplicationUser.Permissions.Authorization_Edit)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            foreach (var authorizationSheet in model.AuthorizationSheets)
            {
                if (authorizationSheet.ForWholeYear)
                {
                    foreach (var account in authorizationSheet.AuthorizedForAccounts)
                    {
                        var accountingManual = UnitOfWork.AccountingManuals.GetManualWithLevel(account.AccountingManualId);

                        if (accountingManual == null)
                            return Fail("Error getting accountingManual Id = " + account.AccountingManualId);

                        if (accountingManual.ParentId != model.BaseAccountId)
                            return Fail("Error, this account doesn't belong to base account, Id = " + account.AccountingManualId);

                        var baseAuthorizationDetail = baseAuthorization.BaseAuthorizationDetails
                            .FirstOrDefault(a => a.AccountId == account.AccountingManualId);

                        if (baseAuthorizationDetail != null)
                        {
                            if (!UnitOfWork.Authorizations.BaseAuthorizationIsUsed(baseAuthorization))
                                baseAuthorizationDetail.Modify(account.Value);
                            continue;
                        }

                        baseAuthorizationDetail
                            = new BaseAuthorizationDetail(baseAuthorization, accountingManual, account.Value);

                        baseAuthorization.BaseAuthorizationDetails.Add(baseAuthorizationDetail);
                    }

                    continue;
                }


                var authorization = authorizationSheet.AuthorizationId > 0
                    ? baseAuthorization.Authorizations
                        .FirstOrDefault(a => a.AuthorizationId == authorizationSheet.AuthorizationId)
                    : new Authorization(baseAuthorization, authorizationSheet.Number, authorizationSheet.MonthFrom ?? 0, authorizationSheet.MonthTo ?? 0);

                if (baseAuthorization.IsInRange(authorization))
                    baseAuthorization.Authorizations.Add(authorization);
                else
                    return Fail(Messages.AuthorizationOutOfRange);

                foreach (var authorizedForAccount in authorizationSheet.AuthorizedForAccounts)
                {
                    var baseAuthorizationDetail = baseAuthorization.BaseAuthorizationDetails
                        .FirstOrDefault(d => d.AccountId == authorizedForAccount.AccountingManualId);

                    if (baseAuthorizationDetail == null)
                        continue;

                    var detail = authorization?.AuthorizationDetails
                        .FirstOrDefault(d => d.BaseAuthorizationDetail.AccountId == authorizedForAccount.AccountingManualId);

                    if (detail != null)
                    {
                        if (!UnitOfWork.Authorizations.AuthorizationIsUsed(authorization))
                            detail.Modify(authorizedForAccount.Value);
                        continue;
                    }

                    detail = new AuthorizationDetail(authorization, baseAuthorizationDetail, authorizedForAccount.Value);
                    authorization?.AuthorizationDetails.Add(detail);
                }
            }

            UnitOfWork.Complete(n => n.Authorization_Edit);
            model.CanChangeBaseAccount = true;
            return SuccessEdit();
        }

        private void Refresh(AuthorizationModel model)
        {
            model.Year = ApplicationUser.Year;
            model.CanDelete = ApplicationUser.Permissions.Authorization_Delete;
        }
    }
}