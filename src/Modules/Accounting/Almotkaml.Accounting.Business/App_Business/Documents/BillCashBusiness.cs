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
    public sealed class BillCashBusiness : Business, IBillCashBusiness
    {
        internal BillCashBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.BillCash && !Settings.GovernmentShapeBill && permission;

        public BillCashIndexModel Index()
        {
            if (!HavePermission())
                return Null<BillCashIndexModel>(RequestState.NoPermission);

            return new BillCashIndexModel()
            {
                BillGrid = UnitOfWork.BillCashs.GetBills(false).ToGrid(),
                CanCreate = ApplicationUser.Permissions.BillCash_Create,
                CanEdit = ApplicationUser.Permissions.BillCash_Edit,
                CanDelete = ApplicationUser.Permissions.BillCash_Delete,
                CanClose = ApplicationUser.Permissions.BillCash_Close,
            };
        }

        public BillCashFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.BillCash_Create))
                return Null<BillCashFormModel>(RequestState.NoPermission);

            return new BillCashFormModel()
            {
                CanSubmit = true,
                CanClose = false,
                Confirm = false,
                Number = UnitOfWork.BillCashs.GetMaxNumber(),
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
                ToManualForm = new AccountingManualForm()
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Treasuries).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                }
            };
        }

        public BillCashFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<BillCashFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<BillCashFormModel>(RequestState.BadRequest);

            var billCash = UnitOfWork.BillCashs.GetWithDetailsById(id);

            if (billCash == null)
                return Null<BillCashFormModel>(RequestState.NotFound);

            var balance = UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(billCash.ToAccountingManualId);

            return new BillCashFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.BillCash_Edit && !billCash.IsClosed,
                CanClose = ApplicationUser.Permissions.BillCash_Close && !billCash.IsClosed,
                Confirm = false,
                Number = billCash.Number,
                Date = billCash.Date.FormatToString(),
                DetailForm = new BillDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    FromManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    },
                    BillDetailsGrid = billCash.BillCashDetails.ToGrid()
                },
                ToManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Treasuries).ToGrid(),
                    AccountingManualId = billCash.ToAccountingManualId,
                    Balance = balance.Value,
                    Net = balance.Net,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                BillId = billCash.BillCashId,
                Receiver = billCash.Receiver,
                CanReopen = ApplicationUser.Permissions.ClosedBill_Reopen && billCash.IsClosed,
                CanDeport = ApplicationUser.Permissions.ClosedBill_Deport && billCash.IsClosed,
                Statement = billCash.Statement
            };
        }

        public void Refresh(BillCashFormModel model)
        {
            var balance = model.ToAccountingManualId > 0
                ? UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(model.ToAccountingManualId)
                : new TreasuryAndBankBalanceDto();

            model.ToManualForm.Balance = balance.Value;
            model.ToManualForm.Net = balance.Net;

            model.DetailForm.AuthorizationBalance = string.IsNullOrWhiteSpace(model.DetailForm.AuthorizationNumber)
                ? 0
                : UnitOfWork.Authorizations
                    .GetAuthorizationNumberBalance(model.DetailForm.AuthorizationNumber);
            model.DetailForm.AuthorizationNet = string.IsNullOrWhiteSpace(model.DetailForm.AuthorizationNumber)
                ? 0
                : UnitOfWork.Authorizations
                    .GetAuthorizationNumberNet(model.DetailForm.AuthorizationNumber);
        }

        public bool Save(BillCashFormModel model) => model.BillId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(BillCashFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillCash_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!ApplicationUser.Permissions.BillCash_EditDate)
                model.Date = ApplicationUser.NowDate.FormatToString();

            if (LimitExceeded(UnitOfWork.BillCashs))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, 0))
                return false;

            var billCash = BillCash.New()
                .WithReceiver(model.Receiver)
                .WithStatement(model.Statement)
                .WithNumber(UnitOfWork.BillCashs.GetMaxNumber())
                .WithDate(model.Date.ToDateTime())
                .GoesToAccountingManualId(model.ToAccountingManualId)
                .Biuld();

            if (!CreateDetail(model, billCash))
                return false;

            UnitOfWork.BillCashs.Add(billCash);

            UnitOfWork.Complete(n => n.BillCash_Create);

            ReloadGrid(model, billCash);

            return SuccessCreate();
        }

        private bool Edit(BillCashFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillCash_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, model.DetailForm.BillDetailId))
                return false;

            var billCash = UnitOfWork.BillCashs.GetWithDetailsById(model.BillId);

            if (billCash == null)
                return Fail(RequestState.NotFound);

            if (billCash.IsClosed)
                return Fail(Messages.CannotEditClosedBill);

            var modifier = billCash.Modify()
                .Receiver(model.Receiver)
                .ToAccountingManual(model.ToAccountingManualId)
                .WithStatement(model.Statement);

            if (ApplicationUser.Permissions.BillCash_EditDate)
                modifier.Date(model.Date.ToDateTime());

            modifier.Confirm();


            var isDone = model.DetailForm.BillDetailId > 0
                ? EditDetail(model, billCash)
                : CreateDetail(model, billCash);

            if (!isDone)
                return false;

            UnitOfWork.Complete(n => n.BillCash_Edit);

            ReloadGrid(model, billCash);

            return SuccessEdit();
        }

        private bool CreateDetail(BillCashFormModel model, BillCash billCash)
        {
            billCash.BillCashDetails.Add(BillCashDetail.New()
                .WithBillCash(billCash)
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

        private bool EditDetail(BillCashFormModel model, BillCash billCash)
        {
            var detail = billCash.BillCashDetails
                .FirstOrDefault(d => d.BillCashDetailId == model.DetailForm.BillDetailId);

            if (detail == null)
                return Fail(Messages.DetailNotFound);

            detail.Modify()
                .ComeFromAccountingManual(model.DetailForm.FromAccountingManualId)
                .CostCenter(model.DetailForm.CostCenterId)
                .AuthorizationNumber(model.DetailForm.AuthorizationNumber)
                .DocumentNumber(model.DetailForm.DocumentNumber)
                .Value(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .Notes(model.DetailForm.Notes)
                .Confirm();

            return true;
        }

        private bool IsValid(BillCashFormModel model, long detailId)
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

            var historyGrid = UnitOfWork.BillCashDetails
                .GetByDocumentNumber(model.DetailForm.DocumentNumber, detailId)
                .ToGrid();

            if (!historyGrid.Any())
                return true;

            model.Confirm = true;
            model.DetailForm.HistoryGrid = historyGrid;
            return ModelState.AddError(m => model.DetailForm.DocumentNumber, Messages.DocumentNumberExisted);
        }

        public bool SelectDetail(BillCashFormModel model)
        {
            if (model.DetailForm.BillDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var detail = UnitOfWork.BillCashDetails.Find(model.DetailForm.BillDetailId);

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

        public bool DeleteDetail(BillCashFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillCash_Edit))
                return Fail(RequestState.NoPermission);

            if (model.DetailForm.BillDetailId <= 0 || model.BillId <= 0)
                return Fail(RequestState.BadRequest);

            var billCash = UnitOfWork.BillCashs.GetWithDetailsById(model.BillId);

            if (billCash == null)
                return Fail(RequestState.NotFound);

            if (billCash.IsClosed)
                return Fail(Messages.CannotEditClosedBill);

            var detail = billCash.BillCashDetails
                .FirstOrDefault(d => d.BillCashDetailId == model.DetailForm.BillDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.BillCashDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.BillCash_Edit))
                return Fail(UnitOfWork.Message);

            ReloadGrid(model, billCash);

            return SuccessDelete();
        }

        public bool Delete(BillCashFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillCash_Delete))
                return Fail(RequestState.NoPermission);

            if (model.BillId <= 0)
                return Fail(RequestState.BadRequest);

            var billCash = UnitOfWork.BillCashs.GetWithDetailsById(model.BillId);

            if (billCash == null)
                return Fail(RequestState.NotFound);

            if (billCash.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);

            UnitOfWork.BillCashs.Remove(billCash);

            return !UnitOfWork.TryComplete(n => n.BillCash_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }

        public bool Close(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.BillCash_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var billCash = UnitOfWork.BillCashs.GetWithDetailsById(id);

            if (billCash == null)
                return Fail(RequestState.NotFound);

            if (billCash.IsClosed)
                return false;

            billCash.Close(UnitOfWork.Entries.GetMaxNumber(billCash.Date));

            UnitOfWork.Complete(n => n.BillCash_Close);

            return true;
        }

        public bool Close(BillCashFormModel model)
            => Close(model.BillId) ? Success(Messages.SuccessClose) : Fail(Messages.ErrorClose);

        public bool Reopen(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedBill_Reopen))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var billCash = UnitOfWork.BillCashs.GetWithDetailsById(id);

            if (billCash == null)
                return Fail(RequestState.NotFound);

            if (!billCash.IsClosed)
                return false;

            long? entryId;
            billCash.Reopen(out entryId);

            var entry = UnitOfWork.Entries.Find(entryId);

            if (entry != null)
                UnitOfWork.Entries.Remove(entry);

            UnitOfWork.Complete(n => n.ClosedBill_Reopen);

            return true;
        }

        public bool Reopen(BillCashFormModel model)
            => Reopen(model.BillId) ? Success(Messages.SuccessOpened) : Fail(Messages.SuccessOpened);


        public bool Deport(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedBill_Deport))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var billCash = UnitOfWork.BillCashs.GetWithDetailsById(id);

            if (billCash == null)
                return Fail(RequestState.NotFound);

            if (!billCash.Entry.TryDeport())
                return false;

            UnitOfWork.Complete(n => n.ClosedBill_Deport);

            return true;
        }

        public bool Deport(BillCashFormModel model)
            => Deport(model.BillId) ? Success(Messages.SucceedDeport) : Fail(Messages.FailedDeport);

        public bool Report(BillCashReportModel model)
        {
            return true;
        }

        public BillCashReportModel Report()
        {
            if (!HavePermission(ApplicationUser.Permissions.BillCash))
                return Null<BillCashReportModel>(RequestState.NoPermission);

            return new BillCashReportModel()
            {
                BillCashReportGrid = UnitOfWork.BillCashs.GetByDate(ApplicationUser.BeginOfMonth, ApplicationUser.NowDate)
                .Select(b => new BillCashReportGridRow()
                {
                    Date = b.Date.FormatToString(),
                    BillCashId = b.BillCashId,
                    Number = b.Number,
                    ToAccountingManualName = b.ToAccountingManual?.Name,
                    ToAccountingManualNumber = b.ToAccountingManual?.Number,
                    Receiver = b.Receiver,
                    DetailGrid = b.BillCashDetails.Select(d => new BillCashDetailGridRow()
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


        private void ReloadGrid(BillCashFormModel model, BillCash billCash)
        {
            model.DetailForm = new BillDetailForm()
            {
                BillDetailsGrid = billCash.BillCashDetails.ToGrid(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                FromManualForm = model.DetailForm.FromManualForm
            };
            model.BillId = billCash.BillCashId;
        }
    }
}