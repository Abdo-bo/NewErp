using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Main
{
    public sealed class AuthorizationTransferBusiness : Business, IAuthorizationTransferBusiness
    {
        internal AuthorizationTransferBusiness(Accounting accounting) : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.AuthorizationTransfer && permission;

        public AuthorizationTransferIndexModel Index() => Index(0);

        public AuthorizationTransferIndexModel Index(int baseAuthorizationId)
        {
            if (!HavePermission())
                return Null<AuthorizationTransferIndexModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            var authorizationTransfers = baseAuthorizationId > 0
                ? UnitOfWork.AuthorizationTransfers.GeTransfersByBaseId(ApplicationUser.Year, baseAuthorizationId)
                : UnitOfWork.AuthorizationTransfers.GeTransfers(ApplicationUser.Year);

            return new AuthorizationTransferIndexModel()
            {
                Grid = authorizationTransfers.ToGrid(),
                Year = ApplicationUser.Year,
                CanCreate = ApplicationUser.Permissions.AuthorizationTransfer_Create,
                CanEdit = ApplicationUser.Permissions.AuthorizationTransfer_Edit,
                CanDelete = ApplicationUser.Permissions.AuthorizationTransfer_Delete,
                BaseAccounts = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
            };
        }

        public AuthorizationTransferFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.AuthorizationTransfer_Create))
                return Null<AuthorizationTransferFormModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            return new AuthorizationTransferFormModel()
            {
                Date = ApplicationUser.NowDate.FormatToString(),
               // Number = UnitOfWork.AuthorizationTransfers.GetMaxNumber(),
                BaseAccounts = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                CanSubmit = true,
            };
        }

        public AuthorizationTransferFormModel Find(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.AuthorizationTransfer_Create))
                return Null<AuthorizationTransferFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<AuthorizationTransferFormModel>(RequestState.BadRequest);

            var authorizationTransfer = UnitOfWork.AuthorizationTransfers.GetById(id);

            if (authorizationTransfer == null)
                return Null<AuthorizationTransferFormModel>(RequestState.NotFound);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            var baseAccountId = authorizationTransfer.BaseAuthorization?.BaseAccountId ?? 0;
            var baseAuthorization = GetBaseAuthorization(baseAccountId);

            if (baseAuthorization == null)
                return Null<AuthorizationTransferFormModel>(RequestState.NotFound);

           // var accountFromId = authorizationTransfer.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0;
           // var accountToId = authorizationTransfer.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0;
           // var authorizationFromId = authorizationTransfer.AuthorizationDetailFrom?.Authorization?.AuthorizationId ?? 0;
           // var authorizationToId = authorizationTransfer.AuthorizationDetailFrom?.Authorization?.AuthorizationId ?? 0;

            return new AuthorizationTransferFormModel()
            {
                Date = authorizationTransfer.Date.FormatToString(),
                Number = authorizationTransfer.Number,
                Value = authorizationTransfer.Value??0,
                AuthorizationTransferId = id,
                Statement = authorizationTransfer.Statement,
                BaseAccountId = baseAccountId,
                BaseAccounts = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                CanSubmit = ApplicationUser.Permissions.AuthorizationTransfer_Edit,
                AccountsList = baseAuthorization.BaseAuthorizationDetails.ToAccountingManualList(),
                AuthorizationList = baseAuthorization.Authorizations.Where(a => a.MonthFrom <= authorizationTransfer.Date.Month).ToList(),
                DetailForm = new AuthorizationTransferDetailForm()
                {
                    DetailsGrid = authorizationTransfer.AuthorizationTransferDetails.ToGrid(),
                }
            };
        }

        private BaseAuthorization GetBaseAuthorization(int baseAccountId)
            => UnitOfWork.Authorizations.GetByAccountAndYear(baseAccountId, ApplicationUser.Year);

        public bool Report(AuthorizationTransferIndexModel model, int baseAuthorizationId)
        {
           
            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();
            model.Year = ApplicationUser.Year;



            IEnumerable<AuthorizationTransfer> authorizationTransfers = new HashSet<AuthorizationTransfer>();
               // (model.BaseAccountId > 0
               //? UnitOfWork.AuthorizationTransfers.GeTransfersReport(ApplicationUser.Year, model.BaseAccountId??0)
               //: UnitOfWork.AuthorizationTransfers.GeTransfersReport(ApplicationUser.Year)).ToList();//.ToGrid();

            var reportGRid = new List<AuthorizationTransferReport>();
            if (authorizationTransfers == null)
                return Fail(RequestState.NotFound);

            var grid = authorizationTransfers
                .Select(s => new AuthorizationTransferReport
            {
                Date = s.Date.FormatToString(),
                Number = s.Number,
                Value = s.Value??0,
                AccountFromName= s.AuthorizationDetailFrom?.BaseAuthorizationDetail?.Account?.Name,
                AccountFromNumber = s.AuthorizationDetailFrom?.BaseAuthorizationDetail?.Account?.Number,
                AccountToName = s.AuthorizationDetailTo?.BaseAuthorizationDetail?.Account?.Name,
                AccountToNumnber = s.AuthorizationDetailTo?.BaseAuthorizationDetail?.Account?.Number,
                AuthorizationTransferId = s.AuthorizationTransferId,
                AuthorizationNumberFrom= s.AuthorizationDetailFrom?.Authorization?.Number,
                AuthorizationNumberTo =string.Join(", ", UnitOfWork.Authorizations.GetByYear(s.BaseAuthorization?.BaseAccountId??0, ApplicationUser.Year)
                                        .ToList().Select(a=>a.AuthorizationNumber)) ,//s.AuthorizationDetailTo?.Authorization?.Number,
                Statement = s.Statement,
                BaseAccountId = s.BaseAuthorization?.BaseAccountId ?? 0,
                BaseAccount = s.BaseAuthorization?.BaseAccount?.Name ,
                AccountFromFirstBalance = UnitOfWork.AuthorizationTransfers
                     .GetFirstBalaceForAccount(s.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0
                     , ApplicationUser.Year),
                AccountFromNowBalance = UnitOfWork.AuthorizationTransfers
                    .GetNowBalaceForAccount(s.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0
                   , ApplicationUser.Year),
                AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(s.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0
                    , ApplicationUser.Year),
                AccountToFirstBalance = UnitOfWork.AuthorizationTransfers
                     .GetFirstBalaceForAccount(s.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0
                     , ApplicationUser.Year),
                AccountToNowBalance = UnitOfWork.AuthorizationTransfers
                    .GetNowBalaceForAccount(s.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0
                    , ApplicationUser.Year),
                AccountToSpentBalance = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(s.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0
                    , ApplicationUser.Year),
            });

            var g1 = grid.GroupBy(g => g.AccountFromName)
                .Select(s => new AuthorizationTransferReport
                {
                    AuthorizationNumberTo = s.First().AuthorizationNumberTo,
                    AccountToName = s.First().AccountFromName,
                    AccountFromNumber = s.First().AccountFromNumber,
                    Number = s.First().Number,
                    AccountFromName = s.Key,
                    AccountFromFirstBalance = s.First().AccountFromFirstBalance,
                    AccountFromNowBalance = s.First().AccountFromNowBalance,
                   // AccountFromSpentBalance = s.First().Value,
                    AccountFromSpentBalance = s.Select(j => j.Value).Sum(),
                    BaseAccount = s.First().BaseAccount,
                }).ToList();

            g1.AddRange(grid.GroupBy(g=>g.AccountToName)
               .Select(s => new AuthorizationTransferReport
               {
                   AuthorizationNumberTo = s.First().AuthorizationNumberTo,
                    AccountFromName = s.Key,
                    AccountFromNumber = s.First().AccountToNumnber,
                    Number = s.First().Number,
                    //AccountFromName = s.First().AccountToName,
                    AccountFromFirstBalance = s.First().AccountToFirstBalance,
                    AccountFromNowBalance = s.First().AccountToNowBalance,
                    //AccountToSpentBalance = s.First().Value,
                   AccountToSpentBalance = s.Select(j => j.Value).Sum(),
                    BaseAccount = s.First().BaseAccount,
               }));

            model.ReportGrid = g1;
            //foreach (AuthorizationTransfer row in authorizationTransfers)
            //{
            //    var baseAccountId = row.BaseAuthorization?.BaseAccountId ?? 0;
            //    var baseAuthorization = GetBaseAuthorization(baseAccountId);
            //    var accountFromId = row.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0;
            //    var accountToId = row.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0;
            //    var authorizationFromId = row.AuthorizationDetailFrom?.Authorization?.AuthorizationId ?? 0;
            //    var authorizationToId = row.AuthorizationDetailFrom?.Authorization?.AuthorizationId ?? 0;

            //    var reportrow = new AuthorizationTransferReport
            //    {
            //        Date = row.Date.FormatToString(),
            //        Number = row.Number,
            //        Value = row.Value,
            //        AuthorizationTransferId = row.AuthorizationTransferId,
            //        Statement = row.Statement,
            //        BaseAccountId = baseAccountId,
            //        AccountFromFirstBalance = UnitOfWork.AuthorizationTransfers
            //         .GetFirstBalaceForAccount(accountFromId, authorizationFromId, ApplicationUser.Year).ToLyd(),
            //        AccountFromNowBalance = UnitOfWork.AuthorizationTransfers
            //        .GetNowBalaceForAccount(accountFromId, authorizationFromId, ApplicationUser.Year),
            //        AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
            //        .GetSpentBalanceForAccount(accountFromId, authorizationFromId, ApplicationUser.Year),
            //    };
            //    reportGRid.Add(reportrow);
            //}


            return true;
        }

        public AuthorizationTransferDetailForm ReportById(int authorizationTransferId)
        {

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            //var model = UnitOfWork.AuthorizationTransferDetails.Find(authorizationTransferId);
            var model = new AuthorizationTransferDetailForm();
            model.Year = ApplicationUser.Year;

            var authorizationTransfers = UnitOfWork.AuthorizationTransferDetails.GeTransfersReport(authorizationTransferId).ToGrid().ToList();
               //: UnitOfWork.AuthorizationTransfers.GeTransfersReport(ApplicationUser.Year)).ToList();//.ToGrid();


            if (authorizationTransfers == null)
                return new AuthorizationTransferDetailForm(); 

            var reportGRid = new List<AuthorizationTransferReport>();

            var grid = authorizationTransfers
                .Select(s => new AuthorizationTransferReport
                {
                    Date = s.Date,
                    Number = s.Number,
                    Value = s.Value ,
                    AccountFromName = s.AccountFromName,
                    AccountFromNumber = s.AccountFromNumber,
                    AccountToName = s.AccountToName,
                    AccountToNumnber = s.AccountToNumnber,
                    AuthorizationTransferId = s.AuthorizationTransferId,
                    AuthorizationNumberFrom = s.AuthorizationNumberFrom,
                    //AuthorizationNumberTo = string.Join(", ", UnitOfWork.Authorizations.GetByYear(s.BaseAccountId , ApplicationUser.Year)
                    //                    .ToList().Select(a => a.AuthorizationNumber)),//s.AuthorizationDetailTo?.Authorization?.Number,
                    AuthorizationNumberTo = s.AuthorizationNumberTo,
                    Statement = s.Statement,
                    BaseAccountId = s.BaseAccountId,
                    BaseAccount = s.BaseAccount,
                    AccountFromFirstBalance = UnitOfWork.AuthorizationTransferDetails
                     .GetFirstBalaceToTransfer(s.AccountFromId, ApplicationUser.Year,s.AuthorizationTransferId),
                    AccountFromNowBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(s.AccountFromId , ApplicationUser.Year),
                    AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(s.AccountFromId , ApplicationUser.Year),
                    AccountToFirstBalance = UnitOfWork.AuthorizationTransferDetails
                     .GetFirstBalaceToTransfer(s.AccountToId , ApplicationUser.Year, s.AuthorizationTransferId),
                    AccountToNowBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(s.AccountToId
                    , ApplicationUser.Year),
                    AccountToSpentBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetSpentBalanceForAccount(s.AccountToId
                    , ApplicationUser.Year),
                });

            var g1 = grid.GroupBy(g => g.AccountFromName)
                .Select(s => new AuthorizationTransferReport
                {
                    AuthorizationNumberTo = s.First().AuthorizationNumberTo,
                    AuthorizationNumberFrom = s.First().AuthorizationNumberFrom,
                    AccountToName = s.First().AccountFromName,
                    AccountFromNumber = s.First().AccountFromNumber,
                    Number = s.First().Number,
                    AccountFromName = s.Key,
                    AccountFromFirstBalance = s.First().AccountFromFirstBalance,
                    AccountFromNowBalance = s.First().AccountFromNowBalance,
                    AccountFromSpentBalance = s.Select(j => j.Value).Sum(),
                    BaseAccount = s.First().BaseAccount,
                }).ToList();

            g1.AddRange(grid.GroupBy(g => g.AccountToName)
               .Select(s => new AuthorizationTransferReport
               {
                   AuthorizationNumberTo = s.First().AuthorizationNumberTo,
                   AuthorizationNumberFrom = s.First().AuthorizationNumberFrom,
                   AccountFromName = s.Key,
                   AccountFromNumber = s.First().AccountToNumnber,
                   Number = s.First().Number,
                   AccountFromFirstBalance = s.First().AccountToFirstBalance,
                   AccountFromNowBalance = s.First().AccountToNowBalance,
                   AccountToSpentBalance = s.Select(j => j.Value).Sum(),
                   BaseAccount = s.First().BaseAccount,
               }));

            model.ReportGrid = g1;
            //foreach (AuthorizationTransfer row in authorizationTransfers)
            //{
            //    var baseAccountId = row.BaseAuthorization?.BaseAccountId ?? 0;
            //    var baseAuthorization = GetBaseAuthorization(baseAccountId);
            //    var accountFromId = row.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0;
            //    var accountToId = row.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0;
            //    var authorizationFromId = row.AuthorizationDetailFrom?.Authorization?.AuthorizationId ?? 0;
            //    var authorizationToId = row.AuthorizationDetailFrom?.Authorization?.AuthorizationId ?? 0;

            //    var reportrow = new AuthorizationTransferReport
            //    {
            //        Date = row.Date.FormatToString(),
            //        Number = row.Number,
            //        Value = row.Value,
            //        AuthorizationTransferId = row.AuthorizationTransferId,
            //        Statement = row.Statement,
            //        BaseAccountId = baseAccountId,
            //        AccountFromFirstBalance = UnitOfWork.AuthorizationTransfers
            //         .GetFirstBalaceForAccount(accountFromId, authorizationFromId, ApplicationUser.Year).ToLyd(),
            //        AccountFromNowBalance = UnitOfWork.AuthorizationTransfers
            //        .GetNowBalaceForAccount(accountFromId, authorizationFromId, ApplicationUser.Year),
            //        AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
            //        .GetSpentBalanceForAccount(accountFromId, authorizationFromId, ApplicationUser.Year),
            //    };
            //    reportGRid.Add(reportrow);
            //}


            return model;
        }

        public void Refresh(AuthorizationTransferFormModel model)
        {
            if (model.BaseAccountId <= 0)
            {
                ModelState.AddError(m => model.BaseAccountId,
                    string.Format(SharedMessages.ShouldSelected, Models.Resources.Title.Door));

                Reset(model);
                return;
            }

            var baseAuthorization = GetBaseAuthorization(model.BaseAccountId);

            if (baseAuthorization == null)
            {
                ModelState.AddError(m => model.BaseAccountId, SharedMessages.NotExisted);
                Reset(model);
                return;
            }

            model.AccountsList = UnitOfWork.AccountingManuals
                .GetChildrenFromManual(model.BaseAccountId, true)
                .ToList();

            model.AuthorizationList = baseAuthorization.Authorizations
                .Where(a=>a.MonthFrom <= model.Date.ToDateTime().Month).ToList();

            if (model.DetailForm.AccountFromId > 0 && model.DetailForm.AuthorizationFromId > 0)
            {
                //model.AccountFromFirstBalance = UnitOfWork.AuthorizationTransfers
                //    .GetFirstBalaceForAccount(model.AccountFromId, model.AuthorizationFromId, ApplicationUser.Year);

                //model.AccountFromNowBalance = UnitOfWork.AuthorizationTransfers
                //    .GetNowBalaceForAccount(model.AccountFromId, model.AuthorizationFromId, ApplicationUser.Year);

                //model.AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
                //    .GetSpentBalanceForAccount(model.AccountFromId, model.AuthorizationFromId, ApplicationUser.Year);
                model.DetailForm.AccountFromFirstBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetFirstBalaceForAccount(model.DetailForm.AccountFromId, ApplicationUser.Year);

                model.DetailForm.AccountFromNowBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DetailForm.AccountFromId, ApplicationUser.Year);

                model.DetailForm.AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(model.DetailForm.AccountFromId, ApplicationUser.Year);
            }
            else
            {
                model.DetailForm.AccountFromFirstBalance = 0;
                model.DetailForm.AccountFromNowBalance = 0;
                model.DetailForm.AccountFromSpentBalance = 0;
            }

            if (model.DetailForm.AccountToId > 0 && model.DetailForm.AuthorizationToId > 0)
            {
                //model.AccountToFirstBalance = UnitOfWork.AuthorizationTransfers
                //    .GetFirstBalaceForAccount(model.AccountToId, model.AuthorizationToId, ApplicationUser.Year);

                //model.AccountToNowBalance = UnitOfWork.AuthorizationTransfers
                //    .GetNowBalaceForAccount(model.AccountToId, model.AuthorizationToId, ApplicationUser.Year);

                //model.AccountToSpentBalance = UnitOfWork.AuthorizationTransfers
                //    .GetSpentBalanceForAccount(model.AccountToId, model.AuthorizationToId, ApplicationUser.Year);

                model.DetailForm.AccountToFirstBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetFirstBalaceForAccount(model.DetailForm.AccountToId, ApplicationUser.Year);

                model.DetailForm.AccountToNowBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DetailForm.AccountToId, ApplicationUser.Year);

                model.DetailForm.AccountToSpentBalance = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(model.DetailForm.AccountToId, ApplicationUser.Year);
            }
            else
            {
                model.DetailForm.AccountToFirstBalance = 0;
                model.DetailForm.AccountToNowBalance = 0;
                model.DetailForm.AccountToSpentBalance = 0;
            }
            
        }

        private void Reset(AuthorizationTransferFormModel model)
        {
            model.AccountsList = new HashSet<AccountingManualListItem>();
            model.AuthorizationList = new HashSet<AuthorizationListItem>();
        }

        public bool Save(AuthorizationTransferFormModel model) => model.AuthorizationTransferId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(AuthorizationTransferFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AuthorizationTransfer_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model))
                return false;


            var baseAuthorization = GetBaseAuthorization(model.BaseAccountId);

            if (baseAuthorization == null)
                return ModelState.AddError(m => model.BaseAccountId, SharedMessages.NotExisted);

            var authorizationTransfer = AuthorizationTransfer.New()
                .RelatedTo(baseAuthorization)
                .InDate(model.Date.ToDateTime())
                .WithStatement(model.Statement)
                .WithNumber(model.Number)
                .FromAuthorizationDetail(null)
                .ToAuthorizationDetail(null)
                .WithValue(model.Value??0)
                .Build();

            var fromAuthorizationDetail = baseAuthorization.BaseAuthorizationDetails
                .SingleOrDefault(d => d.AccountId == model.DetailForm.AccountFromId)
                ?.AuthorizationDetails
                .SingleOrDefault(d => d.AuthorizationId == model.DetailForm.AuthorizationFromId);

            if (fromAuthorizationDetail == null)
                return ModelState.AddError(m => model.DetailForm.AccountFromId, SharedMessages.NotExisted);

            var toAuthorizationDetail = baseAuthorization.BaseAuthorizationDetails
                .SingleOrDefault(d => d.AccountId == model.DetailForm.AccountToId)
                ?.AuthorizationDetails
                .SingleOrDefault(d => d.AuthorizationId == model.DetailForm.AuthorizationToId);

            if (toAuthorizationDetail == null)
                return ModelState.AddError(m => model.DetailForm.AccountToId, SharedMessages.NotExisted);
            UnitOfWork.AuthorizationTransfers.Add(authorizationTransfer);

            authorizationTransfer.AuthorizationTransferDetails.Add(AuthorizationTransferDetail.New()
                .AuthorizationTransfer(authorizationTransfer)
                .RelatedTo(baseAuthorization)
                .FromAuthorizationDetail(fromAuthorizationDetail)
                .ToAuthorizationDetail(toAuthorizationDetail)
                .WithValue(model.DetailForm.Value)
                .Build());

            UnitOfWork.Complete(n => n.AuthorizationTransfer_Create);

            model.AuthorizationTransferId = authorizationTransfer.AuthorizationTransferId;
            Reload(model, authorizationTransfer);
            return SuccessCreate();
        }

        private bool Edit(AuthorizationTransferFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AuthorizationTransfer_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            var authorizationTransfer = UnitOfWork.AuthorizationTransfers.GetById(model.AuthorizationTransferId);
            
            var baseAuthorization = GetBaseAuthorization(model.BaseAccountId);

            if (baseAuthorization == null)
                return ModelState.AddError(m => model.BaseAccountId, SharedMessages.NotExisted);

            var fromAuthorizationDetail = baseAuthorization.BaseAuthorizationDetails
                .SingleOrDefault(d => d.AccountId == model.DetailForm.AccountFromId)
                ?.AuthorizationDetails
                .SingleOrDefault(d => d.AuthorizationId == model.DetailForm.AuthorizationFromId);

            if (fromAuthorizationDetail == null)
                return ModelState.AddError(m => model.AccountFromId, SharedMessages.NotExisted);

            var toAuthorizationDetail = baseAuthorization.BaseAuthorizationDetails
                .SingleOrDefault(d => d.AccountId == model.DetailForm.AccountToId)
                ?.AuthorizationDetails
                .SingleOrDefault(d => d.AuthorizationId == model.DetailForm.AuthorizationToId);

            if (toAuthorizationDetail == null)
                return ModelState.AddError(m => model.AccountToId, SharedMessages.NotExisted);

            var detail = authorizationTransfer.AuthorizationTransferDetails
                .FirstOrDefault(d => d.AuthorizationTransferDetailId == model.DetailForm.AuthorizationTransferDetailId);

            if (!IsValid(model, detail))
                return false;

            if (detail == null && model.DetailForm.AuthorizationTransferDetailId > 0)
                return Fail(RequestState.NotFound);

            if (!IsValid(model, detail))
                return false;

            authorizationTransfer.Modify()
                .Date(model.Date.ToDateTime())
                .Statement(model.Statement)
                .Confirm();

            if (detail == null)
                authorizationTransfer.AuthorizationTransferDetails.Add(AuthorizationTransferDetail.New()
                   .AuthorizationTransfer(authorizationTransfer)
                   .RelatedTo(baseAuthorization)
                   .FromAuthorizationDetail(fromAuthorizationDetail)
                   .ToAuthorizationDetail(toAuthorizationDetail)
                   .WithValue(model.DetailForm.Value)
                   .Build());
            else
                detail.Modify()
                    .AuthorizationDetailFrom(fromAuthorizationDetail)
                    .AuthorizationDetailTo(toAuthorizationDetail)
                    .Value(model.DetailForm.Value)
                    .Confirm();

            UnitOfWork.Complete(n => n.AuthorizationTransfer_Edit);

            Reload(model, authorizationTransfer);

            return SuccessEdit();
        }


        private bool IsValid(AuthorizationTransferFormModel model, AuthorizationTransferDetail authorizationTransferDetail = null)
        {
            //model.AccountFromFirstBalance = UnitOfWork.AuthorizationTransfers
            //    .GetFirstBalaceForAccount(model.AccountFromId, model.AuthorizationFromId, ApplicationUser.Year);

            //model.AccountFromNowBalance = UnitOfWork.AuthorizationTransfers
            //    .GetNowBalaceForAccount(model.AccountFromId, model.AuthorizationFromId, ApplicationUser.Year);

            //model.AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
            //    .GetSpentBalanceForAccount(model.AccountFromId, model.AuthorizationFromId, ApplicationUser.Year);
            model.DetailForm.AccountFromFirstBalance = UnitOfWork.AuthorizationTransfers
              .GetFirstBalaceForAccount(model.DetailForm.AccountFromId, ApplicationUser.Year);

            model.DetailForm.AccountFromNowBalance = UnitOfWork.AuthorizationTransfers
                .GetNowBalaceForAccount(model.DetailForm.AccountFromId, ApplicationUser.Year);

            model.DetailForm.AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
                .GetSpentBalanceForAccount(model.DetailForm.AccountFromId,  ApplicationUser.Year);

            if (authorizationTransferDetail != null)
                return model.DetailForm.Value <= model.DetailForm.AccountFromRemainingBalance + authorizationTransferDetail.Value
                    || ModelState.AddError(m => model.DetailForm.AccountFromId, Messages.AuthorizationNumberNoBalance);

            return model.DetailForm.Value <= model.DetailForm.AccountFromRemainingBalance
                || ModelState.AddError(m => model.DetailForm.AccountFromId, Messages.AuthorizationNumberNoBalance);

        }

        public bool SelectDetail(AuthorizationTransferFormModel model)
        {
            if (model.DetailForm.AuthorizationTransferDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var authorizationTransfer = UnitOfWork.AuthorizationTransfers.GetById(model.AuthorizationTransferId);

            if (authorizationTransfer == null)
                return Fail(RequestState.NotFound);

            model.AccountsList = UnitOfWork.AccountingManuals
               .GetChildrenFromManual(model.BaseAccountId, true)
               .ToList();

            model.AuthorizationList = GetBaseAuthorization(model.BaseAccountId).Authorizations
                .Where(a => a.MonthFrom <= model.Date.ToDateTime().Month).ToList();

            var detail = authorizationTransfer.AuthorizationTransferDetails.FirstOrDefault(
              d => d.AuthorizationTransferDetailId == model.DetailForm.AuthorizationTransferDetailId);

            model.DetailForm = new AuthorizationTransferDetailForm()
            {
                Value = detail.Value,
                AuthorizationFromId = detail.AuthorizationDetailFrom?.AuthorizationId??0,
                AccountFromId = detail.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0,
                AuthorizationToId = detail.AuthorizationDetailTo?.AuthorizationId ?? 0,
                AccountToId = detail.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0,

                 AuthorizationTransferDetailId = detail.AuthorizationTransferDetailId,

                 AccountFromFirstBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetFirstBalaceForAccount(detail.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId??0, ApplicationUser.Year),

                AccountFromNowBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(detail.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0, ApplicationUser.Year),

                 AccountFromSpentBalance = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(detail.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ?? 0, ApplicationUser.Year),

                 AccountToFirstBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetFirstBalaceForAccount(detail.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0, ApplicationUser.Year),

                 AccountToNowBalance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(detail.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0, ApplicationUser.Year),

                 AccountToSpentBalance = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(detail.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0, ApplicationUser.Year),

                DetailsGrid = authorizationTransfer.AuthorizationTransferDetails.ToGrid(),
            };
               
            return true;
        }

        public bool DeleteDetail(AuthorizationTransferFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AuthorizationTransfer_Delete))
                return Fail(RequestState.NoPermission);

            if (model.DetailForm.AuthorizationTransferDetailId <= 0 || model.AuthorizationTransferId <= 0)
                return Fail(RequestState.BadRequest);

            var transfare = UnitOfWork.AuthorizationTransfers.GetById(model.AuthorizationTransferId);

            if (transfare == null)
                return Fail(RequestState.NotFound);

            var detail = transfare.AuthorizationTransferDetails
                .FirstOrDefault(d => d.AuthorizationTransferDetailId == model.DetailForm.AuthorizationTransferDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            var accountToId = detail.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0;
            var authorizationToId = detail.AuthorizationDetailFrom?.Authorization?.AuthorizationId ?? 0;

            var accountToNowBalance = UnitOfWork.AuthorizationTransfers
                    .GetNowBalaceForAccount(accountToId, ApplicationUser.Year);

            var accountToSpentBalance = UnitOfWork.AuthorizationTransfers
                .GetSpentBalanceForAccount(accountToId,  ApplicationUser.Year);

            if (detail.Value > (accountToNowBalance - accountToSpentBalance))
                return Fail(Messages.AuthorizationNumberNoBalance);

            UnitOfWork.AuthorizationTransferDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.GovernmentCustody_Edit))
                return Fail(UnitOfWork.Message);

            Reload(model, transfare);

            return SuccessDelete();
        }

        private void Reload(AuthorizationTransferFormModel model, AuthorizationTransfer authorizationTransfer)
        {
            model.AuthorizationTransferId = authorizationTransfer.AuthorizationTransferId;
            model.DetailForm = new AuthorizationTransferDetailForm()
            {

                DetailsGrid = authorizationTransfer.AuthorizationTransferDetails.ToGrid(),
            };
        }

        public bool Delete(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.AuthorizationTransfer_Delete))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var authorizationTransfer = UnitOfWork.AuthorizationTransfers.GetById(id);

            if (authorizationTransfer == null)
                return Fail(RequestState.NotFound);

            var accountToId = authorizationTransfer.AuthorizationDetailTo?.BaseAuthorizationDetail?.AccountId ?? 0;
            var authorizationToId = authorizationTransfer.AuthorizationDetailFrom?.Authorization?.AuthorizationId ?? 0;

            var accountToSpentBalance = UnitOfWork.AuthorizationTransfers
                .GetSpentBalanceForAccount(accountToId,  ApplicationUser.Year);

            //if (authorizationTransfer.Value >= accountToSpentBalance)
            //    return Fail(Messages.AuthorizationNumberNoBalance);

            if (authorizationTransfer.AuthorizationTransferDetails.Any())
                return Fail(Messages.AuthorizationNumberNoBalance);

            UnitOfWork.AuthorizationTransfers.Remove(authorizationTransfer);

            return UnitOfWork.TryComplete(n => n.AuthorizationTransfer_Delete) ? SuccessDelete() : Fail(UnitOfWork.Message);
        }
    }
}