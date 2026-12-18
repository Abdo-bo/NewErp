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
    public sealed class ReceiptCashBusiness : Business, IReceiptCashBusiness
    {
        internal ReceiptCashBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.ReceiptCash && permission;

        public ReceiptCashIndexModel Index()
        {
            if (!HavePermission())
                return Null<ReceiptCashIndexModel>(RequestState.NoPermission);

            return new ReceiptCashIndexModel()
            {
                ReceiptGrid = UnitOfWork.ReceiptCashs.GetReceipts(false).ToGrid(),
                CanCreate = ApplicationUser.Permissions.ReceiptCash_Create,
                CanEdit = ApplicationUser.Permissions.ReceiptCash_Edit,
                CanDelete = ApplicationUser.Permissions.ReceiptCash_Delete,
                CanClose = ApplicationUser.Permissions.ReceiptCash_Close,
            };
        }

        public ReceiptCashFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptCash_Create))
                return Null<ReceiptCashFormModel>(RequestState.NoPermission);

            return new ReceiptCashFormModel()
            {
                CanSubmit = true,
                CanClose = false,
                Confirm = false,
                Number = UnitOfWork.ReceiptCashs.GetMaxNumber(),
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
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Treasuries).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                }
            };
        }

        public ReceiptCashFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<ReceiptCashFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<ReceiptCashFormModel>(RequestState.BadRequest);

            var receiptCash = UnitOfWork.ReceiptCashs.GetWithDetailsById(id);

            if (receiptCash == null)
                return Null<ReceiptCashFormModel>(RequestState.NotFound);

            var balance = UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(receiptCash.FromAccountingManualId);

            return new ReceiptCashFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.ReceiptCash_Edit && !receiptCash.IsClosed,
                CanClose = ApplicationUser.Permissions.ReceiptCash_Close && !receiptCash.IsClosed,
                Confirm = false,
                Number = receiptCash.Number,
                Date = receiptCash.Date.FormatToString(),
                DetailForm = new ReceiptDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    ToManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    },
                    ReceiptDetailsGrid = receiptCash.ReceiptCashDetails.ToGrid()
                },
                FromManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Treasuries).ToGrid(),
                    AccountingManualId = receiptCash.FromAccountingManualId,
                    Balance = balance.Value,
                    Net = balance.Net,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                ReceiptId = receiptCash.ReceiptCashId,
                Receiver = receiptCash.Receiver,
                CanReopen = ApplicationUser.Permissions.ClosedReceipt_Reopen && receiptCash.IsClosed,
                CanDeport = ApplicationUser.Permissions.ClosedReceipt_Deport && receiptCash.IsClosed,
                Statement = receiptCash.Statement
            };
        }

        public void Refresh(ReceiptCashFormModel model)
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

        public bool Save(ReceiptCashFormModel model) => model.ReceiptId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(ReceiptCashFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptCash_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!ApplicationUser.Permissions.ReceiptCash_EditDate)
                model.Date = ApplicationUser.NowDate.FormatToString();

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, 0))
                return false;

            if (LimitExceeded(UnitOfWork.ReceiptCashs))
                return false;

            var receiptCash = ReceiptCash.New()
                .WithReceiver(model.Receiver)
                .WithStatement(model.Statement)
                .WithNumber(UnitOfWork.ReceiptCashs.GetMaxNumber())
                .WithDate(model.Date.ToDateTime())
                .GoesFromAccountingManualId(model.FromAccountingManualId)
                .Biuld();

            if (!CreateDetail(model, receiptCash))
                return false;

            UnitOfWork.ReceiptCashs.Add(receiptCash);

            UnitOfWork.Complete(n => n.ReceiptCash_Create);

            ReloadGrid(model, receiptCash);

            return SuccessCreate();
        }

        private bool Edit(ReceiptCashFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptCash_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, model.DetailForm.ReceiptDetailId))
                return false;

            var receiptCash = UnitOfWork.ReceiptCashs.GetWithDetailsById(model.ReceiptId);

            if (receiptCash == null)
                return Fail(RequestState.NotFound);

            if (receiptCash.IsClosed)
                return Fail(Messages.CannotEditClosedReceipt);

            var modifier = receiptCash.Modify()
                .FromAccountingManual(model.FromAccountingManualId)
                .Receiver(model.Receiver)
                .WithStatement(model.Statement);

            if (ApplicationUser.Permissions.ReceiptCash_EditDate)
                modifier.Date(model.Date.ToDateTime());

            modifier.Confirm();


            var isDone = model.DetailForm.ReceiptDetailId > 0
                ? EditDetail(model, receiptCash)
                : CreateDetail(model, receiptCash);

            if (!isDone)
                return false;

            UnitOfWork.Complete(n => n.ReceiptCash_Edit);

            ReloadGrid(model, receiptCash);

            return SuccessEdit();
        }

        private bool CreateDetail(ReceiptCashFormModel model, ReceiptCash receiptCash)
        {
            receiptCash.ReceiptCashDetails.Add(ReceiptCashDetail.New()
                .WithReceiptCash(receiptCash)
                .ComeToAccountingManualId(model.DetailForm.ToAccountingManualId)
                .WithCostCenterId(model.DetailForm.CostCenterId)
                .WithValue(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .AuthorizationNumber(model.DetailForm.AuthorizationNumber)
                .WithNotes(model.DetailForm.Notes)
                .WithDocumentNumber(model.DetailForm.DocumentNumber)
                .WithBondNumberStaco(model.DetailForm.BondNumberStaco)
                .WithBankNameStaco(model.DetailForm.BankNameStaco)
                .WithAccountNumberStaco(model.DetailForm.AccountNumberStaco)
                .WithBankSupplyNumberStaco(model.DetailForm.BankSupplyNumberStaco)
                .WithAccountNumberListStaco(model.DetailForm.AccountNumberListStaco)
                .WithOtherStaco(model.DetailForm.OtherStaco)
                .WithThatAboutStaco(model.DetailForm.ThatAboutStaco)
                .Biuld());

            return true;
        }

        private bool EditDetail(ReceiptCashFormModel model, ReceiptCash receiptCash)
        {
            var detail = receiptCash.ReceiptCashDetails
                .FirstOrDefault(d => d.ReceiptCashDetailId == model.DetailForm.ReceiptDetailId);

            if (detail == null)
                return Fail(Messages.DetailNotFound);

            detail.Modify()
                .ComeToAccountingManual(model.DetailForm.ToAccountingManualId)
                .CostCenter(model.DetailForm.CostCenterId)
                .AuthorizationNumber(model.DetailForm.AuthorizationNumber)
                .DocumentNumber(model.DetailForm.DocumentNumber)
                .Value(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .Notes(model.DetailForm.Notes)
                .BondNumberStaco(model.DetailForm.BondNumberStaco)
                .BankNameStaco(model.DetailForm.BankNameStaco)
                .AccountNumberStaco(model.DetailForm.AccountNumberStaco)
                .BankSupplyNumberStaco(model.DetailForm.BankSupplyNumberStaco)
                .AccountNumberListStaco(model.DetailForm.AccountNumberListStaco)
                .OtherStaco(model.DetailForm.OtherStaco)
                .ThatAboutStaco(model.DetailForm.ThatAboutStaco)
                .Confirm();

            return true;
        }

        private bool IsValid(ReceiptCashFormModel model, long detailId)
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

            var historyGrid = UnitOfWork.ReceiptCashDetails
                .GetByDocumentNumber(model.DetailForm.DocumentNumber, detailId)
                .ToGrid();

            if (!historyGrid.Any())
                return true;

            model.Confirm = true;
            model.DetailForm.HistoryGrid = historyGrid;
            return ModelState.AddError(m => model.DetailForm.DocumentNumber, Messages.DocumentNumberExisted);
        }

        public bool SelectDetail(ReceiptCashFormModel model)
        {
            if (model.DetailForm.ReceiptDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var detail = UnitOfWork.ReceiptCashDetails.Find(model.DetailForm.ReceiptDetailId);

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
            model.DetailForm.BondNumberStaco = detail.BondNumberStaco;
            model.DetailForm.AccountNumberListStaco = detail.AccountNumberListStaco;
            model.DetailForm.AccountNumberStaco = detail.AccountNumberStaco;
            model.DetailForm.BankNameStaco = detail.BankNameStaco;
            model.DetailForm.BankSupplyNumberStaco = detail.BankSupplyNumberStaco;
            model.DetailForm.OtherStaco = detail.OtherStaco;
            model.DetailForm.ThatAboutStaco = detail.ThatAboutStaco;
            model.DetailForm.ToManualForm = new AccountingManualForm()
            {
                Balance = UnitOfWork.AccountingManuals.GetTotalBalance(detail.ToAccountingManualId, Settings.SingleAnalyticalLevel),
                AccountingManualId = detail.ToAccountingManualId,
                Grid = model.DetailForm.ToManualForm.Grid,
                SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
            };

            return true;
        }

        public bool DeleteDetail(ReceiptCashFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptCash_Edit))
                return Fail(RequestState.NoPermission);

            if (model.DetailForm.ReceiptDetailId <= 0 || model.ReceiptId <= 0)
                return Fail(RequestState.BadRequest);

            var receiptCash = UnitOfWork.ReceiptCashs.GetWithDetailsById(model.ReceiptId);

            if (receiptCash == null)
                return Fail(RequestState.NotFound);

            if (receiptCash.IsClosed)
                return Fail(Messages.CannotEditClosedReceipt);

            var detail = receiptCash.ReceiptCashDetails
                .FirstOrDefault(d => d.ReceiptCashDetailId == model.DetailForm.ReceiptDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.ReceiptCashDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.ReceiptCash_Edit))
                return Fail(UnitOfWork.Message);

            ReloadGrid(model, receiptCash);

            return SuccessDelete();
        }

        public bool Delete(ReceiptCashFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptCash_Delete))
                return Fail(RequestState.NoPermission);

            if (model.ReceiptId <= 0)
                return Fail(RequestState.BadRequest);

            var receiptCash = UnitOfWork.ReceiptCashs.GetWithDetailsById(model.ReceiptId);

            if (receiptCash == null)
                return Fail(RequestState.NotFound);

            if (receiptCash.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);


            UnitOfWork.ReceiptCashs.Remove(receiptCash);

            return !UnitOfWork.TryComplete(n => n.ReceiptCash_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }

        public bool Close(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptCash_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var receiptCash = UnitOfWork.ReceiptCashs.GetWithDetailsById(id);

            if (receiptCash == null)
                return Fail(RequestState.NotFound);

            if (receiptCash.IsClosed)
                return false;

            receiptCash.Close(UnitOfWork.Entries.GetMaxNumber(receiptCash.Date));

            UnitOfWork.Complete(n => n.ReceiptCash_Close);

            return true;
        }

        public bool Close(ReceiptCashFormModel model)
            => Close(model.ReceiptId) ? Success(Messages.SuccessClose) : Fail(Messages.ErrorClose);

        public bool Reopen(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedReceipt_Reopen))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var receiptCash = UnitOfWork.ReceiptCashs.GetWithDetailsById(id);

            if (receiptCash == null)
                return Fail(RequestState.NotFound);

            if (!receiptCash.IsClosed)
                return false;

            long? entryId;
            receiptCash.Reopen(out entryId);

            var entry = UnitOfWork.Entries.Find(entryId);

            if (entry != null)
                UnitOfWork.Entries.Remove(entry);

            UnitOfWork.Complete(n => n.ClosedReceipt_Reopen);

            return true;
        }

        public bool Reopen(ReceiptCashFormModel model)
            => Reopen(model.ReceiptId) ? Success(Messages.SuccessOpened) : Fail(Messages.ErrorOpen);


        public bool Deport(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedReceipt_Deport))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var receiptCash = UnitOfWork.ReceiptCashs.GetWithDetailsById(id);

            if (receiptCash == null)
                return Fail(RequestState.NotFound);

            if (!receiptCash.Entry.TryDeport())
                return false;

            UnitOfWork.Complete(n => n.ClosedReceipt_Deport);

            return true;
        }

        public bool Deport(ReceiptCashFormModel model)
            => Deport(model.ReceiptId) ? Success(Messages.SucceedDeport) : Fail(Messages.FailedDeport);

        public bool Report(ReceiptCashReportModel model)
        {
            return true;
        }

        public ReceiptCashReportModel Report()
        {
            if (!HavePermission(ApplicationUser.Permissions.ReceiptCash))
                return Null<ReceiptCashReportModel>(RequestState.NoPermission);

            return new ReceiptCashReportModel()
            {
                ReceiptCashReportGrid = UnitOfWork.ReceiptCashs.GetByDate(ApplicationUser.BeginOfMonth, ApplicationUser.NowDate)
                .Select(b => new ReceiptCashReportGridRow()
                {
                    Date = b.Date.FormatToString(),
                    ReceiptCashId = b.ReceiptCashId,
                    Number = b.Number,
                    FromAccountingManualName = b.FromAccountingManual?.Name,
                    FromAccountingManualNumber = b.FromAccountingManual?.Number,
                    Receiver = b.Receiver,
                    DetailGrid = b.ReceiptCashDetails.Select(d => new ReceiptCashDetailGridRow()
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


        private void ReloadGrid(ReceiptCashFormModel model, ReceiptCash receiptCash)
        {
            model.DetailForm = new ReceiptDetailForm()
            {
                ReceiptDetailsGrid = receiptCash.ReceiptCashDetails.ToGrid(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                ToManualForm = model.DetailForm.ToManualForm
            };
            model.ReceiptId = receiptCash.ReceiptCashId;
        }
    }
}