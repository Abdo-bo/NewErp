using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Domain.GovernmentBillFactory;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;
using System;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public class GovernmentBillBusiness : Business, IGovernmentBillBusiness
    {
        internal GovernmentBillBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.GovernmentBill && Settings.GovernmentShapeBill && permission;

        public GovernmentBillIndexModel Index()
        {
            if (!HavePermission())
                return Null<GovernmentBillIndexModel>(RequestState.NoPermission);
            var year = ApplicationUser.Year;
            return new GovernmentBillIndexModel()
            {
                BillGrid = UnitOfWork.GovernmentBills.GetBills(false, year).ToGrid(),
                CanCreate = ApplicationUser.Permissions.GovernmentBill_Create,
                CanEdit = ApplicationUser.Permissions.GovernmentBill_Edit,
                CanDelete = ApplicationUser.Permissions.GovernmentBill_Delete,
                CanClose = ApplicationUser.Permissions.GovernmentBill_Close,
            };
        }

        public GovernmentBillIndexModel Index(PaymentMethod paymentMethod)
        {
            if (!HavePermission())
                return Null<GovernmentBillIndexModel>(RequestState.NoPermission);
            var year = ApplicationUser.Year;
            return new GovernmentBillIndexModel()
            {
                BillGrid = UnitOfWork.GovernmentBills.GetBills(false, paymentMethod, year).ToGrid(),
                CanCreate = ApplicationUser.Permissions.GovernmentBill_Create,
                CanEdit = ApplicationUser.Permissions.GovernmentBill_Edit,
                CanDelete = ApplicationUser.Permissions.GovernmentBill_Delete,
                CanClose = ApplicationUser.Permissions.GovernmentBill_Close,
            };
        }

        public GovernmentBillIndexModel SalariesBillIndex()
        {
            if (!HavePermission())
                return Null<GovernmentBillIndexModel>(RequestState.NoPermission);
            var year = ApplicationUser.Year;
            return new GovernmentBillIndexModel()
            {
                SalariesBillGrid = UnitOfWork.GovernmentBills.GetSalariesBills(year).ToGrid(),
                CanApproval = ApplicationUser.Permissions.GovernmentSalariesBill_Approve,
                CanDelete = ApplicationUser.Permissions.GovernmentSalariesBill_Delete,
            };
        }
        public GovernmentBillFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBill_Create))
                return Null<GovernmentBillFormModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();
            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(0);
            // var FundBookAsString = UnitOfWork.GovernmentBills.GetMaxFundBook(DateTime.Now);
            return new GovernmentBillFormModel()
            {
                CanSubmit = true,
                CanClose = false,
                CanChangeBondSequence = ApplicationUser.Permissions.GovernmentBill_ChangeSequence,
                Number = UnitOfWork.GovernmentBills.GetMaxNumber2(DateTime.Now),
                Date = ApplicationUser.NowDate.FormatToString(),

                // BondDate = ApplicationUser.NowDate.FormatToString(),// need to get the data from GovernmentBill Table

                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                AccountingManualList = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                Division = CompanyInfo.DivisonInGovernment,
                Branch = CompanyInfo.LongName,
                // add by ali alherbade 3-7-2019
                GovernmentBill_AdminApproval = ApplicationUser.Permissions.GovernmentBill_AdminApproval,// صلاحية اعتماد المدير
                GovernmentBill_ReferencesApproval = ApplicationUser.Permissions.GovernmentBill_ReferencesApproval,//صلاحية اعتماد المراجع
                GovernmentBill_TreasuryApproval = ApplicationUser.Permissions.GovernmentBill_TreasuryApproval,// صلاحية اعتماد الخزينة
                //15-07-2019
                BillNumberAsString = UnitOfWork.GovernmentBills.GetMaxNumber(DateTime.Now),


                //
                PaymentMethod = PaymentMethod.Bond,
                CreditForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
            };
        }
        /// <summary>
        /// find the GovernmentBill by id
        /// </summary>
        /// <param name="id">GovernmentBillID</param>
        /// <returns></returns>
        public GovernmentBillFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<GovernmentBillFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<GovernmentBillFormModel>(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(id);

            if (governmentBill == null)
                return Null<GovernmentBillFormModel>(RequestState.NotFound);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            var grandManualId = UnitOfWork.AccountingManuals
                .GetGrandManualByChildId(governmentBill.GovernmentBillDetails.FirstOrDefault().DebtAccountId)?.AccountingManualId ?? 0;

            var banksOrTreasuriesId = governmentBill.PaymentMethod == PaymentMethod.Bond
                ? Settings.Banks
                : Settings.Treasuries;

            return new GovernmentBillFormModel()
            {
                //add by ali alherbade 4-7-2019
                GovernmentBill_AdminApproval = ApplicationUser.Permissions.GovernmentBill_AdminApproval,            // صلاحية اعتماد المدير
                GovernmentBill_ReferencesApproval = ApplicationUser.Permissions.GovernmentBill_ReferencesApproval,  // صلاحية اعتماد المراجع
                GovernmentBill_TreasuryApproval = ApplicationUser.Permissions.GovernmentBill_TreasuryApproval,      // صلاحية اعتماد الخزينة

                AdminApproval = governmentBill.AdminApproval,           // اعتماد المدير
                ReferencesApproval = governmentBill.ReferencesApproval, // اعتماد المراجع
                TreasuryApproval = governmentBill.TreasuryApproval,     // اعتماد الخزينة
                // add by ali alherbade 7-7-2019
                BondDate = governmentBill.BondDate.FormatToString(),// add by ali alherbade
                //add by ali alherbade 15-2019
                BillNumberAsString = governmentBill.BillNumberAsString ?? governmentBill.Number.ToString(),
                FundBookAsString = governmentBill.FundBookAsString ?? governmentBill.FundBook.ToString(),
                //
                CanSubmit = ApplicationUser.Permissions.GovernmentBill_Edit && !governmentBill.IsClosed,
                CanClose = ApplicationUser.Permissions.GovernmentBill_Close && !governmentBill.IsClosed,
                Number = governmentBill.Number,
                Date = governmentBill.Date.FormatToString(),
                //GrandManualId = grandManualId,
                AccountingManualList = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                BondNumber = governmentBill.BondNumber,

                BillId = governmentBill.GovernmentBillId,
                Receiver = governmentBill.Receiver,
                CanReopen = ApplicationUser.Permissions.ClosedBill_Reopen && governmentBill.IsClosed,
                CanDeport = ApplicationUser.Permissions.ClosedBill_Deport && governmentBill.IsClosed,
                CanApproval= ApplicationUser.Permissions.GovernmentSalariesBill_Approve,
                CanChangeBondSequence = ApplicationUser.Permissions.GovernmentBill_ChangeSequence,
                BondBeginSequence = governmentBill.CreditAccount.AsBank().BondBeginSequence,
                BondEndSequence = governmentBill.CreditAccount.AsBank().BondEndSequence,
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                Value =  governmentBill.GovernmentBillDetails.Sum(g=> g.Value),
                CostCenterId = governmentBill.CostCenterId,
                RecordNumber = governmentBill.RecordNumber,
                Division = CompanyInfo.DivisonInGovernment,
                Branch = CompanyInfo.LongName,
                AuthorizationId = governmentBill.AuthorizationId,
                PaymentMethod = governmentBill.PaymentMethod,
                // Statement = governmentBill.GovernmentBillDetails.Statement,
                AuthorizationList = UnitOfWork.Authorizations.GetByYear(grandManualId, ApplicationUser.Year).ToAllList(),
                FundBook = governmentBill.FundBook,
                CreditForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(banksOrTreasuriesId).ToGrid(),
                    AccountingManualId = governmentBill.CreditAccountId,
                    Net =
                        UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(governmentBill.CreditAccountId)?.Net ?? 0,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
                DetailForm =
                {
                    DetailsGrid = governmentBill.GovernmentBillDetails.ToGrid(UnitOfWork.AuthorizationTransfers),
                },
                DebtManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetChildrenFromManual(grandManualId).ToGrid(),
                    AccountingManualId = governmentBill.GovernmentBillDetails.FirstOrDefault().DebtAccountId,
                    Net =
                        UnitOfWork.AuthorizationTransfers.GetTotalBalanceForAccount(governmentBill.GovernmentBillDetails.FirstOrDefault().DebtAccountId,
                            ApplicationUser.Year),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
                ExtraValue = governmentBill.ExtraValue,
                TaxStamp = governmentBill.StampTax, // ضريبة الدمغة add by ali alherbade 14-2019
                TotalAuthorizedAmount = governmentBill.AuthorizationId != null
                    ? UnitOfWork.AuthorizationTransferDetails
                        .GetNowBalaceForAccount(governmentBill.DebtAccountId,
                            ApplicationUser.Year, governmentBill.Date)
                    : 0,
                // مجموع المصروفات والارتباطات
                TotalAuthorizationsToDate = governmentBill.AuthorizationId != null
                    ? UnitOfWork.AuthorizationTransfers
                        .GetSpentBalanceForAccount(governmentBill.DebtAccountId,
                            ApplicationUser.Year,
                            governmentBill.Date)
                    : 0,
                EntryGrid = governmentBill?.ToEntryGrid(),
                ImageIds = UnitOfWork.GovernmentBills.GetBillImagesIds(id).AsIList(),
                IncludeTax = governmentBill.ExtraDebtAccountId != null,
                TaxAccount = governmentBill.ExtraDebtAccount?.Name,
                //add by ali alherbade
                IncludeStampTax = governmentBill.StampTaxAccountId != null,
                TaxStampAccount = governmentBill.StampTaxAccount?.Name,
                //
            };
        }
        /// <summary>
        /// search by approvemntType
        /// add by ali alherbade 6-7-2019
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public GovernmentBillIndexModel Index(ApprovementType type)
        {
            if (!HavePermission())
                return Null<GovernmentBillIndexModel>(RequestState.NoPermission);
            var Grid = UnitOfWork.GovernmentBills.GetBills(false).ToGrid();
            if (ApprovementType.adminApproval == type)
                Grid = Grid.Where(a => a.AdminApproval == ApprovementType.Non);
            if (ApprovementType.referencesApproval == type)
                Grid = Grid.Where(a => a.AdminApproval == ApprovementType.Approval && a.ReferencesApproval == ApprovementType.Non);
            if (ApprovementType.treasuryApproval == type)
                Grid = Grid.Where(a => a.AdminApproval == ApprovementType.Approval &&
                                  a.ReferencesApproval == ApprovementType.Approval &&
                                  a.TreasuryApproval == ApprovementType.Non);
            return new GovernmentBillIndexModel()
            {
                BillGrid = Grid,
                CanCreate = ApplicationUser.Permissions.GovernmentBill_Create,
                CanEdit = ApplicationUser.Permissions.GovernmentBill_Edit,
                CanDelete = ApplicationUser.Permissions.GovernmentBill_Delete,
                CanClose = ApplicationUser.Permissions.GovernmentBill_Close,


            };
        }
        public bool SelectDetail(GovernmentBillFormModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (model.BillId <= 0 || model.DetailForm.GovernmentBillDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var GovernmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(model.BillId);

            if (GovernmentBill == null)
                return Fail(RequestState.NotFound);

            var detail = GovernmentBill.GovernmentBillDetails.FirstOrDefault(
                d => d.GovernmentBillDetailId == model.DetailForm.GovernmentBillDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            var grandManualId = UnitOfWork.AccountingManuals
                .GetGrandManualByChildId(detail.DebtAccountId)?.AccountingManualId ?? 0;

            model.DetailForm = new GovernmentBillDetailForm()
            {
                GovernmentBillDetailId = detail.GovernmentBillDetailId,
                Value = detail.Value,
                Statement = detail.Statement,
                GrandManualId = grandManualId,
                AuthorizationId = detail.AuthorizationId,
                AuthorizationList = UnitOfWork.Authorizations.GetByYear(model.DetailForm.GrandManualId ?? 0, ApplicationUser.Year).ToAllList(),
                TotalAuthorizedAmount = UnitOfWork.AuthorizationTransfers
                    .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId,detail.AuthorizationId??0, ApplicationUser.Year, model.Date.ToDateTime()),
              //  TotalAuthorizedAmount = UnitOfWork.AuthorizationTransferDetails
                //    .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId, ApplicationUser.Year, model.Date.ToDateTime()),
                TotalAuthorizationsToDate = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(model.DetailForm.DebtAccountingManualId, ApplicationUser.Year, model.Date.ToDateTime()),
                DebtManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(grandManualId).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                    AccountingManualId = detail.DebtAccountId,
                },
                DetailsGrid = GovernmentBill.GovernmentBillDetails.ToGrid(UnitOfWork.AuthorizationTransfers),



            };

            return true;
        }
        //public bool SelectDetail(GovernmentBillFormModel model)
        //{
        //    if (!HavePermission())
        //        return Fail(RequestState.NoPermission);

        //    if (model.BillId <= 0 || model.DetailForm.GovernmentBillDetailId <= 0)
        //        return Fail(RequestState.BadRequest);

        //    var GovernmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(model.BillId);

        //    if (GovernmentBill == null)
        //        return Fail(RequestState.NotFound);

        //    var detail = GovernmentBill.GovernmentBillDetails.FirstOrDefault(
        //        d => d.GovernmentBillDetailId == model.DetailForm.GovernmentBillDetailId);

        //    if (detail == null)
        //        return Fail(RequestState.NotFound);

        //    var grandManualId = UnitOfWork.AccountingManuals
        //        .GetGrandManualByChildId(detail.DebtAccountId)?.AccountingManualId ?? 0;

        //    model.DetailForm = new GovernmentBillDetailForm()
        //    {
        //        GovernmentBillDetailId = detail.GovernmentBillDetailId,
        //        Value = detail.Value,
        //        Statement = detail.Statement,
        //        GrandManualId = grandManualId,

        //        DebtManualForm =
        //        {
        //            Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(grandManualId).ToGrid(),
        //            SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
        //            AccountingManualId = detail.DebtAccountId,
        //        },
        //        DetailsGrid = GovernmentBill.GovernmentBillDetails.ToGrid(),
        //    };

        //    return true;
        //}


        //public void Refresh(GovernmentBillFormModel model, bool accountingManualChanged = false)
        //{
        //    int bankOrTreasuryId;
        //    bankOrTreasuryId = model.PaymentMethod == PaymentMethod.Bond ? Settings.Banks : Settings.Treasuries;

        //    model.CreditForm.Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(bankOrTreasuryId).ToGrid();

        //    if (model.Date != null)
        //    {
        //        model.BillNumberAsString = UnitOfWork.GovernmentBills.GetMaxNumber(model.Date.ToDateTime());
        //    }

        //    if (model.CreditAccountId > 0)
        //    {
        //        model.CreditForm.Net = UnitOfWork.AccountingManuals
        //            .GetTreasuryAndBankBalance(model.CreditAccountId)?.Net ?? 0;
        //        model.FundBook = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountId);

        //        model.FundBooks = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountId, model.Date.ToDateTime());

        //    }
        //    else
        //    {
        //        model.CreditForm.Net = 0;
        //        model.FundBook = 0;
        //    }

        //    if (model.DetailForm.GrandManualId > 0)
        //    {
        //        //model. DetailForm.DebtManualForm   = new AccountingManualForm()
        //        model.DebtManualForm = new AccountingManualForm()
        //        {
        //            Grid = UnitOfWork.AccountingManuals.GetChildrenFromManual(model.DetailForm.GrandManualId ?? 0).ToGrid(),
        //            AccountingManualId = model.DetailForm.DebtAccountingManualId,
        //            SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
        //        };
        //        model.AuthorizationList =
        //            UnitOfWork.Authorizations.GetByYear(model.DetailForm.GrandManualId ?? 0, ApplicationUser.Year).ToAllList();

        //        //model.AuthorizationList.First().AuthorizationNumber = string.Join("- ", model.AuthorizationList.Select(s=>s.AuthorizationNumber));

        //    }
        //    else
        //    {
        //        model.AuthorizationList = new HashSet<AuthorizationListItem>();
        //        model.DebtManualForm = new AccountingManualForm();
        //    }


        //    if (model.AuthorizationId != null && model.AuthorizationId > 0 && model.DetailForm.DebtAccountingManualId > 0)
        //    {
        //        //model.TotalAuthorizedAmount = UnitOfWork.AuthorizationTransfers
        //        //    .GetNowBalaceForAccount(model.DebtAccountingManualId, model.AuthorizationId.Value, ApplicationUser.Year, model.Date.ToDateTime());
        //        model.TotalAuthorizedAmount = UnitOfWork.AuthorizationTransferDetails
        //            .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId, ApplicationUser.Year, model.Date.ToDateTime());
        //        model.TotalAuthorizationsToDate = UnitOfWork.AuthorizationTransfers
        //                .GetSpentBalanceForAccount(model.DetailForm.DebtAccountingManualId,
        //                    ApplicationUser.Year,
        //                    model.Date.ToDateTime());

        //        if (model.TotalAuthorizedAmount == 0)
        //            ModelState.AddError(m => model.DetailForm.DebtAccountingManualId, Messages.NoAuthorizationForThisAccount);
        //    }
        //    else
        //    {
        //        model.TotalAuthorizedAmount = 0;
        //        model.TotalAuthorizationsToDate = 0;
        //    }

        //    CheckTax(model);
        //    ////////////////////

        //    model.CanChangeBondSequence = ApplicationUser.Permissions.GovernmentBill_ChangeSequence;

        //    if (model.PaymentMethod == PaymentMethod.Cash)
        //        return;

        //    var accountingManual = model.CreditAccountId > 0
        //        ? UnitOfWork.AccountingManuals.Find(model.CreditAccountId)
        //        : null;

        //    if (accountingManualChanged && accountingManual != null)
        //    {
        //        model.BondBeginSequence = accountingManual.AsBank().BondBeginSequence;
        //        model.BondEndSequence = accountingManual.AsBank().BondEndSequence;
        //        model.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.CreditAccountId);

        //        if (model.BondNumber < model.BondBeginSequence || model.BondNumber > model.BondEndSequence)
        //            ModelState.AddError(m => model.BondNumber, Messages.BondNumberOutOfRange);
        //    }
        //}
        public void Refresh(GovernmentBillFormModel model, bool accountingManualChanged = false)
        {
            int bankOrTreasuryId;
            bankOrTreasuryId = model.PaymentMethod == PaymentMethod.Bond ? Settings.Banks : Settings.Treasuries;

            model.CreditForm.Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(bankOrTreasuryId).ToGrid();

            if (model.Date != null)
            {
                model.BillNumberAsString = UnitOfWork.GovernmentBills.GetMaxNumber(model.Date.ToDateTime());
            }

            if (model.CreditAccountId > 0)
            {
                model.CreditForm.Net = UnitOfWork.AccountingManuals
                    .GetTreasuryAndBankBalance(model.CreditAccountId)?.Net ?? 0;
                model.FundBook = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountId);

                model.FundBooks = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountId, model.Date.ToDateTime());

            }
            else
            {
                model.CreditForm.Net = 0;
                model.FundBook = 0;
            }

            if (model.DetailForm.GrandManualId > 0)
            {
                //model. DetailForm.DebtManualForm   = new AccountingManualForm()
                model.DetailForm.DebtManualForm = new AccountingManualForm()
                {
                    Grid = UnitOfWork.AccountingManuals.GetChildrenFromManual(model.DetailForm.GrandManualId ?? 0).ToGrid(),
                    AccountingManualId = model.DetailForm.DebtAccountingManualId,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                };
                model.DetailForm.AuthorizationList =
                    UnitOfWork.Authorizations.GetByYear(model.DetailForm.GrandManualId ?? 0, ApplicationUser.Year).ToAllList();

                //model.DetailForm.AuthorizationList.First().AuthorizationNumber = string.Join("- ", model.AuthorizationList.Select(s => s.AuthorizationNumber));

            }
            else
            {
                model.DetailForm.AuthorizationList = new HashSet<AuthorizationListItem>();
                model.DetailForm.DebtManualForm = new AccountingManualForm();
            }


            if (model.DetailForm.AuthorizationId != null && model.DetailForm.AuthorizationId > 0 && model.DetailForm.DebtAccountingManualId > 0)
            {
                model.DetailForm.TotalAuthorizedAmount = UnitOfWork.AuthorizationTransfers
                    .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId, model.DetailForm.AuthorizationId.Value, ApplicationUser.Year, model.Date.ToDateTime());
                model.DetailForm.TotalAuthorizedAmount = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DetailForm.DebtAccountingManualId, ApplicationUser.Year, model.Date.ToDateTime());
                model.TotalAuthorizationsToDate = UnitOfWork.AuthorizationTransfers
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

            CheckTax(model);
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
        public bool Save(GovernmentBillFormModel model) => model.BillId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(GovernmentBillFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBill_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!ApplicationUser.Permissions.GovernmentBill_EditDate)
                model.Date = ApplicationUser.NowDate.FormatToString();

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (LimitExceeded(UnitOfWork.GovernmentBills))
                return false;

            if (!IsValid(model))
                return false;

            if (!CheckTax(model))
                return false;

            IReceiverHolder builder;

            if (model.PaymentMethod == PaymentMethod.Bond)
            {
                long bondNumber;
                if (!BondNumberValidate(model, null, out bondNumber))
                    return false;

                builder = GovernmentBill.New()
                    .BillBond()
                    .WithBondNumber(bondNumber);
            }
            else
            {
                builder = GovernmentBill.New()
                    .BillCash();
            }

            var maxFundBook = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountId);
            var maxFundBookString = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountId, DateTime.Now);

            DateTime? _BoundDate = model.BondDate.ToDateTime();// add by ali alherbade 8-7-2019

            var extraCreditAccountHolder = builder.WithReceiver(model.Receiver)
                .WithStatement(model.Statement)
                .WithNumber(UnitOfWork.GovernmentBills.GetMaxNumber2(model.Date.ToDateTime()), UnitOfWork.GovernmentBills.GetMaxNumber(model.Date.ToDateTime()))
                .WithDate(model.Date.ToDateTime())
                .WithBondDate(_BoundDate)// add by ali alherbade 8-5-2019 
                .WithRecordNumber(model.RecordNumber)
                .InFundBook(maxFundBook, maxFundBookString)// add by ali alherbade 
                .WithCostCenterId(model.CostCenterId)
                .WithCreditAccountId(model.CreditAccountId)
                 //.WithAuthorizationId(model.AuthorizationId)
                //  .WithCreditAccount(mm)
                ;

            if (model.IncludeTax)
                extraCreditAccountHolder.WithTaxAccoun(Settings);

            // add by ali alherbade 12-11-2019 
            if (model.IncludeStampTax)
                extraCreditAccountHolder.WithStampTaxAccoun(Settings);
            var governmentBill = extraCreditAccountHolder
                .WithDebtAccountId(model.DebtAccountingManualId)
                .Biuld();

            //governmentBill.GovernmentBillDetails.Add(GovernmentBillDetail.New()
            //   .RelatedToGovernmentBill(governmentBill)
            //   .WithDebtAccountId(model.DebtAccountingManualId)
            //   .WithStatement(model.DetailForm.Value)
            //   .WithValue(model.DetailForm.Statement)
            //   .WithExtraDebtAccount(model.DebtAccountingManualId)
            //   .Biuld());

            governmentBill.GovernmentBillDetails.Add(GovernmentBillDetail.New()
               .RelatedToGovernmentBill(governmentBill)
               .WithDebtAccountId(model.DebtAccountingManualId)
               .WithStatement(model.DetailForm.Value)
               .WithValue(model.DetailForm.Statement)
               .WithExtraDebtAccount(model.DebtAccountingManualId).WithAuthorization(model.DetailForm.AuthorizationId)
               .Biuld());


            SaveImages(model, governmentBill);

            UnitOfWork.GovernmentBills.Add(governmentBill);

            UnitOfWork.Complete(n => n.GovernmentBill_Create);

            model.BillId = governmentBill.GovernmentBillId;
            ReloadImages(model);

            return SuccessCreate();
        }

        private bool Edit(GovernmentBillFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBill_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(model.BillId);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            if (governmentBill.IsClosed)
                return Fail(Messages.CannotEditClosedBill);

            var detail = governmentBill.GovernmentBillDetails
               .FirstOrDefault(d => d.GovernmentBillDetailId == model.DetailForm.GovernmentBillDetailId);

            if (detail == null && model.DetailForm.GovernmentBillDetailId > 0)
                return Fail(RequestState.NotFound);

            if (!IsValid(model, governmentBill))
                return false;

            if (!CheckTax(model))
                return false;

            var modifier = governmentBill.Modify();
            if (model.PaymentMethod == PaymentMethod.Bond)
            {
                if (ApplicationUser.Permissions.GovernmentBill_ChangeSequence)
                {
                    long bondNumber;
                    if (!BondNumberValidate(model, governmentBill, out bondNumber))
                        return false;

                    if (model.newBondNumber != 0)
                        modifier.BondNumber(model.newBondNumber)
                            .PaymentMethod(PaymentMethod.Bond);
                }
            }
            else
            {
                modifier.PaymentMethod(PaymentMethod.Cash);
            }
            //جلب اكبر قيمة لصندوق الخزينة
            var maxFundBook = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountId);
            //جلب اكبر قيمة لصندوق الخزينة على شكل شهر + ترقيم تلقائي
            var maxFundBookAsString = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountId, DateTime.Now);
            // جلب تاريخ انشاء الصك
            DateTime? _BoundDate = model.BondDate.ToDateTime();// add by ali alherbade 8-7-2019

            modifier.Authorization(model.AuthorizationId)
                .CostCenter(model.CostCenterId)
                .CreditAccount(model.CreditAccountId, model.DetailForm.Value, maxFundBook, maxFundBookAsString)
                .Date(model.Date.ToDateTime())
                .BondDate(_BoundDate)//add by ali alherbade 8-5-2019
                                     //  .DebtAccount(model.DetailForm.DebtAccountingManualId)
                .Receiver(model.Receiver)
                .RecordNumber(model.RecordNumber)
                .Statement(model.Statement);

            // التحقق من وجود ضريبة اذن صرف
            if (model.IncludeTax)
                modifier.ExtraDebtAccount(Settings);
            else
                modifier.NoExtraDebtAccount();

            // add by ali alhrebade 
            //التحقق من وجود ضريبة دمغة
            if (model.IncludeStampTax)
                modifier.StampTaxAccount(Settings);
            else
                modifier.NoStampTaxAccount();

            if (ApplicationUser.Permissions.GovernmentBill_EditDate)
                modifier.Date(model.Date.ToDateTime());

            modifier.Confirm();

            if (model.DetailForm.GrandManualId > 0)
                if (detail == null)
                    governmentBill.GovernmentBillDetails.Add(GovernmentBillDetail.New()
                .RelatedToGovernmentBill(governmentBill)
                .WithDebtAccountId(model.DetailForm.DebtAccountingManualId)
                .WithStatement(model.DetailForm.Value)
                .WithValue(model.DetailForm.Statement)
                .WithExtraDebtAccount(model.DetailForm.DebtAccountingManualId).WithAuthorization(model.DetailForm.AuthorizationId)
                .Biuld());
                else
                    detail.Modify()
                        .Statement(model.DetailForm.Statement)
                        .DebtAccount(model.DetailForm.DebtAccountingManualId)
                        .Value(model.DetailForm.Value)
                        .Confirm();

            SaveImages(model, governmentBill);

            UnitOfWork.Complete(n => n.GovernmentBill_Edit);

            ReloadImages(model);


            return SuccessEdit();
        }

        private bool BondNumberValidate(GovernmentBillFormModel model, GovernmentBill governmentBill, out long bondNumber)
        {
            if (ApplicationUser.Permissions.GovernmentBill_ChangeSequence)
            {
                bondNumber = model.BondNumber.GetValueOrDefault();

                if (bondNumber <= 0)
                    return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);

                if (governmentBill == null)
                {
                    var nextBondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.CreditAccountId);

                    // next bond number is not used at all and will remain empty , notify about making it canceled ...
                    //if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) && bondNumber > nextBondNumber &&
                    //    model.Confirm == false)
                    //{
                    //    model.BondNumber = nextBondNumber;
                    //    model.Confirm = true;
                    //    return ModelState.AddError(m => model.BondNumber,
                    //        string.Format(Messages.BondNumberSequenceInterrupted1, nextBondNumber, bondNumber));
                    //}

                    if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) /*&& bondNumber > nextBondNumber*/ &&
                        model.Confirm)
                        bondNumber = nextBondNumber;
                    //// next bond number is not used at all and will remain empty , make it canceled ...
                    //update by ali alherbade 24-10-2019
                    //اضافة الصك الي قائمة الصكوك الملغية
                    //if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) && bondNumber > nextBondNumber &&
                    //    model.Confirm)
                    //    UnitOfWork.CanceledBonds.Add(CanceledBondes.New(nextBondNumber.ToString(), model.CreditAccountId,
                    //        model.Date.ToDateTime(),model.Value,model.Receiver,model.Note/*, ApplicationUser.Id, DateTime.Now*/));
                }
                else
                {
                    if (model.BondNumber != governmentBill.BondNumber && model.Confirm == false)
                    {
                        model.Confirm = true;
                        // return ModelState.AddError(m => model.BondNumber,
                        //   string.Format(Messages.BondNumberSequenceInterrupted, governmentBill.BondNumber));
                    }

                    if (model.Confirm == true && model.newBondNumber != model.BondNumber)
                    {
                        UnitOfWork.CanceledBonds.Add(CanceledBondes.New(governmentBill.BondNumber?.ToString(),
                            model.CreditAccountId, model.Date.ToDateTime(), model.Value, model.Receiver, model.Note/*, ApplicationUser.Id, DateTime.Now)*/));
                        var modifier01 = governmentBill.Modify();
                        if (model.newBondNumber != 0)
                            modifier01.BondNumber(model.newBondNumber)
                             .PaymentMethod(PaymentMethod.Bond);
                    }


                    //  UnitOfWork.CanceledBondes(governmentBill.BondNumber.ToString());
                }
            }
            else
            {
                bondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.CreditAccountId);

                if (bondNumber == 0)
                    return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);
            }

            if (model.BillId > 0)
            {
                if (UnitOfWork.GovernmentBills.BondNumberExisted(bondNumber, model.BillId))
                {
                    string str = UnitOfWork.BankReconciliations.BondNumberExisted(bondNumber, true);
                    return ModelState.AddError(m => model.BondNumber, Messages.BondNumberUsed + " " + str);
                }
            }
            else
            {
                if (UnitOfWork.BankReconciliations.BondNumberExisted(bondNumber))
                {
                    string str = UnitOfWork.BankReconciliations.BondNumberExisted(bondNumber, true);
                    return ModelState.AddError(m => model.BondNumber, Messages.BondNumberUsed + " " + str);
                }
            }

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.CreditAccountId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.CreditAccountId, Messages.AccountingManualNotFound);

            if (!(UnitOfWork.GovernmentBills.GetByBondNumber(model.BondNumber ?? 0, model.CreditAccountId) != null))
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

        private bool IsValid(GovernmentBillFormModel model, GovernmentBill governmentBill = null)
        {
            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.CreditAccountId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.CreditAccountId,
                    Messages.AnalyticalAccountShouldSelected + ", " + Title.CreditAccount);

            if (
                !UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.DebtAccountingManualId,
                    Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.DebtAccountingManualId,
                    Messages.AnalyticalAccountShouldSelected + ", " + Title.DebtAccount);

            if (model.AuthorizationId == null)
                return true;

            decimal balance;
            decimal Totalbalance;
            decimal spent;
            decimal left;

            if (governmentBill != null &&
                governmentBill.DebtAccountId == model.DebtAccountingManualId &&
                governmentBill.AuthorizationId == model.AuthorizationId)
            {
                balance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DebtAccountingManualId, model.AuthorizationId.Value,
                        ApplicationUser.Year, model.Date.ToDateTime());
                Totalbalance = UnitOfWork.AuthorizationTransferDetails
                   .GetNowBalaceForAccount(model.DebtAccountingManualId,
                       ApplicationUser.Year, model.Date.ToDateTime());
                spent = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(model.DebtAccountingManualId,
                        ApplicationUser.Year, model.Date.ToDateTime()) - governmentBill.TotalValue;

                left = Totalbalance - spent;

                if (model.TotalValue > left)
                    return ModelState.AddError(m => model.AuthorizationId, Messages.AuthorizationNumberNoBalance);

                balance = UnitOfWork.AuthorizationTransferDetails
                    .GetNowBalaceForAccount(model.DebtAccountingManualId, model.AuthorizationId.Value,
                        ApplicationUser.Year);
                Totalbalance = UnitOfWork.AuthorizationTransferDetails
                   .GetNowBalaceForAccount(model.DebtAccountingManualId,
                       ApplicationUser.Year, model.Date.ToDateTime());
                spent = UnitOfWork.AuthorizationTransfers
                    .GetSpentBalanceForAccount(model.DebtAccountingManualId,
                        ApplicationUser.Year) - governmentBill.TotalValue;

                left = Totalbalance - spent;

                return model.TotalValue <= left ||
                       ModelState.AddError(m => model.AuthorizationId, Messages.AuthorizationNumberNoBalance);
            }

            balance = UnitOfWork.AuthorizationTransferDetails
                .GetNowBalaceForAccount(model.DebtAccountingManualId, model.AuthorizationId.Value, ApplicationUser.Year
                    , model.Date.ToDateTime());

            spent = UnitOfWork.AuthorizationTransfers
                .GetSpentBalanceForAccount(model.DebtAccountingManualId,
                    ApplicationUser.Year, model.Date.ToDateTime());
            Totalbalance = UnitOfWork.AuthorizationTransferDetails
              .GetNowBalaceForAccount(model.DebtAccountingManualId, ApplicationUser.Year
                  , model.Date.ToDateTime());
            left = Totalbalance - spent;

            if (model.TotalValue > left)
                return ModelState.AddError(m => model.AuthorizationId, Messages.AuthorizationNumberNoBalance);

            balance = UnitOfWork.AuthorizationTransferDetails
                .GetNowBalaceForAccount(model.DebtAccountingManualId, model.AuthorizationId.Value, ApplicationUser.Year);
            Totalbalance = UnitOfWork.AuthorizationTransferDetails
             .GetNowBalaceForAccount(model.DebtAccountingManualId, ApplicationUser.Year);
            spent = UnitOfWork.AuthorizationTransfers
                .GetSpentBalanceForAccount(model.DebtAccountingManualId, ApplicationUser.Year);

            left = Totalbalance - spent;

            return model.TotalValue <= left ||
                   ModelState.AddError(m => model.AuthorizationId, Messages.AuthorizationNumberNoBalance);
        }

        private bool CheckTax(GovernmentBillFormModel model)
        {
            if (model.IncludeTax)
            {
                if (Settings.TaxAccount <= 0)
                    return ModelState.AddError(m => model.TaxAccount, Messages.TaxAccountNotSet);

                var taxAccount = UnitOfWork.AccountingManuals.Find(Settings.TaxAccount);

                if (taxAccount == null)
                    return ModelState.AddError(m => model.TaxAccount, Messages.TaxAccountNotSet);
                var val = Convert.ToDouble(model.Value);
                model.TaxAccount = taxAccount.Name;
                model.ExtraValue = Settings.Round(model.Value, 0);//GetTaxValue(model.Value);

            }
            if (model.IncludeStampTax)
            {
                if (Settings.StampTax <= 0)
                    return ModelState.AddError(m => model.TaxStampAccount, Messages.TaxAccountNotSet);
                var TaxStampAccount = UnitOfWork.AccountingManuals.Find(Settings.StampTaxAccount);
                if (TaxStampAccount == null)
                    return ModelState.AddError(m => model.TaxStampAccount, Messages.TaxAccountNotSet);
                var val = Convert.ToDouble(model.Value);
                model.TaxStampAccount = TaxStampAccount.Name;
                model.TaxStamp = Settings.Round(model.Value, 1);//GetTaxValue(model.Value);


            }

            return true;
        }

        public bool DeleteDtail(GovernmentBillFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentCustody_Edit))
                return Fail(RequestState.NoPermission);

            if (model.BillId <= 0 || model.DetailForm.GovernmentBillDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var governmentCustody = UnitOfWork.GovernmentBills.GetWithDetailsById(model.BillId);

            if (governmentCustody == null)
                return Fail(RequestState.NotFound);

            var detail = governmentCustody.GovernmentBillDetails.FirstOrDefault(
                d => d.GovernmentBillDetailId == model.DetailForm.GovernmentBillDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.GovernmentBillDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.GovernmentCustody_Edit))
                return Fail(UnitOfWork.Message);

            //   Reload(model, governmentBill);

            return SuccessDelete();
        }

        private void Reload(GovernmentBillFormModel model, GovernmentBill governmentBill)
        {
            model.BillId = governmentBill.GovernmentBillId;
            model.DetailForm = new GovernmentBillDetailForm()
            {

                DetailsGrid = governmentBill.GovernmentBillDetails.ToGrid(UnitOfWork.AuthorizationTransfers)
            };
            model.ImageIds = UnitOfWork.GovernmentCustodies
                .GetCustodyImagesIds(model.BillId)
                .ToList();
        }


        public bool Delete(GovernmentBillFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBill_Delete))
                return Fail(RequestState.NoPermission);

            if (model.BillId <= 0)
                return Fail(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(model.BillId);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            if (governmentBill.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);

            UnitOfWork.GovernmentBills.Remove(governmentBill);

            return !UnitOfWork.TryComplete(n => n.GovernmentBill_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }

        public bool Close(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBill_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(id);
            // add By ali alherbade 7-5-2019
            // التحقق من اذن الصرف هل له اعتماد المدير والخزينة والمراجع
            if (governmentBill.AdminApproval != ApprovementType.Approval ||
               governmentBill.TreasuryApproval != ApprovementType.Approval ||
               governmentBill.ReferencesApproval != ApprovementType.Approval)
            {
                return false;
            }


            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            if (governmentBill.IsClosed)
                return false;

            governmentBill.Close(UnitOfWork.Entries.GetMaxNumber(governmentBill.Date));

            UnitOfWork.Complete(n => n.GovernmentBill_Close);

            return true;
        }
        public bool SalariesBillApprove(GovernmentBillFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBill_Close))
                return Fail(RequestState.NoPermission);

            if (model.BillId <= 0)
                return Fail(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(model.BillId);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            if (governmentBill.IsClosed)
                return false;

            governmentBill.SalariesBillApproval(model.BillId);

            UnitOfWork.Complete(n => n.GovernmentSalariesBill_Approve);

            return Success(Messages.SuccessApproval);
        }
        public bool Close(GovernmentBillFormModel model)
            => Close(model.BillId) ? Success(Messages.SuccessClose) : Fail(Messages.ErrorClose);

        public bool Reopen(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedBill_Reopen))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(id);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            if (!governmentBill.IsClosed)
                return false;

            long? entryId;
            governmentBill.Reopen(out entryId);

            var entry = UnitOfWork.Entries.Find(entryId);

            if (entry != null)
                UnitOfWork.Entries.Remove(entry);

            UnitOfWork.Complete(n => n.ClosedBill_Reopen);

            return true;
        }

        public bool Reopen(GovernmentBillFormModel model)
            => Reopen(model.BillId) ? Success(Messages.SuccessOpened) : Fail(Messages.ErrorOpen);


        public bool Deport(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedBill_Deport))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(id);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            if (!governmentBill.Entry.TryDeport())
                return false;

            UnitOfWork.Complete(n => n.ClosedBill_Deport);

            return true;
        }

        public bool Deport(GovernmentBillFormModel model)
            => Deport(model.BillId) ? Success(Messages.SucceedDeport) : Fail(Messages.FailedDeport);

        public bool UpdateBondSequence(GovernmentBillFormModel model)
        {
            if (!model.BondSequenceAreValid(ModelState) || model.CreditAccountId <= 0)
                return false;

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.CreditAccountId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.CreditAccountId, Messages.AccountingManualNotFound);

            accountingManual.AsBank().Set(model.BondBeginSequence ?? 0, model.BondEndSequence ?? 0);

            UnitOfWork.Complete(n => n.GovernmentBill_ChangeSequence);

            model.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(accountingManual.AccountingManualId);

            return Success(Messages.BondSequenceUpdated);
        }

        public bool Report(BillBondReportModel model) => true;

        public BillBondReportModel Report()
        {
            return new BillBondReportModel()
            {
                BillBondReportGrid = UnitOfWork.GovernmentBills.GetByDate(ApplicationUser.BeginOfMonth, ApplicationUser.NowDate)
                .Select(b => new BillBondReportGridRow()
                {
                    Date = b.Date.FormatToString(),
                    BillBondId = b.GovernmentBillId,
                    BondNumber = b.BondNumber.ToString(),
                    Number = b.Number,
                    ToAccountingManualName = b.CreditAccount?.Name,
                    ToAccountingManualNumber = b.CreditAccount?.Number,
                    Receiver = b.Receiver,
                    DetailGrid = new HashSet<BillBondDetailGridRow>()
                    {
                        new BillBondDetailGridRow()
                        {
                            CostCenterName = b.CostCenter?.Name,
                            Value = b.Value,
                            ExchangeRate = 1,
                            DocumentNumber = string.Empty,
                            Notes = string.Empty,
                            FromAccountingManualName = b.DebtAccount?.Name,
                            FromAccountingManualNumber = b.DebtAccount?.Number,
                            AuthorizationNumber = b.Authorization?.Number
                        }
                    }
                })
            };
        }

        private static void SaveImages(GovernmentBillFormModel model, GovernmentBill governmentBill)
        {
            foreach (var savedImage in model.SavedImages)
            {
                var image = GovernmentBillImage.New(governmentBill, savedImage);
                governmentBill.GovernmentBillImages.Add(image);
            }
            model.SavedImages = new List<byte[]>();
        }
        private void ReloadImages(GovernmentBillFormModel model)
        {
            model.ImageIds = UnitOfWork.GovernmentBills
                .GetBillImagesIds(model.BillId)
                .ToList();
        }

        public byte[] LoadImage(long governmentBillImageId)
        {
            if (!HavePermission())
                return Null<byte[]>(RequestState.NoPermission);

            if (governmentBillImageId <= 0)
                return Null<byte[]>(RequestState.BadRequest);

            var image = UnitOfWork.GovernmentBills.LoadImage(governmentBillImageId);

            return image ?? Null<byte[]>(RequestState.NotFound);
        }

        public bool DeleteImage(long governmentBillImageId)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (governmentBillImageId <= 0)
                return Fail(RequestState.BadRequest);

            UnitOfWork.GovernmentBills.RemoveImage(governmentBillImageId);
            UnitOfWork.Complete(n => n.GovernmentBill_Edit);
            return true;
        }
        /// <summary>
        /// add by ali alherbade 4-7-2019
        /// اضافة الاعتماد بناءا على نوع الاعتماد المرسل 
        /// 
        /// </summary>
        /// <param name="id">رقم اذن الصرف</param>
        /// <param name="approvementType">نوع الاعتماد</param>
        /// <returns></returns>
        public bool Approval(long id, ApprovementType approvementType)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBill_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(id);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            // التحقق اذا كان تساوي اعتماد المدير
            if (ApprovementType.adminApproval == approvementType)
            {
                governmentBill.adminApproval(id);
                UnitOfWork.Complete(n => n.GovernmentBill_AdminApproval);
            }


            // التحقق اذا كان تساوي اعتماد المراجع
            if (ApprovementType.referencesApproval == approvementType)
            {
                governmentBill.referencesApproval(id);
                UnitOfWork.Complete(n => n.GovernmentBill_ReferencesApproval);
            }

            // التحقق اذا كان تساوي اعتماد الخزينة

            if (ApprovementType.treasuryApproval == approvementType)
            {
                governmentBill.treasuryApproval(id);
                UnitOfWork.Complete(n => n.GovernmentBill_TreasuryApproval);
            }

            return true;
        }

        public bool Search(GovernmentBillIndexModel model)
        {
            //if (!ApplicationUser.Permissions.GovernmentBill_AdminApproval)
            //    return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (model == null)
                return false;

            var resualt = UnitOfWork.GovernmentBills.GetBills(true, ApplicationUser.Year);

            if (resualt == null)
                return ModelState.AddError(m => model.approvementType, Messages.IsNotGovernmentBill);

            //if (model.approvementType == ApprovementType.adminApproval)
            //    resualt = resualt.Where(r => r.AdminApproval = ApprovementType.Approval);

            //if (model.approvementType == ApprovementType.referencesApproval)
            //    resualt = resualt.Where(r => r.ReferencesApproval = ApprovementType.Approval);

            //if (model.approvementType == ApprovementType.treasuryApproval)
            //    resualt = resualt.Where(r => r.TreasuryApproval = ApprovementType.Approval);

            model.BillGrid = resualt.ToGrid();
            return true;
        }

        public bool rejected(long id, ApprovementType approvementType, string note)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBill_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBills.GetWithDetailsById(id);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            // التحقق اذا كان تساوي اعتماد المدير
            if (ApprovementType.adminApproval == approvementType)
            {
                governmentBill.rejected(approvementType, note);
                UnitOfWork.Complete(n => n.GovernmentBill_AdminApproval);
            }


            // التحقق اذا كان تساوي اعتماد المراجع
            if (ApprovementType.referencesApproval == approvementType)
            {
                governmentBill.rejected(approvementType, note);
                UnitOfWork.Complete(n => n.GovernmentBill_ReferencesApproval);
            }

            // التحقق اذا كان تساوي اعتماد الخزينة

            if (ApprovementType.treasuryApproval == approvementType)
            {
                governmentBill.rejected(approvementType, note);
                UnitOfWork.Complete(n => n.GovernmentBill_TreasuryApproval);
            }

            return true;
        }
    }
}