using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Domain.GovernmentCustodyFactory;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;
using System;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class GovernmentCustodyBusiness : Business, IGovernmentCustodyBusiness
    {
        internal GovernmentCustodyBusiness(Accounting accounting) : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.GovernmentCustody && permission;

        public GovernmentCustodyIndexModel Index()
        {
            if (!HavePermission())
                return Null<GovernmentCustodyIndexModel>(RequestState.NoPermission);

            return new GovernmentCustodyIndexModel()
            {
                CanClose = ApplicationUser.Permissions.GovernmentCustody_Close,
                CanCreate = ApplicationUser.Permissions.GovernmentCustody_Create,
                CanDelete = ApplicationUser.Permissions.GovernmentCustody_Delete,
                CanEdit = ApplicationUser.Permissions.GovernmentCustody_Edit,
                CustodyGrid = UnitOfWork.GovernmentCustodies.GetCustodies(false).ToGrid(),
            };
        }

        public GovernmentCustodyIndexModel Index(PaymentMethod paymentMethod)
        {
            if (!HavePermission())
                return Null<GovernmentCustodyIndexModel>(RequestState.NoPermission);

            return new GovernmentCustodyIndexModel()
            {
                CanClose = ApplicationUser.Permissions.GovernmentCustody_Close,
                CanCreate = ApplicationUser.Permissions.GovernmentCustody_Create,
                CanDelete = ApplicationUser.Permissions.GovernmentCustody_Delete,
                CanEdit = ApplicationUser.Permissions.GovernmentCustody_Edit,
                CustodyGrid = UnitOfWork.GovernmentCustodies.GetCustodies(false, paymentMethod).ToGrid(),
            };
        }

        public GovernmentCustodyFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentCustody_Create))
                return Null<GovernmentCustodyFormModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            return new GovernmentCustodyFormModel()
            {
                CanSubmit = true,
                CanClose = false,
                CanChangeBondSequence = ApplicationUser.Permissions.GovernmentBill_ChangeSequence,
                Number = UnitOfWork.GovernmentBills.GetMaxNumber(),
                Date = ApplicationUser.NowDate.FormatToString(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                AccountingManualList = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                Division = CompanyInfo.DivisonInGovernment,
                Branch = CompanyInfo.LongName,
                PaymentMethod = PaymentMethod.Bond,
                CreditForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
                CustodyType = CustodyType.Close,
                CustodyManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Custodies).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
            };
        }

        public GovernmentCustodyFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<GovernmentCustodyFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<GovernmentCustodyFormModel>(RequestState.BadRequest);

            var governmentCustody = UnitOfWork.GovernmentCustodies.GetWithDetailsById(id);

            if (governmentCustody == null)
                return Null<GovernmentCustodyFormModel>(RequestState.NotFound);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            //var grandManualId = governmentCustody.FakeAccountId != null && governmentCustody.FakeAccountId > 0
            //        ? UnitOfWork.AccountingManuals
            //            .GetGrandManualByChildId(governmentCustody.FakeAccountId.Value)?.AccountingManualId ?? 0
            //        : 0;
            var grandManualId = governmentCustody.GovernmentCustodyDetails.Select(e => e.DebtAccountId) != null
              ? UnitOfWork.AccountingManuals
              .GetGrandManualByChildId(Convert.ToInt32(governmentCustody.GovernmentCustodyDetails.FirstOrDefault().DebtAccountId))?.AccountingManualId ?? 0 : 0;



            var banksOrTreasuriesId = governmentCustody.PaymentMethod == PaymentMethod.Bond
                ? Settings.Banks
                : Settings.Treasuries;

            return new GovernmentCustodyFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.GovernmentBill_Edit && !governmentCustody.IsClosed,
                CanClose = ApplicationUser.Permissions.GovernmentBill_Close && !governmentCustody.IsClosed,
                Number = governmentCustody.Number,
                Date = governmentCustody.Date.FormatToString(),
                GrandManualId = grandManualId,
                AccountingManualList = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                BondNumber = governmentCustody.BondNumber,
                CustodyId = governmentCustody.GovernmentCustodyId,
                Receiver = governmentCustody.Receiver,
                CanReopen = ApplicationUser.Permissions.ClosedBill_Reopen && governmentCustody.IsClosed,
                CanDeport = ApplicationUser.Permissions.ClosedBill_Deport && governmentCustody.IsClosed,
                CanChangeBondSequence = ApplicationUser.Permissions.GovernmentBill_ChangeSequence,
                BondBeginSequence = governmentCustody.CreditAccount?.AsBank().BondBeginSequence,
                BondEndSequence = governmentCustody.CreditAccount?.AsBank().BondEndSequence,
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                CostCenterId = governmentCustody.CostCenterId,
                RecordNumber = governmentCustody.RecordNumber,
                Division = CompanyInfo.DivisonInGovernment,
                Branch = CompanyInfo.LongName,
                PaymentMethod = governmentCustody.PaymentMethod,
                Statement = governmentCustody.Statement,
                FundBook = governmentCustody.FundBook,
                CreditForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(banksOrTreasuriesId).ToGrid(),
                    AccountingManualId = governmentCustody.CreditAccountId ?? 0,
                    Net =
                        UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(governmentCustody.CreditAccountId ?? 0)?.Net ?? 0,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
                CustodyType = governmentCustody.Type,
                DetailForm =
                {
                    DetailsGrid = governmentCustody.GovernmentCustodyDetails.ToGrid(UnitOfWork.AuthorizationTransfers),
                },
                CustodyManualForm =
                {
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                    AccountingManualId = governmentCustody.CustodyAccountId,
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Custodies).ToGrid(),
                    Net = UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(governmentCustody.CustodyAccountId).Net
                },
                FakeManualForm =
                {
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                    AccountingManualId = governmentCustody.FakeAccountId ?? 0,
                    Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                },
                EntryGrid = governmentCustody.ToEntryGrid(UnitOfWork.AuthorizationTransfers),
                ImageIds = UnitOfWork.GovernmentCustodies.GetCustodyImagesIds(id).AsIList()
            };
        }

        public void Refresh(GovernmentCustodyFormModel model, bool accountingManualChanged = false)
        {
            int bankOrTreasuryId;
            bankOrTreasuryId = model.PaymentMethod == PaymentMethod.Bond ? Settings.Banks : Settings.Treasuries;

            model.CreditForm.Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(bankOrTreasuryId).ToGrid();

            if (model.CreditAccountId > 0)
            {
                model.CreditForm.Net = UnitOfWork.AccountingManuals
                    .GetTreasuryAndBankBalance(model.CreditAccountId)?.Net ?? 0;
                model.FundBook = UnitOfWork.GovernmentCustodies.GetMaxFundBook(model.CreditAccountId);
            }
            else
            {
                model.CreditForm.Net = 0;
                model.FundBook = null;
            }

            model.CustodyManualForm.Net = model.CustodyAccountingManualId > 0
                ? UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(model.CustodyAccountingManualId).Net
                : 0;

            if (model.GrandManualId != null && model.GrandManualId > 0)
            {
                model.FakeManualForm = new AccountingManualForm()
                {
                    Grid = UnitOfWork.AccountingManuals.GetChildrenFromManual(model.GrandManualId.Value).ToGrid(),
                    AccountingManualId = model.FakeManualForm.AccountingManualId,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                };
            }
            else
            {
                model.FakeManualForm = new AccountingManualForm();
            }


            if (model.DetailForm.GrandManualId > 0)
            {
                model.DetailForm.DebtManualForm = new AccountingManualForm()
                {
                    Grid = UnitOfWork.AccountingManuals.GetChildrenFromManual(model.DetailForm.GrandManualId??0).ToGrid(),
                    AccountingManualId = model.DetailForm.DebtManualForm.AccountingManualId,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                };
                model.DetailForm.AuthorizationList =
                    UnitOfWork.Authorizations.GetByYear(model.DetailForm.GrandManualId??0, ApplicationUser.Year).ToList();
            }
            else
            {
                model.DetailForm.DebtManualForm = new AccountingManualForm();
                model.DetailForm.AuthorizationList = new HashSet<AuthorizationListItem>();
            }


            if (model.DetailForm.AuthorizationId != null && model.DetailForm.AuthorizationId > 0 && model.DetailForm.DebtAccountingManualId > 0)
            {
                model.DetailForm.TotalAuthorizedAmount = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId
                    , ApplicationUser.Year, model.Date.ToDateTime());

                model.DetailForm.TotalAuthorizationsToDate = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(model.DetailForm.DebtAccountingManualId,
                        ApplicationUser.Year,
                        model.Date.ToDateTime());

                if (model.DetailForm.TotalAuthorizedAmount == 0)
                    ModelState.AddError(m => model.DetailForm.DebtAccountingManualId, Messages.NoAuthorizationForThisAccount);
            }
            else
            {
                model.DetailForm.TotalAuthorizedAmount = 0;
                model.DetailForm.TotalAuthorizationsToDate = 0;
            }

            ////////////////////

            model.CanChangeBondSequence = ApplicationUser.Permissions.GovernmentBill_ChangeSequence;

            if (model.PaymentMethod == PaymentMethod.Cash)
                return;

            var accountingManual = model.CreditAccountId > 0
                ? UnitOfWork.AccountingManuals.Find(model.CreditAccountId)
                : null;

            if (accountingManualChanged && accountingManual != null)
            {
                model.BondBeginSequence = accountingManual.AsBank().BondBeginSequence;
                model.BondEndSequence = accountingManual.AsBank().BondEndSequence;
                model.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.CreditAccountId);

                if (model.BondNumber < model.BondBeginSequence || model.BondNumber > model.BondEndSequence)
                    ModelState.AddError(m => model.BondNumber, Messages.BondNumberOutOfRange);
            }
        }

        public bool Save(GovernmentCustodyFormModel model) => model.CustodyId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(GovernmentCustodyFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentCustody_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!ApplicationUser.Permissions.GovernmentCustody_EditDate)
                model.Date = ApplicationUser.NowDate.FormatToString();

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (LimitExceeded(UnitOfWork.GovernmentCustodies))
                return false;

            if (!IsValid(model))
                return false;

            IReceiverHolder builder;

            if (model.CustodyType == CustodyType.Close)
            {
                builder = GovernmentCustody.New()
                    .Close();
            }
            else
            {
                var maxFundBook = UnitOfWork.GovernmentCustodies.GetMaxFundBook(model.CreditAccountId);

                var typeHolder = GovernmentCustody.New()
                    .Recover()
                    .WithCreditAccount(model.CreditAccountId);

                if (model.PaymentMethod == PaymentMethod.Bond)
                {
                    long bondNumber;
                    if (!BondNumberValidate(model, null, out bondNumber))
                        return false;

                    builder = typeHolder.BillBond()
                        .WithBondNumber(bondNumber)
                        .InFundBook(maxFundBook);
                }
                else
                {
                    builder = typeHolder.BillCash();
                }
            }

            var governmentCustody = builder.WithReceiver(model.Receiver)
                .WithStatement(model.Statement)
                .WithNumber(UnitOfWork.GovernmentBills.GetMaxNumber())
                .WithDate(model.Date.ToDateTime())
                .WithRecordNumber(model.RecordNumber)
                .WithCostCenterId(model.CostCenterId)
                .WithCustodyAccountId(model.CustodyAccountingManualId)
                //.WithFakeAccountId(model.FakeAccountingManualId)
                .Biuld();

            governmentCustody.GovernmentCustodyDetails.Add(GovernmentCustodyDetail.New()
                .RelatedToGovernmentCustody(governmentCustody)
                .WithDebtAccountId(model.DetailForm.DebtAccountingManualId)
                .WithAuthorizationId(model.DetailForm.AuthorizationId)
                .WithValue(model.DetailForm.Value)
                .WithNote(model.DetailForm.Notes)
                .Build());

            SaveImages(model, governmentCustody);

            UnitOfWork.GovernmentCustodies.Add(governmentCustody);

            UnitOfWork.Complete(n => n.GovernmentCustody_Create);

            Reload(model, governmentCustody);

            return SuccessCreate();
        }

        private bool Edit(GovernmentCustodyFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentCustody_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            var governmentCustody = UnitOfWork.GovernmentCustodies.GetWithDetailsById(model.CustodyId);

            if (governmentCustody == null)
                return Fail(RequestState.NotFound);

            if (governmentCustody.IsClosed)
                return Fail(Messages.CannotEditClosedBill);

            var detail = governmentCustody.GovernmentCustodyDetails
                .FirstOrDefault(d => d.GovernmentCustodyDetailId == model.DetailForm.GovernmentCustodyDetailId);

            if (detail == null && model.DetailForm.GovernmentCustodyDetailId > 0)
                return Fail(RequestState.NotFound);

            if (!IsValid(model, detail))
                return false;

            var modifier = governmentCustody.Modify();

            if (model.CustodyType == CustodyType.Recover)
            {
                var maxFundBook = UnitOfWork.GovernmentCustodies.GetMaxFundBook(model.CreditAccountId);

                if (model.PaymentMethod == PaymentMethod.Bond)
                {
                    if (ApplicationUser.Permissions.GovernmentCustody_ChangeSequence)
                    {
                        long bondNumber;              
                        if (!BondNumberValidate(model, governmentCustody, out bondNumber))
                            return false;
                        var NewBondNumber = model.NewBondNumber ?? model.BondNumber ??0 ;
                        modifier.BondRecover(model.CreditAccountId, NewBondNumber, maxFundBook);
                    }
                }
                else
                {
                    modifier.CashRecover(model.CreditAccountId, maxFundBook);
                }
            }
            else
            {
                modifier.Close();
            }


            modifier.CostCenter(model.CostCenterId)
                .Date(model.Date.ToDateTime())
                .Receiver(model.Receiver)
                .Statement(model.Statement)
                .CustodyAccount(model.CustodyAccountingManualId)
                /*.FakeAccount(model.FakeAccountingManualId)*/;

            if (ApplicationUser.Permissions.GovernmentCustody_EditDate)
                modifier.Date(model.Date.ToDateTime());

            modifier.Confirm();

            if(model.DetailForm.GrandManualId > 0 && model.DetailForm.DebtAccountingManualId > 0)
            if (detail == null )
                governmentCustody.GovernmentCustodyDetails.Add(GovernmentCustodyDetail.New()
                    .RelatedToGovernmentCustody(governmentCustody)
                    .WithDebtAccountId(model.DetailForm.DebtAccountingManualId)
                    .WithAuthorizationId(model.DetailForm.AuthorizationId)
                    .WithValue(model.DetailForm.Value)
                    .WithNote(model.DetailForm.Notes)
                    .Build());
            else
                detail.Modify()
                    .Value(model.DetailForm.Value)
                    .Authorization(model.DetailForm.AuthorizationId)
                    .DebtAccount(model.DetailForm.DebtAccountingManualId)
                    .Note(model.DetailForm.Notes)
                    .Confirm();

            SaveImages(model, governmentCustody);

            UnitOfWork.Complete(n => n.GovernmentCustody_Edit);

            Reload(model, governmentCustody);

            return SuccessEdit();
        }

        private bool BondNumberValidate(GovernmentCustodyFormModel model, GovernmentCustody governmentCustody, out long bondNumber)
        {
            if (ApplicationUser.Permissions.GovernmentCustody_ChangeSequence)
            {
                bondNumber = model.BondNumber.GetValueOrDefault();

                if (bondNumber <= 0)
                    return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);

                if (governmentCustody == null)
                {
                    var nextBondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.CreditAccountId);

                    // next bond number is not used at all and will remain empty , notify about making it canceled ...
                    if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) && bondNumber > nextBondNumber &&
                        model.Confirm == false)
                    {
                        model.Confirm = true;
                        return ModelState.AddError(m => model.BondNumber,
                            string.Format(Messages.BondNumberSequenceInterrupted, nextBondNumber));
                    }

                    // next bond number is not used at all and will remain empty , make it canceled ...
                    if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) && bondNumber > nextBondNumber &&
                        model.Confirm)
                    {
                        // GovernmentCustody  خطا تجلب قيمة واحدة المفروض تجمع كل قيمة التي في 
                        // على حسب كل عهدة value


                        model.Confirm = true;
                        UnitOfWork.CanceledBonds.Add(CanceledBondes.New(nextBondNumber.ToString(), model.CreditAccountId,
                            model.Date.ToDateTime(),model.DetailForm.Value, model.Receiver, model.Note/*,ApplicationUser.Id,DateTime.Now*/));
                    }
                }
                else
                {
                    var newbondnumber = model.NewBondNumber ?? 0;
                    if (newbondnumber != governmentCustody.BondNumber && newbondnumber != 0)
                        UnitOfWork.CanceledBonds.Add(CanceledBondes.New(governmentCustody.BondNumber?.ToString(),
                            model.CreditAccountId, model.Date.ToDateTime(), model.DetailForm.Value, model.Receiver, model.Note/*, ApplicationUser.Id, DateTime.Now*/));
                       // return ModelState.AddError(m => model.BondNumber,
                         //   string.Format(Messages.BondNumberSequenceInterrupted, governmentCustody.BondNumber));
                    // GovernmentCustody  خطا تجلب قيمة واحدة المفروض تجمع كل قيمة التي في 
                    // على حسب كل عهدة value
                   // if (model.BondNumber != governmentCustody.BondNumber && model.Confirm)
                }
            }
            else
            {
                bondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.CreditAccountId);

                if (bondNumber == 0)
                    return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);
            }

            if (model.CustodyId > 0)
            {
                if (UnitOfWork.GovernmentCustodies.BondNumberExisted(bondNumber, model.CustodyId))
                    return ModelState.AddError(m => model.BondNumber, Messages.BondNumberUsed);
            }
            else
            {
                if (UnitOfWork.BankReconciliations.BondNumberExisted(bondNumber))
                    return ModelState.AddError(m => model.BondNumber, Messages.BondNumberUsed);
            }

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.CreditAccountId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.CreditAccountId, Messages.AccountingManualNotFound);

            if (bondNumber < accountingManual.BondBeginSequence || bondNumber > accountingManual.BondEndSequence)
                return ModelState.AddError(m => model.BondNumber, Messages.BondNumberOutOfRange);

            var canceledBond = UnitOfWork.CanceledBonds.GetByBondNumber(bondNumber.ToString());

            if (canceledBond != null && model.Confirm == false)
            {
                model.Confirm = true;
                return ModelState.AddError(m => model.BondNumber, Messages.BondNumberIsCanceled);
            }

            if (canceledBond != null && model.Confirm)
                UnitOfWork.CanceledBonds.Remove(canceledBond);

            model.Confirm = false;
            return true;
        }

        private bool IsValid(GovernmentCustodyFormModel model, GovernmentCustodyDetail detail = null)
        {
            if (
                !UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.CustodyAccountingManualId,
                    Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.CustodyAccountingManualId,
                    Messages.AnalyticalAccountShouldSelected + ", " + Models.Resources.Title.CustodyToAccount);

            if (model.CustodyType == CustodyType.Recover)
                if (
                    !UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.CreditAccountId,
                        Settings.SingleAnalyticalLevel))
                    return ModelState.AddError(m => model.CreditAccountId,
                        Messages.AnalyticalAccountShouldSelected + ", " + Models.Resources.Title.CreditAccount);

            if (model.DetailForm.DebtAccountingManualId > 1 &&
                !UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.DetailForm.DebtAccountingManualId,
                    Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.DetailForm.DebtAccountingManualId,
                    Messages.AnalyticalAccountShouldSelected + ", " + Models.Resources.Title.DebtAccount);

            if (model.DetailForm.AuthorizationId == null)
                return true;

            decimal balance;
            decimal totalbalance;
            decimal spent;
            decimal left;

            if (detail != null &&
                detail.DebtAccountId == model.DetailForm.DebtAccountingManualId &&
                detail.AuthorizationId == model.DetailForm.AuthorizationId)
            {
                balance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId,
                        model.DetailForm.AuthorizationId.Value,
                        ApplicationUser.Year, model.Date.ToDateTime());

                totalbalance = UnitOfWork.AuthorizationTransferDetails
               .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId,
                   ApplicationUser.Year);

                spent = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(model.DetailForm.DebtAccountingManualId,
                        ApplicationUser.Year, model.Date.ToDateTime()) - detail.Value;

                left = totalbalance - spent;

                if (model.DetailForm.Value > left)
                    return ModelState.AddError(m => model.DetailForm.AuthorizationId,
                        Messages.AuthorizationNumberNoBalance);

                balance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId,
                        model.DetailForm.AuthorizationId.Value,
                        ApplicationUser.Year);

                totalbalance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId,
                        ApplicationUser.Year);

                spent = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(model.DetailForm.DebtAccountingManualId,
                        ApplicationUser.Year) - detail.Value;

                left = totalbalance - spent;

                return model.DetailForm.Value <= left || ModelState.AddError(m => model.DetailForm.AuthorizationId,
                    Messages.AuthorizationNumberNoBalance);
            }

            balance = UnitOfWork.AuthorizationTransferDetails
                .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId, model.DetailForm.AuthorizationId.Value
                    , ApplicationUser.Year, model.Date.ToDateTime());

            spent = UnitOfWork.AuthorizationTransfers
                .GetSpentBalanceForAccount(model.DetailForm.DebtAccountingManualId,
                    model.DetailForm.AuthorizationId.Value,
                    ApplicationUser.Year, model.Date.ToDateTime());

            left = balance - spent;

            if (model.DetailForm.Value > left)
                return ModelState.AddError(m => model.DetailForm.AuthorizationId, Messages.AuthorizationNumberNoBalance);

            balance = UnitOfWork.AuthorizationTransferDetails
                .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId, model.DetailForm.AuthorizationId.Value
                    , ApplicationUser.Year);

            spent = UnitOfWork.AuthorizationTransfers
                .GetSpentBalanceForAccount(model.DetailForm.DebtAccountingManualId,
                    model.DetailForm.AuthorizationId.Value,
                    ApplicationUser.Year);

            left = balance - spent;

            return model.DetailForm.Value <= left || ModelState.AddError(m => model.DetailForm.AuthorizationId, Messages.AuthorizationNumberNoBalance);
        }


        public bool SelectDetail(GovernmentCustodyFormModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (model.CustodyId <= 0 || model.DetailForm.GovernmentCustodyDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var governmentCustody = UnitOfWork.GovernmentCustodies.GetWithDetailsById(model.CustodyId);

            if (governmentCustody == null)
                return Fail(RequestState.NotFound);

            var detail = governmentCustody.GovernmentCustodyDetails.FirstOrDefault(
                d => d.GovernmentCustodyDetailId == model.DetailForm.GovernmentCustodyDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            var grandManualId = UnitOfWork.AccountingManuals
                .GetGrandManualByChildId(detail.DebtAccountId)?.AccountingManualId ?? 0;

            model.DetailForm = new GovernmentCustodyDetailForm()
            {
                GovernmentCustodyDetailId = detail.GovernmentCustodyDetailId,
                Value = detail.Value,
                AuthorizationId = detail.AuthorizationId,
                Notes = detail.Note,
                AuthorizationList = UnitOfWork.Authorizations.GetByYear(grandManualId, ApplicationUser.Year).ToList(),
                TotalAuthorizedAmount = detail.AuthorizationId != null
                    ? UnitOfWork.AuthorizationTransferDetails
                        .GetNowBalaceForAccount(detail.DebtAccountId,
                            ApplicationUser.Year, detail.GovernmentCustody.Date)
                    : 0,
                TotalAuthorizationsToDate = detail.AuthorizationId != null
                    ? UnitOfWork.AuthorizationTransfers
                        .GetSpentBalanceForAccount(detail.DebtAccountId, 
                            ApplicationUser.Year,
                            detail.GovernmentCustody.Date)
                    : 0,
                GrandManualId = grandManualId,
                DebtManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(grandManualId).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                    AccountingManualId = detail.DebtAccountId,
                },
                DetailsGrid = governmentCustody.GovernmentCustodyDetails.ToGrid(UnitOfWork .AuthorizationTransfers),
            };

            return true;
        }

        public bool DeleteDtail(GovernmentCustodyFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentCustody_Edit))
                return Fail(RequestState.NoPermission);

            if (model.CustodyId <= 0 || model.DetailForm.GovernmentCustodyDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var governmentCustody = UnitOfWork.GovernmentCustodies.GetWithDetailsById(model.CustodyId);

            if (governmentCustody == null)
                return Fail(RequestState.NotFound);

            var detail = governmentCustody.GovernmentCustodyDetails.FirstOrDefault(
                d => d.GovernmentCustodyDetailId == model.DetailForm.GovernmentCustodyDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.GovernmentCustodyDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.GovernmentCustody_Edit))
                return Fail(UnitOfWork.Message);

            Reload(model, governmentCustody);

            return SuccessDelete();
        }

        public bool Delete(GovernmentCustodyFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentCustody_Delete))
                return Fail(RequestState.NoPermission);

            if (model.CustodyId <= 0)
                return Fail(RequestState.BadRequest);

            var governmentCustody = UnitOfWork.GovernmentCustodies.Find(model.CustodyId);

            if (governmentCustody == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.GovernmentCustodies.Remove(governmentCustody);

            return UnitOfWork.TryComplete(n => n.GovernmentCustody_Delete) ? SuccessDelete() : Fail(UnitOfWork.Message);
        }

        public bool Close(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentCustody_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentCustody = UnitOfWork.GovernmentCustodies.GetWithDetailsById(id);

            if (governmentCustody == null)
                return Fail(RequestState.NotFound);

            if (governmentCustody.IsClosed)
                return false;

            governmentCustody.Close(UnitOfWork.Entries.GetMaxNumber(governmentCustody.Date));

            UnitOfWork.Complete(n => n.GovernmentCustody_Close);

            return true;
        }

        public bool Close(GovernmentCustodyFormModel model)
            => Close(model.CustodyId) ? Success(Messages.SuccessClose) : Fail(Messages.ErrorClose);

        public bool Reopen(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedCustody_Reopen))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentCustody = UnitOfWork.GovernmentCustodies.GetWithDetailsById(id);

            if (governmentCustody == null)
                return Fail(RequestState.NotFound);

            if (!governmentCustody.IsClosed)
                return false;

            long? entryId;
            governmentCustody.Reopen(out entryId);

            var entry = UnitOfWork.Entries.Find(entryId);

            if (entry != null)
                UnitOfWork.Entries.Remove(entry);

            UnitOfWork.Complete(n => n.ClosedCustody_Reopen);

            return true;
        }

        public bool Reopen(GovernmentCustodyFormModel model)
            => Reopen(model.CustodyId) ? Success(Messages.SuccessOpened) : Fail(Messages.ErrorOpen);

        public bool Deport(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedCustody_Deport))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentCustody = UnitOfWork.GovernmentCustodies.GetWithDetailsById(id);

            if (governmentCustody == null)
                return Fail(RequestState.NotFound);

            if (!governmentCustody.Entry.TryDeport())
                return false;

            UnitOfWork.Complete(n => n.ClosedCustody_Deport);

            return true;
        }

        public bool Deport(GovernmentCustodyFormModel model)
            => Deport(model.CustodyId) ? Success(Messages.SucceedDeport) : Fail(Messages.FailedDeport);

        public bool UpdateBondSequence(GovernmentCustodyFormModel model)
        {
            if (!model.BondSequenceAreValid(ModelState) || model.CreditAccountId <= 0)
                return false;

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.CreditAccountId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.CreditAccountId, Messages.AccountingManualNotFound);

            accountingManual.AsBank().Set(model.BondBeginSequence ?? 0, model.BondEndSequence ?? 0);

            UnitOfWork.Complete(n => n.GovernmentCustody_ChangeSequence);

            model.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(accountingManual.AccountingManualId);

            return Success(Messages.BondSequenceUpdated);
        }


        private void Reload(GovernmentCustodyFormModel model, GovernmentCustody governmentCustody)
        {
            model.CustodyId = governmentCustody.GovernmentCustodyId;
            model.DetailForm = new GovernmentCustodyDetailForm()
            {
               
                DetailsGrid = governmentCustody.GovernmentCustodyDetails.ToGrid(UnitOfWork.AuthorizationTransfers)
            };
            model.ImageIds = UnitOfWork.GovernmentCustodies
                .GetCustodyImagesIds(model.CustodyId)
                .ToList();
        }

        public CustodyReportModel Report()
        {
            if (!HavePermission(ApplicationUser.Permissions.Custody))
                return Null<CustodyReportModel>(RequestState.NoPermission);

            return new CustodyReportModel()
            {
                CustodyReportGrid = UnitOfWork.GovernmentCustodies.GetByDate(ApplicationUser.BeginOfMonth, ApplicationUser.NowDate)
                .Select(b => new CustodyReportGridRow()
                {
                    Date = b.Date.FormatToString(),
                    CustodyId = b.GovernmentCustodyId,
                    Number = b.Number,
                    ToAccountingManualName = b.CustodyAccount?.Name,
                    ToAccountingManualNumber = b.CustodyAccount?.Number,
                    DetailGrid = b.GovernmentCustodyDetails.Select(d => new CustodyDetailGridRow()
                    {
                        CostCenterName = b.CostCenter?.Name,
                        Value = d.Value,
                        ExchangeRate = 1,
                        DocumentNumber = b.Number.ToString(),
                        Notes = d.Note,
                        FromAccountingManualName = d.DebtAccount?.Name,
                        FromAccountingManualNumber = d.DebtAccount?.Number,
                        CustodyDetailId = d.GovernmentCustodyDetailId,
                    })
                })
            };
        }

        public bool Report(CustodyReportModel model) => true;

        private static void SaveImages(GovernmentCustodyFormModel model, GovernmentCustody governmentCustody)
        {
            foreach (var savedImage in model.SavedImages)
            {
                var image = GovernmentCustodyImage.New(governmentCustody, savedImage);
                governmentCustody.GovernmentCustodyImages.Add(image);
            }
            model.SavedImages = new List<byte[]>();
        }

        public byte[] LoadImage(long governmentCustodyImageId)
        {
            if (!HavePermission())
                return Null<byte[]>(RequestState.NoPermission);

            if (governmentCustodyImageId <= 0)
                return Null<byte[]>(RequestState.BadRequest);

            var image = UnitOfWork.GovernmentCustodies.LoadImage(governmentCustodyImageId);

            return image ?? Null<byte[]>(RequestState.NotFound);
        }

        public bool DeleteImage(long governmentCustodyImageId)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (governmentCustodyImageId <= 0)
                return Fail(RequestState.BadRequest);

            UnitOfWork.GovernmentCustodies.RemoveImage(governmentCustodyImageId);
            UnitOfWork.Complete(n => n.GovernmentCustody_Edit);
            return true;
        }
    }
}