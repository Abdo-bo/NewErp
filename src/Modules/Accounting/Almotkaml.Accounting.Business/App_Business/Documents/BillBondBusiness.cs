using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using System.Linq;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class BillBondBusiness : Business, IBillBondBusiness
    {
        internal BillBondBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.BillBond && !Settings.GovernmentShapeBill && permission;

        public BillBondIndexModel Index()
        {
            if (!HavePermission())
                return Null<BillBondIndexModel>(RequestState.NoPermission);

            return new BillBondIndexModel()
            {
                BillGrid = UnitOfWork.BillBonds.GetBills(false).ToGrid(),
                CanCreate = ApplicationUser.Permissions.BillBond_Create,
                CanEdit = ApplicationUser.Permissions.BillBond_Edit,
                CanDelete = ApplicationUser.Permissions.BillBond_Delete,
                CanClose = ApplicationUser.Permissions.BillBond_Close,
            };
        }

        public BillBondFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.BillBond_Create))
                return Null<BillBondFormModel>(RequestState.NoPermission);

            return new BillBondFormModel()
            {
                CanSubmit = true,
                CanClose = false,
                Confirm = false,
                CanChangeBondSequence = ApplicationUser.Permissions.BillBond_ChangeSequence,
                Number = UnitOfWork.BillBonds.GetMaxNumber(),
                Date = ApplicationUser.NowDate.FormatToString(),
                DetailForm = new BillDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    FromManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    }
                },
                ToManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
            };
        }

        public BillBondFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<BillBondFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<BillBondFormModel>(RequestState.BadRequest);

            var billBond = UnitOfWork.BillBonds.GetWithDetailsById(id);

            if (billBond == null)
                return Null<BillBondFormModel>(RequestState.NotFound);

            var balance = UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(billBond.ToAccountingManualId);

            return new BillBondFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.BillBond_Edit && !billBond.IsClosed,
                CanClose = ApplicationUser.Permissions.BillBond_Close && !billBond.IsClosed,
                Confirm = false,
                Number = billBond.Number,
                Date = billBond.Date.FormatToString(),
                DetailForm = new BillDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    FromManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    },
                    BillDetailsGrid = billBond.BillBondDetails.ToGrid()
                },
                ToManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid(),
                    AccountingManualId = billBond.ToAccountingManualId,
                    Balance = balance.Value,
                    Net = balance.Net,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                BondNumber = billBond.BondNumber,
                BillId = billBond.BillBondId,
                Receiver = billBond.Receiver,
                CanReopen = ApplicationUser.Permissions.ClosedBill_Reopen && billBond.IsClosed,
                CanDeport = ApplicationUser.Permissions.ClosedBill_Deport && billBond.IsClosed,
                CanChangeBondSequence = ApplicationUser.Permissions.BillBond_ChangeSequence,
                BondBeginSequence = billBond.ToAccountingManual.AsBank().BondBeginSequence,
                BondEndSequence = billBond.ToAccountingManual.AsBank().BondEndSequence,
                Statement = billBond.Statement
            };
        }

        public void Refresh(BillBondFormModel model, bool accountingManualChanged = false)
        {
            model.CanChangeBondSequence = ApplicationUser.Permissions.BillBond_ChangeSequence;

            var balance = model.ToAccountingManualId > 0
                ? UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(model.ToAccountingManualId)
                : new TreasuryAndBankBalanceDto();

            model.ToManualForm.Balance = balance.Value;
            model.ToManualForm.Net = balance.Net;

            var accountingManual = model.ToAccountingManualId > 0
                ? UnitOfWork.AccountingManuals.Find(model.ToAccountingManualId)
                : null;

            if (accountingManualChanged && accountingManual != null)
            {
                model.BondBeginSequence = accountingManual.AsBank().BondBeginSequence;
                model.BondEndSequence = accountingManual.AsBank().BondEndSequence;
                model.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.ToAccountingManualId);

                if (model.BondNumber < model.BondBeginSequence || model.BondNumber > model.BondEndSequence)
                    ModelState.AddError(m => model.BondNumber, Messages.BondNumberOutOfRange);
            }

            model.DetailForm.AuthorizationBalance = !string.IsNullOrWhiteSpace(model.DetailForm.AuthorizationNumber)
                ? UnitOfWork.Authorizations
                    .GetAuthorizationNumberBalance(model.DetailForm.AuthorizationNumber)
                : 0;
            model.DetailForm.AuthorizationNet = !string.IsNullOrWhiteSpace(model.DetailForm.AuthorizationNumber)
                ? UnitOfWork.Authorizations
                    .GetAuthorizationNumberNet(model.DetailForm.AuthorizationNumber)
                : 0;
        }

        public bool Save(BillBondFormModel model) => model.BillId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(BillBondFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillBond_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!ApplicationUser.Permissions.BillBond_EditDate)
                model.Date = ApplicationUser.NowDate.FormatToString();

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (LimitExceeded(UnitOfWork.BillBonds))
                return false;


            if (!IsValid(model, 0))
                return false;

            long bondNumber;
            if (!BondNumberValidate(model, out bondNumber))
                return false;

            var billBond = BillBond.New()
                .WithBondNumber(bondNumber)
                .WithReceiver(model.Receiver)
                .WithStatement(model.Statement)
                .WithNumber(UnitOfWork.BillBonds.GetMaxNumber())
                .WithDate(model.Date.ToDateTime())
                .GoesToAccountingManualId(model.ToAccountingManualId)
                .Biuld();


            if (!CreateDetail(model, billBond))
                return false;

            UnitOfWork.BillBonds.Add(billBond);

            UnitOfWork.Complete(n => n.BillBond_Create);

            ReloadGrid(model, billBond);

            return SuccessCreate();
        }

        private bool Edit(BillBondFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillBond_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, model.DetailForm.BillDetailId))
                return false;

            var billBond = UnitOfWork.BillBonds.GetWithDetailsById(model.BillId);

            if (billBond == null)
                return Fail(RequestState.NotFound);

            if (billBond.IsClosed)
                return Fail(Messages.CannotEditClosedBill);

            long bondNumber;
            if (!BondNumberValidate(model, out bondNumber))
                return false;

            var modifier = billBond.Modify()
                .Receiver(model.Receiver)
                .WithStatement(model.Statement)
                .ToAccountingManual(model.ToAccountingManualId, bondNumber);

            if (ApplicationUser.Permissions.BillBond_EditDate)
                modifier.Date(model.Date.ToDateTime());

            if (ApplicationUser.Permissions.BillBond_ChangeSequence)
                modifier.BondNumber(bondNumber);

            modifier.Confirm();

            var isDone = model.DetailForm.BillDetailId > 0
                ? EditDetail(model, billBond)
                : CreateDetail(model, billBond);

            if (!isDone)
                return false;

            UnitOfWork.Complete(n => n.BillBond_Edit);

            ReloadGrid(model, billBond);

            return SuccessEdit();
        }

        private bool CreateDetail(BillBondFormModel model, BillBond billBond)
        {
            billBond.BillBondDetails.Add(BillBondDetail.New()
                .WithBillBond(billBond)
                .ComeFromAccountingManualId(model.DetailForm.FromAccountingManualId)
                .WithCostCenterId(model.DetailForm.CostCenterId)
                .WithValue(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .AuthorizationNumber(model.DetailForm.AuthorizationNumber)
                .WithNotes(model.DetailForm.Notes)
                .WithDocumentNumber(model.DetailForm.DocumentNumber)
                .WithDeduction(model.DetailForm.Deduction)
                .Biuld());

            return true;
        }

        private bool EditDetail(BillBondFormModel model, BillBond billBond)
        {
            var detail = billBond.BillBondDetails
                .FirstOrDefault(d => d.BillBondDetailId == model.DetailForm.BillDetailId);

            if (detail == null)
                return Fail(Messages.DetailNotFound);

            detail.Modify()
                .ComeFromAccountingManual(model.DetailForm.FromAccountingManualId)
                .CostCenter(model.DetailForm.CostCenterId)
                .AuthorizationNumber(model.DetailForm.AuthorizationNumber)
                .DocumentNumber(model.DetailForm.DocumentNumber)
                .Value(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .Notes(model.DetailForm.Notes)
                .WithDeduction(model.DetailForm.Deduction)
                .Confirm();

            return true;
        }

        private bool IsValid(BillBondFormModel model, long detailId)
        {
            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.ToAccountingManualId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.ToAccountingManualId, Messages.AnalyticalAccountShouldSelected);

            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.DetailForm.FromAccountingManualId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.DetailForm.FromAccountingManualId, Messages.AnalyticalAccountShouldSelected);

            if (model.DetailForm.HaveAuthorizationNumber)
            {
                var balance = UnitOfWork.Authorizations
                    .GetAuthorizationNumberBalance(model.DetailForm.AuthorizationNumber);

                if (detailId > 0)
                {
                    var detail = UnitOfWork.BillCashDetails.Find(detailId);

                    if (detail == null)
                        return Fail(RequestState.NotFound);

                    if (model.DetailForm.Value > balance + detail.Value)
                        return ModelState.AddError(m => model.DetailForm.AuthorizationNumber, Messages.AuthorizationNumberNoBalance);
                }
                else
                {
                    if (model.DetailForm.Value > balance)
                        return ModelState.AddError(m => model.DetailForm.AuthorizationNumber, Messages.AuthorizationNumberNoBalance);
                }
            }

            if (model.Confirm)
                return true;

            var historyGrid = UnitOfWork.BillBondDetails
                .GetByDocumentNumber(model.DetailForm.DocumentNumber, detailId)
                .ToGrid();

            if (!historyGrid.Any())
                return true;

            model.Confirm = true;
            model.DetailForm.HistoryGrid = historyGrid;
            return ModelState.AddError(m => model.DetailForm.DocumentNumber, Messages.DocumentNumberExisted);
        }

        public bool SelectDetail(BillBondFormModel model)
        {
            if (model.DetailForm.BillDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var detail = UnitOfWork.BillBondDetails.Find(model.DetailForm.BillDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            model.DetailForm.AuthorizationNumber = detail.AuthorizationNumber;
            model.DetailForm.HaveAuthorizationNumber = !string.IsNullOrWhiteSpace(detail.AuthorizationNumber);

            if (model.DetailForm.HaveAuthorizationNumber)
            {
                model.DetailForm.AuthorizationBalance = UnitOfWork.Authorizations
                    .GetAuthorizationNumberBalance(detail.AuthorizationNumber);

                model.DetailForm.AuthorizationNet = UnitOfWork.Authorizations
                    .GetAuthorizationNumberNet(detail.AuthorizationNumber);
            }

            model.DetailForm.CostCenterId = detail.CostCenterId;
            model.DetailForm.DocumentNumber = detail.DocumentNumber;
            model.DetailForm.ExchangeRate = detail.ExchangeRate;
            model.DetailForm.Value = detail.Value;
            model.DetailForm.Notes = detail.Notes;

            model.DetailForm.FromManualForm = new AccountingManualForm()
            {
                Balance = UnitOfWork.AccountingManuals.GetTotalBalance(detail.FromAccountingManualId, Settings.SingleAnalyticalLevel),
                AccountingManualId = detail.FromAccountingManualId,
                Grid = model.DetailForm.FromManualForm.Grid,
                SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
            };

            return true;
        }

        public bool DeleteDetail(BillBondFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillBond_Edit))
                return Fail(RequestState.NoPermission);

            if (model.DetailForm.BillDetailId <= 0 || model.BillId <= 0)
                return Fail(RequestState.BadRequest);

            var billBond = UnitOfWork.BillBonds.GetWithDetailsById(model.BillId);

            if (billBond == null)
                return Fail(RequestState.NotFound);

            if (billBond.IsClosed)
                return Fail(Messages.CannotEditClosedBill);

            var detail = billBond.BillBondDetails
                .FirstOrDefault(d => d.BillBondDetailId == model.DetailForm.BillDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.BillBondDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.BillBond_Edit))
                return Fail(UnitOfWork.Message);

            ReloadGrid(model, billBond);

            return SuccessDelete();
        }

        public bool Delete(BillBondFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillBond_Delete))
                return Fail(RequestState.NoPermission);

            if (model.BillId <= 0)
                return Fail(RequestState.BadRequest);

            var billBond = UnitOfWork.BillBonds.GetWithDetailsById(model.BillId);

            if (billBond == null)
                return Fail(RequestState.NotFound);

            if (billBond.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);

            UnitOfWork.BillBonds.Remove(billBond);

            return !UnitOfWork.TryComplete(n => n.BillBond_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }

        public bool Close(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillBond_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var billBond = UnitOfWork.BillBonds.GetWithDetailsById(id);

            if (billBond == null)
                return Fail(RequestState.NotFound);

            if (billBond.IsClosed)
                return false;

            billBond.Close(UnitOfWork.Entries.GetMaxNumber(billBond.Date));

            UnitOfWork.Complete(n => n.BillBond_Close);

            return true;
        }

        public bool Close(BillBondFormModel model)
            => Close(model.BillId) ? Success(Messages.SuccessClose) : Fail(Messages.ErrorClose);

        public bool Reopen(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedBill_Reopen))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var billBond = UnitOfWork.BillBonds.GetWithDetailsById(id);

            if (billBond == null)
                return Fail(RequestState.NotFound);

            if (!billBond.IsClosed)
                return false;

            long? entryId;
            billBond.Reopen(out entryId);

            var entry = UnitOfWork.Entries.Find(entryId);

            if (entry != null)
                UnitOfWork.Entries.Remove(entry);

            UnitOfWork.Complete(n => n.ClosedBill_Reopen);

            return true;
        }

        public bool Reopen(BillBondFormModel model)
            => Reopen(model.BillId) ? Success(Messages.SuccessOpened) : Fail(Messages.ErrorOpen);


        public bool Deport(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedBill_Deport))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var billBond = UnitOfWork.BillBonds.GetWithDetailsById(id);

            if (billBond == null)
                return Fail(RequestState.NotFound);

            if (!billBond.Entry.TryDeport())
                return false;

            UnitOfWork.Complete(n => n.ClosedBill_Deport);

            return true;
        }

        public bool Deport(BillBondFormModel model)
            => Deport(model.BillId) ? Success(Messages.SucceedDeport) : Fail(Messages.FailedDeport);

        public bool UpdateBondSequence(BillBondFormModel model)
        {
            if (!model.BondSequenceAreValid(ModelState) || model.ToAccountingManualId <= 0)
                return false;

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.ToAccountingManualId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.ToAccountingManualId, Messages.AccountingManualNotFound);

            accountingManual.AsBank().Set(model.BondBeginSequence, model.BondEndSequence);

            UnitOfWork.Complete(n => n.BillBond_ChangeSequence);

            model.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(accountingManual.AccountingManualId);

            return Success(Messages.BondSequenceUpdated);
        }

        public bool Report(BillBondReportModel model) => true;

        public BillBondReportModel Report()
        {
            return new BillBondReportModel()
            {
                BillBondReportGrid = UnitOfWork.BillBonds.GetByDate(ApplicationUser.BeginOfMonth, ApplicationUser.NowDate)
                .Select(b => new BillBondReportGridRow()
                {
                    Date = b.Date.FormatToString(),
                    BillBondId = b.BillBondId,
                    BondNumber = b.BondNumber.ToString(),
                    Number = b.Number,
                    ToAccountingManualName = b.ToAccountingManual?.Name,
                    ToAccountingManualNumber = b.ToAccountingManual?.Number,
                    Receiver = b.Receiver,
                    DetailGrid = b.BillBondDetails.Select(d => new BillBondDetailGridRow()
                    {
                        CostCenterName = d.CostCenter?.Name,
                        Value = d.Value,
                        ExchangeRate = d.ExchangeRate,
                        DocumentNumber = d.DocumentNumber,
                        Notes = d.Notes,
                        FromAccountingManualName = d.FromAccountingManual?.Name,
                        FromAccountingManualNumber = d.FromAccountingManual?.Number,
                        AuthorizationNumber = d.AuthorizationNumber
                    })
                })
            };
        }


        private void ReloadGrid(BillBondFormModel model, BillBond billBond)
        {
            model.DetailForm = new BillDetailForm()
            {
                BillDetailsGrid = billBond.BillBondDetails.ToGrid(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                FromManualForm = model.DetailForm.FromManualForm
            };
            model.BillId = billBond.BillBondId;
        }


        private bool BondNumberValidate(BillBondFormModel model, out long bondNumber)
        {
            if (ApplicationUser.Permissions.BillBond_ChangeSequence)
            {
                bondNumber = model.BondNumber;

                if (bondNumber <= 0)
                    return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);
            }
            else
            {
                bondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.ToAccountingManualId);

                if (bondNumber == 0)
                    return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);

            }

            if (model.BillId > 0)
            {
                if (UnitOfWork.BillBonds.BondNumberExisted(bondNumber, model.BillId))
                    return ModelState.AddError(m => model.BondNumber, Messages.BondNumberUsed);
            }
            else
            {
                if (UnitOfWork.BankReconciliations.BondNumberExisted(bondNumber))
                    return ModelState.AddError(m => model.BondNumber, Messages.BondNumberUsed);
            }


            var accountingManual = UnitOfWork.AccountingManuals.Find(model.ToAccountingManualId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.ToAccountingManualId, Messages.AccountingManualNotFound);

            if (bondNumber < accountingManual.BondBeginSequence || bondNumber > accountingManual.BondEndSequence)
                return ModelState.AddError(m => model.BondNumber, Messages.BondNumberOutOfRange);

            return true;
        }
    }
}