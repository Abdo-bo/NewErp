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
    public sealed class CustodyBusiness : Business, ICustodyBusiness
    {
        internal CustodyBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Custody && permission;

        public CustodyIndexModel Index()
        {
            if (!HavePermission())
                return Null<CustodyIndexModel>(RequestState.NoPermission);

            return new CustodyIndexModel()
            {
                CustodyGrid = UnitOfWork.Custodies.GetCustodies(false).ToGrid(),
                CanCreate = ApplicationUser.Permissions.Custody_Create,
                CanEdit = ApplicationUser.Permissions.Custody_Edit,
                CanDelete = ApplicationUser.Permissions.Custody_Delete,
                CanClose = ApplicationUser.Permissions.Custody_Close,
            };
        }

        public CustodyFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Custody_Create))
                return Null<CustodyFormModel>(RequestState.NoPermission);

            return new CustodyFormModel()
            {
                CanSubmit = true,
                CanClose = false,
                Confirm = false,
                Number = UnitOfWork.Custodies.GetMaxNumber(),
                Date = ApplicationUser.NowDate.FormatToString(),
                DetailForm =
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
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Custodies).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                RelatedManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Treasuries)
                        .Union(UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks))
                        .ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                }
            };
        }

        public CustodyFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<CustodyFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<CustodyFormModel>(RequestState.BadRequest);

            var custody = UnitOfWork.Custodies.GetWithDetailsById(id);

            if (custody == null)
                return Null<CustodyFormModel>(RequestState.NotFound);

            var toManualBalance = UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(custody.ToAccountingManualId);
            var relatedAccountBalance = custody.RelatedToAccountId != null
                ? UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(custody.RelatedToAccountId.Value)
                : new TreasuryAndBankBalanceDto();

            return new CustodyFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.Custody_Edit && !custody.IsClosed,
                CanClose = ApplicationUser.Permissions.Custody_Close && !custody.IsClosed,
                Confirm = false,
                Number = custody.Number,
                Date = custody.Date.FormatToString(),
                DetailForm = new CustodyDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    FromManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    },
                    CustodyDetailsGrid = custody.CustodyDetails.ToGrid()
                },
                ToManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Custodies).ToGrid(),
                    AccountingManualId = custody.ToAccountingManualId,
                    Balance = toManualBalance.Value,
                    Net = toManualBalance.Net,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                CustodyId = custody.CustodyId,
                CanReopen = ApplicationUser.Permissions.ClosedCustody_Reopen && custody.IsClosed,
                CanDeport = ApplicationUser.Permissions.ClosedCustody_Deport && custody.IsClosed,
                Statement = custody.Statement,
                RelatedManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Treasuries)
                        .Union(UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks))
                        .ToGrid(),
                    AccountingManualId = custody.RelatedToAccountId ?? 0,
                    Balance = relatedAccountBalance.Value,
                    Net = relatedAccountBalance.Net
                },
            };
        }

        public void Refresh(CustodyFormModel model)
        {
            var toManualBalance = model.ToAccountingManualId > 0
                ? UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(model.ToAccountingManualId)
                : new TreasuryAndBankBalanceDto();

            model.ToManualForm.Balance = toManualBalance.Value;
            model.ToManualForm.Net = toManualBalance.Net;

            var relatedAccountBalance = model.RelatedManualFormId != null
                ? UnitOfWork.AccountingManuals.GetTreasuryAndBankBalance(model.RelatedManualFormId.Value)
                : new TreasuryAndBankBalanceDto();

            model.RelatedManualForm.Balance = relatedAccountBalance.Value;
            model.RelatedManualForm.Net = relatedAccountBalance.Net;
        }

        public bool Save(CustodyFormModel model) => model.CustodyId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(CustodyFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Custody_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (!ApplicationUser.Permissions.Custody_EditDate)
                model.Date = ApplicationUser.NowDate.FormatToString();

            if (LimitExceeded(UnitOfWork.Custodies))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, 0))
                return false;

            var custody = Custody.New()
                .WithStatement(model.Statement)
                .WithNumber(UnitOfWork.Custodies.GetMaxNumber())
                .WithDate(model.Date.ToDateTime())
                .GoesToAccountingManualId(model.ToAccountingManualId)
                .RelatedToAccount(model.RelatedManualFormId)
                .Biuld();

            if (!CreateDetail(model, custody))
                return false;

            UnitOfWork.Custodies.Add(custody);

            UnitOfWork.Complete(n => n.Custody_Create);

            ReloadGrid(model, custody);

            return SuccessCreate();
        }

        private bool Edit(CustodyFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Custody_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model, model.DetailForm.CustodyDetailId))
                return false;

            var custody = UnitOfWork.Custodies.GetWithDetailsById(model.CustodyId);

            if (custody == null)
                return Fail(RequestState.NotFound);

            if (custody.IsClosed)
                return Fail(Messages.CannotEditClosedCustody);

            var modifier = custody.Modify()
                .ToAccountingManual(model.ToAccountingManualId)
                .WithStatement(model.Statement)
                .RelatedToAccount(model.RelatedManualFormId);

            if (ApplicationUser.Permissions.Custody_EditDate)
                modifier.Date(model.Date.ToDateTime());

            modifier.Confirm();

            var isDone = model.DetailForm.CustodyDetailId > 0
                ? EditDetail(model, custody)
                : CreateDetail(model, custody);

            if (!isDone)
                return false;

            UnitOfWork.Complete(n => n.Custody_Edit);

            ReloadGrid(model, custody);

            return SuccessEdit();
        }

        private bool CreateDetail(CustodyFormModel model, Custody custody)
        {
            custody.CustodyDetails.Add(CustodyDetail.New()
                .WithCustody(custody)
                .ComeFromAccountingManualId(model.DetailForm.FromAccountingManualId)
                .WithCostCenterId(model.DetailForm.CostCenterId)
                .WithValue(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .WithNotes(model.DetailForm.Notes)
                .WithDocumentNumber(model.DetailForm.DocumentNumber)
                .Biuld());

            return true;
        }

        private bool EditDetail(CustodyFormModel model, Custody custody)
        {
            var detail = custody.CustodyDetails
                .FirstOrDefault(d => d.CustodyDetailId == model.DetailForm.CustodyDetailId);

            if (detail == null)
                return Fail(Messages.DetailNotFound);

            detail.Modify()
                .ComeFromAccountingManual(model.DetailForm.FromAccountingManualId)
                .CostCenter(model.DetailForm.CostCenterId)
                .DocumentNumber(model.DetailForm.DocumentNumber)
                .Value(model.DetailForm.Value, model.DetailForm.ExchangeRate)
                .Notes(model.DetailForm.Notes)
                .Confirm();

            return true;
        }

        private bool IsValid(CustodyFormModel model, long detailId)
        {
            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.ToAccountingManualId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.ToAccountingManualId, Messages.AnalyticalAccountShouldSelected);

            if (model.RelatedManualFormId > 0 && !UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.RelatedManualFormId ?? 0, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.RelatedManualFormId, Messages.AnalyticalAccountShouldSelected);

            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.DetailForm.FromAccountingManualId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.DetailForm.FromAccountingManualId, Messages.AnalyticalAccountShouldSelected);

            if (model.Confirm)
                return true;

            var historyGrid = UnitOfWork.CustodyDetails
                .GetByDocumentNumber(model.DetailForm.DocumentNumber, detailId)
                .ToHistoryGrid();

            if (!historyGrid.Any()) return true;
            model.Confirm = true;
            model.DetailForm.HistoryGrid = historyGrid;
            return Fail(Messages.DocumentNumberExisted);
        }

        public bool SelectDetail(CustodyFormModel model)
        {
            if (model.DetailForm.CustodyDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var detail = UnitOfWork.CustodyDetails.Find(model.DetailForm.CustodyDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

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

        public bool DeleteDetail(CustodyFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Custody_Edit))
                return Fail(RequestState.NoPermission);

            if (model.DetailForm.CustodyDetailId <= 0 || model.CustodyId <= 0)
                return Fail(RequestState.BadRequest);

            var custody = UnitOfWork.Custodies.GetWithDetailsById(model.CustodyId);

            if (custody == null)
                return Fail(RequestState.NotFound);

            if (custody.IsClosed)
                return Fail(Messages.CannotEditClosedCustody);

            var detail = custody.CustodyDetails
                .FirstOrDefault(d => d.CustodyDetailId == model.DetailForm.CustodyDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.CustodyDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.Custody_Edit))
                return Fail(UnitOfWork.Message);

            ReloadGrid(model, custody);

            return SuccessDelete();
        }

        public bool Delete(CustodyFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Custody_Delete))
                return Fail(RequestState.NoPermission);

            if (model.CustodyId <= 0)
                return Fail(RequestState.BadRequest);

            var custody = UnitOfWork.Custodies.GetWithDetailsById(model.CustodyId);

            if (custody == null)
                return Fail(RequestState.NotFound);

            if (custody.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);

            UnitOfWork.Custodies.Remove(custody);

            return !UnitOfWork.TryComplete(n => n.Custody_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }

        public bool Close(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.Custody_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var custody = UnitOfWork.Custodies.GetWithDetailsById(id);

            if (custody == null)
                return Fail(RequestState.NotFound);

            if (custody.IsClosed)
                return false;

            custody.Close(UnitOfWork.Entries.GetMaxNumber(custody.Date));

            UnitOfWork.Complete(n => n.Custody_Close);

            return true;
        }

        public bool Close(CustodyFormModel model)
            => Close(model.CustodyId) ? Success(Messages.SuccessClose) : Fail(Messages.ErrorClose);

        public bool Reopen(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedCustody_Reopen))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var custody = UnitOfWork.Custodies.GetWithDetailsById(id);

            if (custody == null)
                return Fail(RequestState.NotFound);

            if (!custody.IsClosed)
                return false;

            long? entryId;
            custody.Reopen(out entryId);

            var entry = UnitOfWork.Entries.Find(entryId);

            if (entry != null)
                UnitOfWork.Entries.Remove(entry);

            UnitOfWork.Complete(n => n.ClosedCustody_Reopen);

            return true;
        }

        public bool Reopen(CustodyFormModel model)
            => Reopen(model.CustodyId) ? Success(Messages.SuccessOpened) : Fail(Messages.ErrorOpen);


        public bool Deport(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosedCustody_Deport))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var custody = UnitOfWork.Custodies.GetWithDetailsById(id);

            if (custody == null)
                return Fail(RequestState.NotFound);

            if (!custody.Entry.TryDeport())
                return false;

            UnitOfWork.Complete(n => n.ClosedCustody_Deport);

            return true;
        }

        public bool Deport(CustodyFormModel model)
            => Deport(model.CustodyId) ? Success(Messages.SucceedDeport) : Fail(Messages.FailedDeport);

        public bool Report(CustodyReportModel model)
        {
            return true;
        }

        public CustodyReportModel Report()
        {
            if (!HavePermission(ApplicationUser.Permissions.Custody))
                return Null<CustodyReportModel>(RequestState.NoPermission);

            return new CustodyReportModel()
            {
                CustodyReportGrid = UnitOfWork.Custodies.GetByDate(ApplicationUser.BeginOfMonth, ApplicationUser.NowDate)
                .Select(b => new CustodyReportGridRow()
                {
                    Date = b.Date.FormatToString(),
                    CustodyId = b.CustodyId,
                    Number = b.Number,
                    ToAccountingManualName = b.ToAccountingManual?.Name,
                    ToAccountingManualNumber = b.ToAccountingManual?.Number,
                    DetailGrid = b.CustodyDetails.Select(d => new CustodyDetailGridRow()
                    {
                        CostCenterName = d.CostCenter?.Name,
                        Value = d.Value,
                        ExchangeRate = d.ExchangeRate,
                        DocumentNumber = d.DocumentNumber,
                        Notes = d.Notes,
                        FromAccountingManualName = d.FromAccountingManual?.Name,
                        FromAccountingManualNumber = d.FromAccountingManual?.Number,
                        CustodyDetailId = d.CustodyDetailId,
                    })
                })
            };
        }


        private void ReloadGrid(CustodyFormModel model, Custody custody)
        {
            model.DetailForm = new CustodyDetailForm()
            {
                CustodyDetailsGrid = custody.CustodyDetails.ToGrid(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                FromManualForm = model.DetailForm.FromManualForm
            };
            model.CustodyId = custody.CustodyId;
        }
    }
}