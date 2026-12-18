using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class ReceiptBondBusiness : Business, IReceiptBondBusiness
    {
        internal ReceiptBondBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.ReceiptBond && permission;

        public ReceiptBondIndexModel Index()
        {
            if (!HavePermission())
                return Null<ReceiptBondIndexModel>(RequestState.NoPermission);

            return new ReceiptBondIndexModel()
            {
                ReceiptGrid = UnitOfWork.ReceiptBonds.GetReceipts(false).ToGrid(),
                CanCreate = ApplicationUser.Permissions.ReceiptBond_Create,
                CanEdit = ApplicationUser.Permissions.ReceiptBond_Edit,
                CanDelete = ApplicationUser.Permissions.ReceiptBond_Delete,
                CanClose = ApplicationUser.Permissions.ReceiptBond_Close,
            };
        }

        public ReceiptBondFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptBond_Create))
                return Null<ReceiptBondFormModel>(RequestState.NoPermission);

            return new ReceiptBondFormModel()
            {
                CanSubmit = true,
                CanClose = false,
                Confirm = false,
                Number = UnitOfWork.ReceiptBonds.GetMaxNumber(),
                Date = ApplicationUser.NowDate.FormatToString(),
                DetailForm = new ReceiptDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    ToManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    }
                },
                FromManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                }
            };
        }

        public ReceiptBondFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<ReceiptBondFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<ReceiptBondFormModel>(RequestState.BadRequest);

            var receiptBond = UnitOfWork.ReceiptBonds.GetWithDetailsById(id);

            if (receiptBond == null)
                return Null<ReceiptBondFormModel>(RequestState.NotFound);

            var balance = UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(receiptBond.FromAccountingManualId);

            return new ReceiptBondFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.ReceiptBond_Edit && !receiptBond.IsClosed,
                CanClose = ApplicationUser.Permissions.ReceiptBond_Close && !receiptBond.IsClosed,
                Confirm = false,
                Number = receiptBond.Number,
                Date = receiptBond.Date.FormatToString(),
                DetailForm = new ReceiptDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    ToManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    },
                    ReceiptDetailsGrid = receiptBond.ReceiptBondDetails.ToGrid()
                },
                FromManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid(),
                    AccountingManualId = receiptBond.FromAccountingManualId,
                    Balance = balance.Value,
                    Net = balance.Net,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                BondNumber = receiptBond.BondNumber,
                ReceiptId = receiptBond.ReceiptBondId,
                Receiver = receiptBond.Receiver,
                CanReopen = ApplicationUser.Permissions.ClosedReceipt_Reopen && receiptBond.IsClosed,
                CanDeport = ApplicationUser.Permissions.ClosedReceipt_Deport && receiptBond.IsClosed,
                Statement = receiptBond.Statement
            };
        }

        public void Refresh(ReceiptBondFormModel model)
        {
            var balance = model.FromAccountingManualId > 0
                ? UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(model.FromAccountingManualId)
                : new TreasuryAndBankBalanceDto();

            model.FromManualForm.Balance = balance.Value;
            model.FromManualForm.Net = balance.Net;

            model.DetailForm.AuthorizationBalance = string.IsNullOrWhiteSpace(model.DetailForm.AuthorizationNumber)
                ? 0
                : UnitOfWork.Authorizations
                    .GetAuthorizationNumberBalance(model.DetailForm.AuthorizationNumber);
            model.DetailForm.AuthorizationNet = string.IsNullOrWhiteSpace(model.DetailForm.AuthorizationNumber)
                ? 0
                : UnitOfWork.Authorizations
                    .GetAuthorizationNumberNet(model.DetailForm.AuthorizationNumber);
        }

        public bool Save(ReceiptBondFormModel model) => model.ReceiptId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(ReceiptBondFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptBond_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!ApplicationUser.Permissions.ReceiptBond_EditDate)
                model.Date = ApplicationUser.NowDate.FormatToString();

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, 0))
                return false;

            if (LimitExceeded(UnitOfWork.ReceiptBonds))
                return false;

            var receiptBond = ReceiptBond.New()
                .WithBondNumber(model.BondNumber)
                .WithReceiver(model.Receiver)
                .WithStatement(model.Statement)
                .WithNumber(UnitOfWork.ReceiptBonds.GetMaxNumber())
                .WithDate(model.Date.ToDateTime())
                .GoesFromAccountingManualId(model.FromAccountingManualId)
                .Biuld();

            if (!CreateDetail(model, receiptBond))
                return false;

            UnitOfWork.ReceiptBonds.Add(receiptBond);

            UnitOfWork.Complete(n => n.ReceiptBond_Create);

            ReloadGrid(model, receiptBond);

            return SuccessCreate();
        }

        private bool Edit(ReceiptBondFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptBond_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, model.DetailForm.ReceiptDetailId))
                return false;

            var receiptBond = UnitOfWork.ReceiptBonds.GetWithDetailsById(model.ReceiptId);

            if (receiptBond == null)
                return Fail(RequestState.NotFound);

            if (receiptBond.IsClosed)
                return Fail(Messages.CannotEditClosedReceipt);

            var modifier = receiptBond.Modify()
                .BondNumber(model.BondNumber)
                .FromAccountingManual(model.FromAccountingManualId)
                .Receiver(model.Receiver)
                .WithStatement(model.Statement);

            if (ApplicationUser.Permissions.ReceiptBond_EditDate)
                modifier.Date(model.Date.ToDateTime());

            modifier.Confirm();


            var isDone = model.DetailForm.ReceiptDetailId > 0
                ? EditDetail(model, receiptBond)
                : CreateDetail(model, receiptBond);

            if (!isDone)
                return false;

            UnitOfWork.Complete(n => n.ReceiptBond_Edit);

            ReloadGrid(model, receiptBond);

            return SuccessEdit();
        }

        private bool CreateDetail(ReceiptBondFormModel model, ReceiptBond receiptBond)
        {

            receiptBond.ReceiptBondDetails.Add(ReceiptBondDetail.New()
                .WithReceiptBond(receiptBond)
                .ComeToAccountingManualId(model.DetailForm.ToAccountingManualId)
                .WithCostCenterId(model.DetailForm.CostCenterId)
                .WithValue(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .AuthorizationNumber(model.DetailForm.AuthorizationNumber)
                .WithNotes(model.DetailForm.Notes)
                .WithDocumentNumber(model.DetailForm.DocumentNumber)
                .Biuld());

            return true;
        }

        private bool EditDetail(ReceiptBondFormModel model, ReceiptBond receiptBond)
        {
            var detail = receiptBond.ReceiptBondDetails
                .FirstOrDefault(d => d.ReceiptBondDetailId == model.DetailForm.ReceiptDetailId);

            if (detail == null)
                return Fail(Messages.DetailNotFound);

            detail.Modify()
                .ComeToAccountingManual(model.DetailForm.ToAccountingManualId)
                .CostCenter(model.DetailForm.CostCenterId)
                .AuthorizationNumber(model.DetailForm.AuthorizationNumber)
                .DocumentNumber(model.DetailForm.DocumentNumber)
                .Value(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .Notes(model.DetailForm.Notes)
                .Confirm();

            return true;
        }

        private bool IsValid(ReceiptBondFormModel model, long detailId)
        {
            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.FromAccountingManualId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.FromAccountingManualId, Messages.AnalyticalAccountShouldSelected);

            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.DetailForm.ToAccountingManualId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.DetailForm.ToAccountingManualId, Messages.AnalyticalAccountShouldSelected);

            if (model.DetailForm.HaveAuthorizationNumber)
            {
                var balance = UnitOfWork.Authorizations
                    .GetAuthorizationNumberBalance(model.DetailForm.AuthorizationNumber);

                model.DetailForm.AuthorizationBalance = balance;
            }

            if (model.Confirm)
                return true;

            var historyGrid = UnitOfWork.ReceiptBondDetails
                .GetByDocumentNumber(model.DetailForm.DocumentNumber, detailId)
                .ToGrid();

            if (!historyGrid.Any())
                return true;

            model.Confirm = true;
            model.DetailForm.HistoryGrid = historyGrid;
            return ModelState.AddError(m => model.DetailForm.DocumentNumber, Messages.DocumentNumberExisted);
        }

        public bool SelectDetail(ReceiptBondFormModel model)
        {
            if (model.DetailForm.ReceiptDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var detail = UnitOfWork.ReceiptBondDetails.Find(model.DetailForm.ReceiptDetailId);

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
            model.DetailForm.ToManualForm = new AccountingManualForm()
            {
                Balance = UnitOfWork.AccountingManuals.GetTotalBalance(detail.ToAccountingManualId, Settings.SingleAnalyticalLevel),
                AccountingManualId = detail.ToAccountingManualId,
                Grid = model.DetailForm.ToManualForm.Grid,
                SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
            };

            return true;
        }

        public bool DeleteDetail(ReceiptBondFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptBond_Edit))
                return Fail(RequestState.NoPermission);

            if (model.DetailForm.ReceiptDetailId <= 0 || model.ReceiptId <= 0)
                return Fail(RequestState.BadRequest);

            var receiptBond = UnitOfWork.ReceiptBonds.GetWithDetailsById(model.ReceiptId);

            if (receiptBond == null)
                return Fail(RequestState.NotFound);

            if (receiptBond.IsClosed)
                return Fail(Messages.CannotEditClosedReceipt);

            var detail = receiptBond.ReceiptBondDetails
                .FirstOrDefault(d => d.ReceiptBondDetailId == model.DetailForm.ReceiptDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.ReceiptBondDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.ReceiptBond_Edit))
                return Fail(UnitOfWork.Message);

            ReloadGrid(model, receiptBond);

            return SuccessDelete();
        }

        public bool Delete(ReceiptBondFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptBond_Delete))
                return Fail(RequestState.NoPermission);

            if (model.ReceiptId <= 0)
                return Fail(RequestState.BadRequest);

            var receiptBond = UnitOfWork.ReceiptBonds.GetWithDetailsById(model.ReceiptId);

            if (receiptBond == null)
                return Fail(RequestState.NotFound);

            if (receiptBond.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);


            UnitOfWork.ReceiptBonds.Remove(receiptBond);

            return !UnitOfWork.TryComplete(n => n.ReceiptBond_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }

        public bool Close(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptBond_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var receiptBond = UnitOfWork.ReceiptBonds.GetWithDetailsById(id);

            if (receiptBond == null)
                return Fail(RequestState.NotFound);

            if (receiptBond.IsClosed)
                return false;

            receiptBond.Close(UnitOfWork.Entries.GetMaxNumber(receiptBond.Date));

            UnitOfWork.Complete(n => n.ReceiptBond_Close);

            return true;
        }

        public bool Close(ReceiptBondFormModel model)
            => Close(model.ReceiptId) ? Success(Messages.SuccessClose) : Fail(Messages.ErrorClose);

        public bool Reopen(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedReceipt_Reopen))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var receiptBond = UnitOfWork.ReceiptBonds.GetWithDetailsById(id);

            if (receiptBond == null)
                return Fail(RequestState.NotFound);

            if (!receiptBond.IsClosed)
                return false;

            long? entryId;
            receiptBond.Reopen(out entryId);

            var entry = UnitOfWork.Entries.Find(entryId);

            if (entry != null)
                UnitOfWork.Entries.Remove(entry);

            UnitOfWork.Complete(n => n.ClosedReceipt_Reopen);

            return true;
        }

        public bool Reopen(ReceiptBondFormModel model)
            => Reopen(model.ReceiptId) ? Success(Messages.SuccessOpened) : Fail(Messages.ErrorOpen);


        public bool Deport(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedReceipt_Deport))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var receiptBond = UnitOfWork.ReceiptBonds.GetWithDetailsById(id);

            if (receiptBond == null)
                return Fail(RequestState.NotFound);

            if (!receiptBond.Entry.TryDeport())
                return false;

            UnitOfWork.Complete(n => n.ClosedReceipt_Deport);

            return true;
        }

        public bool Deport(ReceiptBondFormModel model)
            => Deport(model.ReceiptId) ? Success(Messages.SucceedDeport) : Fail(Messages.FailedDeport);

        public bool Report(ReceiptBondReportModel model)
        {
            return true;
        }

        public ReceiptBondReportModel Report()
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptBond))
                return Null<ReceiptBondReportModel>(RequestState.NoPermission);

            return new ReceiptBondReportModel()
            {
                ReceiptBondReportGrid = UnitOfWork.ReceiptBonds.GetByDate(ApplicationUser.BeginOfMonth, ApplicationUser.NowDate)
                .Select(b => new ReceiptBondReportGridRow()
                {
                    Date = b.Date.FormatToString(),
                    ReceiptBondId = b.ReceiptBondId,
                    BondNumber = b.BondNumber,
                    Number = b.Number,
                    FromAccountingManualName = b.FromAccountingManual?.Name,
                    FromAccountingManualNumber = b.FromAccountingManual?.Number,
                    Receiver = b.Receiver,
                    DetailGrid = b.ReceiptBondDetails.Select(d => new ReceiptBondDetailGridRow()
                    {
                        CostCenterName = d.CostCenter?.Name,
                        Value = d.Value,
                        ExchangeRate = d.ExchangeRate,
                        DocumentNumber = d.DocumentNumber,
                        Notes = d.Notes,
                        ToAccountingManualName = d.ToAccountingManual?.Name,
                        ToAccountingManualNumber = d.ToAccountingManual?.Number,
                        AuthorizationNumber = d.AuthorizationNumber
                    })
                })
            };
        }


        private void ReloadGrid(ReceiptBondFormModel model, ReceiptBond receiptBond)
        {
            model.DetailForm = new ReceiptDetailForm()
            {
                ReceiptDetailsGrid = receiptBond.ReceiptBondDetails.ToGrid(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                ToManualForm = model.DetailForm.ToManualForm
            };
            model.ReceiptId = receiptBond.ReceiptBondId;
        }
    }
}