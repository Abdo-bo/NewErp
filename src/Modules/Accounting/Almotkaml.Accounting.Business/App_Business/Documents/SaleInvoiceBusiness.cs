using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Domain.SaleInvoiceFactory;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;
using System;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public class SaleInvoiceBusiness : Business, ISaleInvoiceBusiness
    {
        internal SaleInvoiceBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.SaleInvoice && !Settings.GovernmentShapeBill && permission;

        public SaleInvoiceIndexModel Index()
        {
            if (!HavePermission())
                return Null<SaleInvoiceIndexModel>(RequestState.NoPermission);
            var year = ApplicationUser.Year;
            return new SaleInvoiceIndexModel()
            {
                BillGrid = UnitOfWork.SaleInvoices.GetBills(false).ToGrid(),
                CanCreate = ApplicationUser.Permissions.SaleInvoice_Create,
                CanEdit = ApplicationUser.Permissions.SaleInvoice_Edit,
                CanDelete = ApplicationUser.Permissions.SaleInvoice_Delete,
                CanClose = ApplicationUser.Permissions.SaleInvoice_Close,
            };
        }

        //public SaleInvoiceIndexModel Index(PaymentMethod paymentMethod)
        //{
        //    if (!HavePermission())
        //        return Null<SaleInvoiceIndexModel>(RequestState.NoPermission);
        //    var year = ApplicationUser.Year;
        //    return new SaleInvoiceIndexModel()
        //    {
        //        BillGrid = UnitOfWork.SaleInvoices.GetBills(false, paymentMethod, year).ToGrid(),
        //        CanCreate = ApplicationUser.Permissions.SaleInvoice_Create,
        //        CanEdit = ApplicationUser.Permissions.SaleInvoice_Edit,
        //        CanDelete = ApplicationUser.Permissions.SaleInvoice_Delete,
        //        CanClose = ApplicationUser.Permissions.SaleInvoice_Close,
        //    };
        //}

        public SaleInvoiceFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.SaleInvoice_Create))
                return Null<SaleInvoiceFormModel>(RequestState.NoPermission);

            //var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();
            return new SaleInvoiceFormModel()
            {
                CanSubmit = true,
                CanClose = false,
                Number = UnitOfWork.SaleInvoices.GetMaxNumber(),
                Date = ApplicationUser.NowDate.FormatToString(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                FromManualForm =
                {
                   Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                ToManualForm =
                {
                   Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },

                //AccountingManualList = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                //AccountingManualList2 = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                //SaleInvoice_AdminApproval = ApplicationUser.Permissions.SaleInvoice_AdminApproval,// صلاحية اعتماد المدير
                //SaleInvoice_ReferencesApproval = ApplicationUser.Permissions.SaleInvoice_ReferencesApproval,//صلاحية اعتماد المراجع
                //SaleInvoice_TreasuryApproval = ApplicationUser.Permissions.SaleInvoice_TreasuryApproval,// صلاحية اعتماد الخزينة

            };
        }
        ///// <summary>
        ///// find the SaleInvoice by id
        ///// </summary>
        ///// <param name="id">SaleInvoiceID</param>
        ///// <returns></returns>
        public bool Select(SaleInvoiceFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Revenues_Edit))
                return Fail(RequestState.NoPermission);

            if (model.saleinvoiceId <= 0)
                return Fail(RequestState.BadRequest);

            var saleinvoices = UnitOfWork.SaleInvoices.Find(model.saleinvoiceId);

            if (saleinvoices == null)
                return Fail(RequestState.NotFound);
            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();
            model.Value = saleinvoices.Value;
            model.Note = saleinvoices.Note;
            model.Date = saleinvoices.Date.FormatToString();
            model.Exchangee_Rate = saleinvoices.Exchangee_Rate??0;
            model.Number = saleinvoices.Number;
            model.ToManualForm.AccountingManualId = saleinvoices.DebtAccountId;
            model.FromManualForm.AccountingManualId = saleinvoices.CreditAccountId;         
            model.FromManualForm.Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid();
            model.ToManualForm.Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid();
            model.FromManualForm.SingleAnalyticalLevel = Settings.SingleAnalyticalLevel;
            model.ToManualForm.SingleAnalyticalLevel = Settings.SingleAnalyticalLevel;

            return true;
        }


        public SaleInvoiceFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<SaleInvoiceFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<SaleInvoiceFormModel>(RequestState.BadRequest);

            var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(id);

            if (SaleInvoice == null)
                return Null<SaleInvoiceFormModel>(RequestState.NotFound);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            //var grandManualId = UnitOfWork.AccountingManuals
            //    .GetGrandManualByChildId(SaleInvoice.FirstOrDefault().DebtAccountId)?.AccountingManualId ?? 0;


            return new SaleInvoiceFormModel()
            {
                //SaleInvoice_AdminApproval = ApplicationUser.Permissions.SaleInvoice_AdminApproval,            // صلاحية اعتماد المدير
                //SaleInvoice_ReferencesApproval = ApplicationUser.Permissions.SaleInvoice_ReferencesApproval,  // صلاحية اعتماد المراجع
                //SaleInvoice_TreasuryApproval = ApplicationUser.Permissions.SaleInvoice_TreasuryApproval,      // صلاحية اعتماد الخزينة

                //AdminApproval = SaleInvoice.AdminApproval,           // اعتماد المدير
                //ReferencesApproval = SaleInvoice.ReferencesApproval, // اعتماد المراجع
                //TreasuryApproval = SaleInvoice.TreasuryApproval,     // اعتماد الخزينة

                CanSubmit = ApplicationUser.Permissions.SaleInvoice_Edit && !SaleInvoice.IsClosed,
                CanClose = ApplicationUser.Permissions.SaleInvoice_Close && !SaleInvoice.IsClosed,

                saleinvoiceId = SaleInvoice.saleinvoiceId,
                Number = SaleInvoice.Number,
                Date = SaleInvoice.Date.FormatToString(),
                Value = SaleInvoice.Value,
                Note = SaleInvoice.Note,
                FromManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    AccountingManualId = SaleInvoice.CreditAccountId,                    
                },
                ToManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    AccountingManualId = SaleInvoice.DebtAccountId,
                },

                saleinvoiceData = UnitOfWork.SaleInvoices.GetById(id).ToGrid(),
                DetailForm = UnitOfWork.SaleInvoices.GetById(id).ToGrid2(),
                AccountingManualList = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToList(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                CostCenterId = SaleInvoice.CostCenterId,

                CanReopen = ApplicationUser.Permissions.ClosedBill_Reopen && SaleInvoice.IsClosed,
                CanDeport = ApplicationUser.Permissions.ClosedBill_Deport && SaleInvoice.IsClosed,
                Exchangee_Rate = SaleInvoice.Exchangee_Rate??1,

                //EntryGrid = SaleInvoice.ToEntryGrid(),
                //ImageIds = UnitOfWork.SaleInvoices.GetBillImagesIds(id).AsIList(),
            };
        }
        ///// <summary>
        ///// search by approvemntType
        ///// add by ali alherbade 6-7-2019
        ///// </summary>
        ///// <param name="type"></param>
        ///// <returns></returns>
        //public SaleInvoiceIndexModel Index(ApprovementType type)
        //{
        //    if (!HavePermission())
        //        return Null<SaleInvoiceIndexModel>(RequestState.NoPermission);
        //    var Grid = UnitOfWork.SaleInvoices.GetBills(false).ToGrid();
        //    if (ApprovementType.adminApproval == type)
        //        Grid = Grid.Where(a => a.AdminApproval == ApprovementType.Non);
        //    if (ApprovementType.referencesApproval == type)
        //        Grid = Grid.Where(a => a.AdminApproval == ApprovementType.Approval && a.ReferencesApproval == ApprovementType.Non);
        //    if (ApprovementType.treasuryApproval == type)
        //        Grid = Grid.Where(a => a.AdminApproval == ApprovementType.Approval &&
        //                          a.ReferencesApproval == ApprovementType.Approval &&
        //                          a.TreasuryApproval == ApprovementType.Non);
        //    return new SaleInvoiceIndexModel()
        //    {
        //        BillGrid = Grid,
        //        CanCreate = ApplicationUser.Permissions.SaleInvoice_Create,
        //        CanEdit = ApplicationUser.Permissions.SaleInvoice_Edit,
        //        CanDelete = ApplicationUser.Permissions.SaleInvoice_Delete,
        //        CanClose = ApplicationUser.Permissions.SaleInvoice_Close,


        //    };
        //}

        //public bool SelectDetail(SaleInvoiceFormModel model)
        //{
        //    if (!HavePermission())
        //        return Fail(RequestState.NoPermission);

        //    if (model.BillId <= 0 || model.DetailForm.SaleInvoiceDetailId <= 0)
        //        return Fail(RequestState.BadRequest);

        //    var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(model.BillId);

        //    if (SaleInvoice == null)
        //        return Fail(RequestState.NotFound);

        //    var detail = SaleInvoice.SaleInvoiceDetails.FirstOrDefault(
        //        d => d.SaleInvoiceDetailId == model.DetailForm.SaleInvoiceDetailId);

        //    if (detail == null)
        //        return Fail(RequestState.NotFound);

        //    var grandManualId = UnitOfWork.AccountingManuals
        //        .GetGrandManualByChildId(detail.DebtAccountId)?.AccountingManualId ?? 0;

        //    model.DetailForm = new SaleInvoiceDetailForm()
        //    {
        //        SaleInvoiceDetailId = detail.SaleInvoiceDetailId,
        //        Value = detail.Value,
        //        Statement = detail.Statement,
        //        GrandManualId = grandManualId,

        //        DebtManualForm =
        //        {
        //            Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(grandManualId).ToGrid(),
        //            SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
        //            AccountingManualId = detail.DebtAccountId,
        //        },
        //        DetailsGrid = SaleInvoice.SaleInvoiceDetails.ToGrid(),
        //    };

        //    return true;
        //}


        public void Refresh(SaleInvoiceFormModel model)
        {

            if (model.FromAccountingManualId > 0)
            {
                model.FromManualForm.Net = UnitOfWork.AccountingManuals
                    .GetTreasuryAndBankBalance(model.FromAccountingManualId)?.Net ?? 0;

            }
            else
            {
                model.FromManualForm.Net = 0;
            }

            if (model.ToAccountingManualId > 0)
            {
                //model.ToManualForm = new AccountingManualForm()
                //{
                //    Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                //    AccountingManualId = model.ToManualForm.AccountingManualId,
                //    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                //};                

            }
            else
            {
                model.ToManualForm = new AccountingManualForm()
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    AccountingManualId = model.ToManualForm.AccountingManualId,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                };
            }

        }

        public bool Save(SaleInvoiceFormModel model) => model.saleinvoiceId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(SaleInvoiceFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.SaleInvoice_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!ApplicationUser.Permissions.SaleInvoice_EditDate)
                model.Date = ApplicationUser.NowDate.FormatToString();

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (LimitExceeded(UnitOfWork.SaleInvoices))
                return false;

            if (!IsValid(model))
                return false;

            IValueHolder builder;

            builder = Domain.SaleInvoice.New().WithNote(model.Note);

            var sales = builder.WithValue(model.Value)

                .WithNumber(model.Number)
                .withCostCenterId(model.CostCenterId)
                .WithCreditAccountId(model.FromAccountingManualId)
                .WithDebtAccountId(model.ToAccountingManualId)
                .WithExchangee_Rate(model.Exchangee_Rate).WithExchangee_Rate(model.Date.ToDateTime()).
                Biuld();
        

            UnitOfWork.SaleInvoices.Add(sales);

            UnitOfWork.Complete(n => n.SaleInvoice_Create);

            model.saleinvoiceId = sales.saleinvoiceId;

            return SuccessCreate();
        }

        private bool Edit(SaleInvoiceFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.SaleInvoice_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(model.saleinvoiceId);

            if (SaleInvoice == null)
                return Fail(RequestState.NotFound);

            if (SaleInvoice.IsClosed)
                return Fail(Messages.CannotEditClosedBill);

           
            if (!IsValid(model, SaleInvoice))
                return false;


            var modifier = SaleInvoice.Modify();

                //.Receiver(model.Receiver)
                //.RecordNumber(model.RecordNumber)
                //.Statement(model.Statement);          

            //if (ApplicationUser.Permissions.SaleInvoice_EditDate)
            //    modifier.Date(model.Date.ToDateTime());

            //modifier.Confirm();

            
            UnitOfWork.Complete(n => n.SaleInvoice_Edit);

            return SuccessEdit();
        }

        //private bool BondNumberValidate(SaleInvoiceFormModel model, SaleInvoice SaleInvoice, out long bondNumber)
        //{
        //    if (ApplicationUser.Permissions.SaleInvoice_ChangeSequence)
        //    {
        //        bondNumber = model.BondNumber.GetValueOrDefault();

        //        if (bondNumber <= 0)
        //            return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);

        //        if (SaleInvoice == null)
        //        {
        //            var nextBondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.CreditAccountId);

        //            // next bond number is not used at all and will remain empty , notify about making it canceled ...
        //            //if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) && bondNumber > nextBondNumber &&
        //            //    model.Confirm == false)
        //            //{
        //            //    model.BondNumber = nextBondNumber;
        //            //    model.Confirm = true;
        //            //    return ModelState.AddError(m => model.BondNumber,
        //            //        string.Format(Messages.BondNumberSequenceInterrupted1, nextBondNumber, bondNumber));
        //            //}

        //            if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) /*&& bondNumber > nextBondNumber*/ &&
        //                model.Confirm)
        //                bondNumber = nextBondNumber;
        //            //// next bond number is not used at all and will remain empty , make it canceled ...
        //            //update by ali alherbade 24-10-2019
        //            //اضافة الصك الي قائمة الصكوك الملغية
        //            //if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) && bondNumber > nextBondNumber &&
        //            //    model.Confirm)
        //            //    UnitOfWork.CanceledBonds.Add(CanceledBondes.New(nextBondNumber.ToString(), model.CreditAccountId,
        //            //        model.Date.ToDateTime(),model.Value,model.Receiver,model.Note/*, ApplicationUser.Id, DateTime.Now*/));
        //        }
        //        else
        //        {
        //            if (model.BondNumber != SaleInvoice.BondNumber && model.Confirm == false)
        //            {
        //                model.Confirm = true;
        //                // return ModelState.AddError(m => model.BondNumber,
        //                //   string.Format(Messages.BondNumberSequenceInterrupted, SaleInvoice.BondNumber));
        //            }

        //            if (model.Confirm == true && model.newBondNumber != model.BondNumber)
        //            {
        //                UnitOfWork.CanceledBonds.Add(CanceledBondes.New(SaleInvoice.BondNumber?.ToString(),
        //                    model.CreditAccountId, model.Date.ToDateTime(), model.Value, model.Receiver, model.Note/*, ApplicationUser.Id, DateTime.Now)*/));
        //                var modifier01 = SaleInvoice.Modify();
        //                if (model.newBondNumber != 0)
        //                    modifier01.BondNumber(model.newBondNumber)
        //                     .PaymentMethod(PaymentMethod.Bond);
        //            }


        //            //  UnitOfWork.CanceledBondes(SaleInvoice.BondNumber.ToString());
        //        }
        //    }
        //    else
        //    {
        //        bondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.CreditAccountId);

        //        if (bondNumber == 0)
        //            return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);
        //    }

        //    if (model.BillId > 0)
        //    {
        //        if (UnitOfWork.SaleInvoices.BondNumberExisted(bondNumber, model.BillId))
        //        {
        //            string str = UnitOfWork.BankReconciliations.BondNumberExisted(bondNumber, true);
        //            return ModelState.AddError(m => model.BondNumber, Messages.BondNumberUsed + " " + str);
        //        }
        //    }
        //    else
        //    {
        //        if (UnitOfWork.BankReconciliations.BondNumberExisted(bondNumber))
        //        {
        //            string str = UnitOfWork.BankReconciliations.BondNumberExisted(bondNumber, true);
        //            return ModelState.AddError(m => model.BondNumber, Messages.BondNumberUsed + " " + str);
        //        }
        //    }

        //var accountingManual = UnitOfWork.AccountingManuals.Find(model.CreditAccountId);

        //    if (accountingManual == null)
        //        return ModelState.AddError(m => model.CreditAccountId, Messages.AccountingManualNotFound);

        //    if (!(UnitOfWork.SaleInvoices.GetByBondNumber(model.BondNumber ?? 0, model.CreditAccountId) != null))
        //        if (bondNumber < accountingManual.BondBeginSequence || bondNumber > accountingManual.BondEndSequence)
        //            return ModelState.AddError(m => model.BondNumber, Messages.BondNumberOutOfRange);

        //    var canceledBond = UnitOfWork.CanceledBonds.GetByBondNumber(bondNumber.ToString());

        //    if (canceledBond != null && model.Confirm == false)
        //    {
        //        model.Confirm = true;
        //        return ModelState.AddError(m => model.BondNumber, Messages.BondNumberIsCanceled);
        //    }

        //    if (canceledBond != null && model.Confirm)
        //        UnitOfWork.CanceledBonds.Remove(canceledBond);

        //    model.Confirm = false;
        //    return true;
        //}

        private bool IsValid(SaleInvoiceFormModel model, SaleInvoice SaleInvoice = null)
        {
            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.FromAccountingManualId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.FromAccountingManualId,
                    Messages.AnalyticalAccountShouldSelected + ", " + Title.CreditAccount);

            if (
                !UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.ToAccountingManualId,
                    Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.ToAccountingManualId,
                    Messages.AnalyticalAccountShouldSelected + ", " + Title.DebtAccount);
            return true;


        }
        //decimal balance;
        //decimal Totalbalance;
        //decimal spent;
        //decimal left;

        //if (SaleInvoice != null &&
        //    SaleInvoice.DebtAccountId == model.ToAccountingManualId )
        //{
        //    balance = UnitOfWork.AuthorizationTransferDetails
        //        .GetNowBalaceForAccount(model.ToAccountingManualId,
        //            ApplicationUser.Year, model.Date.ToDateTime());
        //    Totalbalance = UnitOfWork.AuthorizationTransferDetails
        //       .GetNowBalaceForAccount(model.ToAccountingManualId,
        //           ApplicationUser.Year, model.Date.ToDateTime());
        //    spent = UnitOfWork.AuthorizationTransfers
        //        .GetSpentBalanceForAccount(model.ToAccountingManualId,
        //            ApplicationUser.Year, model.Date.ToDateTime()) - SaleInvoice.Value;

        //    left = Totalbalance - spent;

        //    balance = UnitOfWork.AuthorizationTransferDetails
        //        .GetNowBalaceForAccount(model.ToAccountingManualId,
        //            ApplicationUser.Year);
        //    Totalbalance = UnitOfWork.AuthorizationTransferDetails
        //       .GetNowBalaceForAccount(model.ToAccountingManualId,
        //           ApplicationUser.Year, model.Date.ToDateTime());
        //    spent = UnitOfWork.AuthorizationTransfers
        //        .GetSpentBalanceForAccount(model.ToAccountingManualId,
        //            ApplicationUser.Year) - SaleInvoice.Value;

        //    left = Totalbalance - spent;

        //}

        //balance = UnitOfWork.AuthorizationTransferDetails
        //    .GetNowBalaceForAccount(model.ToAccountingManualId, ApplicationUser.Year
        //        , model.Date.ToDateTime());

        //spent = UnitOfWork.AuthorizationTransfers
        //    .GetSpentBalanceForAccount(model.ToAccountingManualId,
        //        ApplicationUser.Year, model.Date.ToDateTime());
        //Totalbalance = UnitOfWork.AuthorizationTransferDetails
        //  .GetNowBalaceForAccount(model.ToAccountingManualId, ApplicationUser.Year
        //      , model.Date.ToDateTime());
        //left = Totalbalance - spent;


        //balance = UnitOfWork.AuthorizationTransferDetails
        //    .GetNowBalaceForAccount(model.ToAccountingManualId,  ApplicationUser.Year);
        //Totalbalance = UnitOfWork.AuthorizationTransferDetails
        // .GetNowBalaceForAccount(model.ToAccountingManualId, ApplicationUser.Year);
        //spent = UnitOfWork.AuthorizationTransfers
        //    .GetSpentBalanceForAccount(model.ToAccountingManualId, ApplicationUser.Year);

        //left = Totalbalance - spent;


        //private bool CheckTax(SaleInvoiceFormModel model)
        //{
        //    if (model.IncludeTax)
        //    {
        //        if (Settings.TaxAccount <= 0)
        //            return ModelState.AddError(m => model.TaxAccount, Messages.TaxAccountNotSet);

        //        var taxAccount = UnitOfWork.AccountingManuals.Find(Settings.TaxAccount);

        //        if (taxAccount == null)
        //            return ModelState.AddError(m => model.TaxAccount, Messages.TaxAccountNotSet);
        //        var val = Convert.ToDouble(model.Value);
        //        model.TaxAccount = taxAccount.Name;
        //        model.ExtraValue = Settings.Round(model.Value, 0);//GetTaxValue(model.Value);

        //    }
        //    if (model.IncludeStampTax)
        //    {
        //        if (Settings.StampTax <= 0)
        //            return ModelState.AddError(m => model.TaxStampAccount, Messages.TaxAccountNotSet);
        //        var TaxStampAccount = UnitOfWork.AccountingManuals.Find(Settings.StampTaxAccount);
        //        if (TaxStampAccount == null)
        //            return ModelState.AddError(m => model.TaxStampAccount, Messages.TaxAccountNotSet);
        //        var val = Convert.ToDouble(model.Value);
        //        model.TaxStampAccount = TaxStampAccount.Name;
        //        model.TaxStamp = Settings.Round(model.Value, 1);//GetTaxValue(model.Value);


        //    }

        //    return true;
        //}

        //public bool DeleteDtail(SaleInvoiceFormModel model)
        //{
        //    if (!HavePermission(ApplicationUser.Permissions.GovernmentCustody_Edit))
        //        return Fail(RequestState.NoPermission);

        //    if (model.BillId <= 0 || model.DetailForm.SaleInvoiceDetailId <= 0)
        //        return Fail(RequestState.BadRequest);

        //    var governmentCustody = UnitOfWork.SaleInvoices.GetWithDetailsById(model.BillId);

        //    if (governmentCustody == null)
        //        return Fail(RequestState.NotFound);

        //    var detail = governmentCustody.SaleInvoiceDetails.FirstOrDefault(
        //        d => d.SaleInvoiceDetailId == model.DetailForm.SaleInvoiceDetailId);

        //    if (detail == null)
        //        return Fail(RequestState.NotFound);

        //    UnitOfWork.SaleInvoiceDetails.Remove(detail);

        //    if (!UnitOfWork.TryComplete(n => n.GovernmentCustody_Edit))
        //        return Fail(UnitOfWork.Message);

        //    //   Reload(model, SaleInvoice);

        //    return SuccessDelete();
        //}

        //private void Reload(SaleInvoiceFormModel model, SaleInvoice SaleInvoice)
        //{
        //    model.BillId = SaleInvoice.SaleInvoiceId;
        //    model.DetailForm = new SaleInvoiceDetailForm()
        //    {

        //        DetailsGrid = SaleInvoice.SaleInvoiceDetails.ToGrid()
        //    };
        //    model.ImageIds = UnitOfWork.GovernmentCustodies
        //        .GetCustodyImagesIds(model.BillId)
        //        .ToList();
        //}


        public bool Delete(SaleInvoiceFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.SaleInvoice_Delete))
                return Fail(RequestState.NoPermission);

            if (model.saleinvoiceId <= 0)
                return Fail(RequestState.BadRequest);

            var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(model.saleinvoiceId);

            if (SaleInvoice == null)
                return Fail(RequestState.NotFound);

            if (SaleInvoice.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);

            UnitOfWork.SaleInvoices.Remove(SaleInvoice);

            return !UnitOfWork.TryComplete(n => n.SaleInvoice_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }

        public bool Close(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.SaleInvoice_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(id);

            // التحقق من اذن الصرف هل له اعتماد المدير والخزينة والمراجع
            //if (SaleInvoice.AdminApproval != ApprovementType.Approval ||
            //   SaleInvoice.TreasuryApproval != ApprovementType.Approval ||
            //   SaleInvoice.ReferencesApproval != ApprovementType.Approval)
            //{
            //    return false;
            //}


            if (SaleInvoice == null)
                return Fail(RequestState.NotFound);

            if (SaleInvoice.IsClosed)
                return false;

            SaleInvoice.Close(UnitOfWork.Entries.GetMaxNumber(SaleInvoice.Date));

            UnitOfWork.Complete(n => n.SaleInvoice_Close);

            return true;
        }



        public bool Close(SaleInvoiceFormModel model)
            => Close(model.saleinvoiceId) ? Success(Messages.SuccessClose) : Fail(Messages.ErrorClose);

        //public bool Reopen(long id)
        //{
        //    if (!HavePermission(ApplicationUser.Permissions.ClosedBill_Reopen))
        //        return Fail(RequestState.NoPermission);

        //    if (id <= 0)
        //        return Fail(RequestState.BadRequest);

        //    var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(id);

        //    if (SaleInvoice == null)
        //        return Fail(RequestState.NotFound);

        //    if (!SaleInvoice.IsClosed)
        //        return false;

        //    long? entryId;
        //    SaleInvoice.Reopen(out entryId);

        //    var entry = UnitOfWork.Entries.Find(entryId);

        //    if (entry != null)
        //        UnitOfWork.Entries.Remove(entry);

        //    UnitOfWork.Complete(n => n.ClosedBill_Reopen);

        //    return true;
        //}

        //public bool Reopen(SaleInvoiceFormModel model)
        //    => Reopen(model.BillId) ? Success(Messages.SuccessOpened) : Fail(Messages.ErrorOpen);


        //public bool Deport(long id)
        //{
        //    if (!HavePermission(ApplicationUser.Permissions.ClosedBill_Deport))
        //        return Fail(RequestState.NoPermission);

        //    if (id <= 0)
        //        return Fail(RequestState.BadRequest);

        //    var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(id);

        //    if (SaleInvoice == null)
        //        return Fail(RequestState.NotFound);

        //    if (!SaleInvoice.Entry.TryDeport())
        //        return false;

        //    UnitOfWork.Complete(n => n.ClosedBill_Deport);

        //    return true;
        //}

        //public bool Deport(SaleInvoiceFormModel model)
        //    => Deport(model.BillId) ? Success(Messages.SucceedDeport) : Fail(Messages.FailedDeport);

        //public bool UpdateBondSequence(SaleInvoiceFormModel model)
        //{
        //    if (!model.BondSequenceAreValid(ModelState) || model.CreditAccountId <= 0)
        //        return false;

        //    var accountingManual = UnitOfWork.AccountingManuals.Find(model.CreditAccountId);

        //    if (accountingManual == null)
        //        return ModelState.AddError(m => model.CreditAccountId, Messages.AccountingManualNotFound);

        //    accountingManual.AsBank().Set(model.BondBeginSequence ?? 0, model.BondEndSequence ?? 0);

        //    UnitOfWork.Complete(n => n.SaleInvoice_ChangeSequence);

        //    model.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(accountingManual.AccountingManualId);

        //    return Success(Messages.BondSequenceUpdated);
        //}

        //public bool Report(BillBondReportModel model) => true;

        //public BillBondReportModel Report()
        //{
        //    return new BillBondReportModel()
        //    {
        //        BillBondReportGrid = UnitOfWork.SaleInvoices.GetByDate(ApplicationUser.BeginOfMonth, ApplicationUser.NowDate)
        //        .Select(b => new BillBondReportGridRow()
        //        {
        //            Date = b.Date.FormatToString(),
        //            BillBondId = b.SaleInvoiceId,
        //            BondNumber = b.BondNumber.ToString(),
        //            Number = b.Number,
        //            ToAccountingManualName = b.CreditAccount?.Name,
        //            ToAccountingManualNumber = b.CreditAccount?.Number,
        //            Receiver = b.Receiver,
        //            DetailGrid = new HashSet<BillBondDetailGridRow>()
        //            {
        //                new BillBondDetailGridRow()
        //                {
        //                    CostCenterName = b.CostCenter?.Name,
        //                    Value = b.Value,
        //                    ExchangeRate = 1,
        //                    DocumentNumber = string.Empty,
        //                    Notes = string.Empty,
        //                    FromAccountingManualName = b.DebtAccount?.Name,
        //                    FromAccountingManualNumber = b.DebtAccount?.Number,
        //                    AuthorizationNumber = b.Authorization?.Number
        //                }
        //            }
        //        })
        //    };
        //}

        //private static void SaveImages(SaleInvoiceFormModel model, SaleInvoice SaleInvoice)
        //{
        //    foreach (var savedImage in model.SavedImages)
        //    {
        //        var image = SaleInvoiceImage.New(SaleInvoice, savedImage);
        //        SaleInvoice.SaleInvoiceImages.Add(image);
        //    }
        //    model.SavedImages = new List<byte[]>();
        //}
        //private void ReloadImages(SaleInvoiceFormModel model)
        //{
        //    model.ImageIds = UnitOfWork.SaleInvoices
        //        .GetBillImagesIds(model.BillId)
        //        .ToList();
        //}

        //public byte[] LoadImage(long SaleInvoiceImageId)
        //{
        //    if (!HavePermission())
        //        return Null<byte[]>(RequestState.NoPermission);

        //    if (SaleInvoiceImageId <= 0)
        //        return Null<byte[]>(RequestState.BadRequest);

        //    var image = UnitOfWork.SaleInvoices.LoadImage(SaleInvoiceImageId);

        //    return image ?? Null<byte[]>(RequestState.NotFound);
        //}

        //public bool DeleteImage(long SaleInvoiceImageId)
        //{
        //    if (!HavePermission())
        //        return Fail(RequestState.NoPermission);

        //    if (SaleInvoiceImageId <= 0)
        //        return Fail(RequestState.BadRequest);

        //    UnitOfWork.SaleInvoices.RemoveImage(SaleInvoiceImageId);
        //    UnitOfWork.Complete(n => n.SaleInvoice_Edit);
        //    return true;
        //}
        ///// <summary>
        ///// add by ali alherbade 4-7-2019
        ///// اضافة الاعتماد بناءا على نوع الاعتماد المرسل 
        ///// 
        ///// </summary>
        ///// <param name="id">رقم اذن الصرف</param>
        ///// <param name="approvementType">نوع الاعتماد</param>
        ///// <returns></returns>
        //public bool Approval(long id, ApprovementType approvementType)
        //{
        //    if (!HavePermission(ApplicationUser.Permissions.SaleInvoice_Close))
        //        return Fail(RequestState.NoPermission);

        //    if (id <= 0)
        //        return Fail(RequestState.BadRequest);

        //    var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(id);

        //    if (SaleInvoice == null)
        //        return Fail(RequestState.NotFound);

        //    // التحقق اذا كان تساوي اعتماد المدير
        //    if (ApprovementType.adminApproval == approvementType)
        //    {
        //        SaleInvoice.adminApproval(id);
        //        UnitOfWork.Complete(n => n.SaleInvoice_AdminApproval);
        //    }


        //    // التحقق اذا كان تساوي اعتماد المراجع
        //    if (ApprovementType.referencesApproval == approvementType)
        //    {
        //        SaleInvoice.referencesApproval(id);
        //        UnitOfWork.Complete(n => n.SaleInvoice_ReferencesApproval);
        //    }

        //    // التحقق اذا كان تساوي اعتماد الخزينة

        //    if (ApprovementType.treasuryApproval == approvementType)
        //    {
        //        SaleInvoice.treasuryApproval(id);
        //        UnitOfWork.Complete(n => n.SaleInvoice_TreasuryApproval);
        //    }

        //    return true;
        //}

        //public bool Search(SaleInvoiceIndexModel model)
        //{
        //    //if (!ApplicationUser.Permissions.SaleInvoice_AdminApproval)
        //    //    return Fail(RequestState.NoPermission);

        //    if (!ModelState.IsValid(model))
        //        return false;

        //    if (model == null)
        //        return false;

        //    var resualt = UnitOfWork.SaleInvoices.GetBills(true, ApplicationUser.Year);

        //    if (resualt == null)
        //        return ModelState.AddError(m => model.approvementType, Messages.IsNotSaleInvoice);

        //    //if (model.approvementType == ApprovementType.adminApproval)
        //    //    resualt = resualt.Where(r => r.AdminApproval = ApprovementType.Approval);

        //    //if (model.approvementType == ApprovementType.referencesApproval)
        //    //    resualt = resualt.Where(r => r.ReferencesApproval = ApprovementType.Approval);

        //    //if (model.approvementType == ApprovementType.treasuryApproval)
        //    //    resualt = resualt.Where(r => r.TreasuryApproval = ApprovementType.Approval);

        //    model.BillGrid = resualt.ToGrid();
        //    return true;
        //}

        //public bool rejected(long id, ApprovementType approvementType, string note)
        //{
        //    if (!HavePermission(ApplicationUser.Permissions.SaleInvoice_Close))
        //        return Fail(RequestState.NoPermission);

        //    if (id <= 0)
        //        return Fail(RequestState.BadRequest);

        //    var SaleInvoice = UnitOfWork.SaleInvoices.GetWithDetailsById(id);

        //    if (SaleInvoice == null)
        //        return Fail(RequestState.NotFound);

        //    // التحقق اذا كان تساوي اعتماد المدير
        //    if (ApprovementType.adminApproval == approvementType)
        //    {
        //        SaleInvoice.rejected(approvementType, note);
        //        UnitOfWork.Complete(n => n.SaleInvoice_AdminApproval);
        //    }


        //    // التحقق اذا كان تساوي اعتماد المراجع
        //    if (ApprovementType.referencesApproval == approvementType)
        //    {
        //        SaleInvoice.rejected(approvementType, note);
        //        UnitOfWork.Complete(n => n.SaleInvoice_ReferencesApproval);
        //    }

        //    // التحقق اذا كان تساوي اعتماد الخزينة

        //    if (ApprovementType.treasuryApproval == approvementType)
        //    {
        //        SaleInvoice.rejected(approvementType, note);
        //        UnitOfWork.Complete(n => n.SaleInvoice_TreasuryApproval);
        //    }

        //    return true;
        //}
    }
}