using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Entries
{
    public sealed class NewEntryBusiness : Business, INewEntryBusiness
    {
        internal NewEntryBusiness(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
         => ApplicationUser.Permissions.ManualEntry && permission;
        public EntryIndexModel Index()
        {
            if (!HavePermission())
                return Null<EntryIndexModel>(RequestState.NoPermission);

            return new EntryIndexModel()
            {
                EntryGrid = UnitOfWork.Entries.GetNonDeportedEntries(EntryType.Manual).ToGrid(),
                CanCreate = ApplicationUser.Permissions.ManualEntry_Create,
                CanEdit = ApplicationUser.Permissions.ManualEntry_Edit,
                CanDelete = ApplicationUser.Permissions.ManualEntry_Delete,
                CanReopen = ApplicationUser.Permissions.ExternalEntry_Reopen
            };
        }

        public bool Deport(EntryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Deport))
                return Fail(RequestState.NoPermission);

            var areDeported = false;

            foreach (var row in model.EntryGrid.Where(r => r.IsSelected))
            {
                var entry = UnitOfWork.Entries.GetEntryWithDetails(row.EntryId);

                areDeported = true;

                if (entry != null && !entry.IsDeported)
                    entry.TryDeport();
            }

            if (!areDeported)
                return Fail(Messages.NoEntrySelected);

            UnitOfWork.Complete(n => n.ManualEntry_Deport);

            model.EntryGrid = UnitOfWork.Entries.GetNonDeportedEntries(EntryType.Manual).ToGrid();

            return Success(Messages.SucceedDeport);
        }

        public void Refresh(EntryFormModel model)
        {
            model.DetailForm.ManualForm.Balance = model.DetailForm.AccountingManualId > 0
                ? UnitOfWork.AccountingManuals.GetTotalBalance(model.DetailForm.AccountingManualId, Settings.SingleAnalyticalLevel)
                : 0;
        }

        public EntryFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Create))
                return Null<EntryFormModel>(RequestState.NoPermission);

            return new EntryFormModel()
            {
                Number = UnitOfWork.Entries.GetMaxNumber(ApplicationUser.NowDate),
                Date = ApplicationUser.NowDate.FormatToString(),
                DetailForm = new EntryDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    ManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    }
                },
                CanSubmit = true,
                CanDeport = false,
                Confirm = false,
                CanReopen = ApplicationUser.Permissions.ExternalEntry_Reopen
            };
        }

        public EntryFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<EntryFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<EntryFormModel>(RequestState.BadRequest);

            var entry = UnitOfWork.Entries.GetEntryWithDetails(id);

            if (entry == null)
                return Null<EntryFormModel>(RequestState.NotFound);

            return new EntryFormModel()
            {
                DetailForm = new EntryDetailForm()
                {
                    CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                    DetailGrid = entry.EntryDetails.ToGrid(),
                    ManualForm =
                    {
                        Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                        SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                    },
                },
                CanSubmit = ApplicationUser.Permissions.ManualEntry_Edit && !entry.IsDeported,
                Statement = entry.Statement,
                Date = entry.Date.FormatToString(),
                Number = entry.Number,
                EntryId = entry.EntryId,
                CanDeport = ApplicationUser.Permissions.ManualEntry_Deport && !entry.IsDeported,
                Confirm = false,
                CanReopen = ApplicationUser.Permissions.ExternalEntry_Reopen
            };
        }

        public bool Save(EntryFormModel model) => model.EntryId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(EntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (LimitExceeded(UnitOfWork.Entries, RepositoryLimit.Fifty))
                return false;

            if (!IsValid(model))
                return false;

            var entry = Entry
                .New(model.Date.ToDateTime(), UnitOfWork.Entries.GetMaxNumber(model.Date.ToDateTime()), model.Statement);

            if (!CreateDetail(model, entry))
                return false;

            UnitOfWork.Entries.Add(entry);

            UnitOfWork.Complete(n => n.ManualEntry_Create);

            Reload(model, entry);

            return SuccessCreate();
        }

        private bool Edit(EntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (!IsValid(model))
                return false;

            var entry = UnitOfWork.Entries.GetEntryWithDetails(model.EntryId);

            if (entry == null || entry.Type != EntryType.Manual)
                return Fail(RequestState.NotFound);

            if (entry.IsDeported)
                return Fail(Messages.CannotModifyDeportedEntry);

            entry.Modify(model.Statement);

            var isDone = model.DetailForm.EntryDetailId > 0
                ? EditDetail(model, entry)
                : CreateDetail(model, entry);

            if (!isDone)
                return false;

            UnitOfWork.Complete(n => n.ManualEntry_Edit);

            Reload(model, entry);

            return SuccessEdit();
        }

        private bool CreateDetail(EntryFormModel model, Entry entry)
        {
            var result = model.DetailForm.GetValueResult();

            var costCenter = UnitOfWork.CostCenters.Find(model.DetailForm.CostCenterId);

            if (costCenter == null)
                return ModelState.AddError(m => model.DetailForm.CostCenterId, Messages.CostCenterNotFound);

            entry.EntryDetails.Add(EntryDetail.New()
                .WithEntry(entry)
                .WithValue(result.Value, result.Type)
                .WithBondNumber(model.DetailForm.BondNumber)
                .WithDocumentNumber(model.DetailForm.DocumentNumber)
                .WithNotes(model.DetailForm.Notes)
                .WithAccountingManualId(model.DetailForm.AccountingManualId)
                .WithCostCenter(costCenter)
                .Biuld());

            return true;
        }

        private bool EditDetail(EntryFormModel model, Entry entry)
        {
            var result = model.DetailForm.GetValueResult();

            var detail = entry.EntryDetails
                .FirstOrDefault(d => d.EntryDetailId == model.DetailForm.EntryDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            var costCenter = UnitOfWork.CostCenters.Find(model.DetailForm.CostCenterId);

            if (costCenter == null)
                return ModelState.AddError(m => model.DetailForm.CostCenterId, Messages.CostCenterNotFound);

            detail.Modify()
                .Value(result.Value, result.Type)
                .DocumentNumber(model.DetailForm.DocumentNumber)
                .AccountingManual(model.DetailForm.AccountingManualId)
                .CostCenter(costCenter)
                .Notes(model.DetailForm.Notes)
                .Confirm();

            return true;
        }

        public bool SelectDetail(EntryFormModel model)
        {
            if (model.DetailForm.EntryDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var detail = UnitOfWork.EntryDetails.GetDetailWithHeader(model.DetailForm.EntryDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            model.DetailForm = new EntryDetailForm()
            {
                CostCenterList = model.DetailForm.CostCenterList,
                EntryDetailId = detail.EntryDetailId,
                DocumentNumber = detail.DocumentNumber,
                CostCenterId = detail.CostCenterId ?? 0,
                ManualForm =
                {
                    Grid = model.DetailForm.ManualForm.Grid,
                    AccountingManualId = detail.AccountingManualId,
                    Balance = UnitOfWork.AccountingManuals.GetTotalBalance(detail.AccountingManualId, Settings.SingleAnalyticalLevel),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                Notes = detail.Notes,
                DetailGrid = model.DetailForm.DetailGrid,
                Debt = detail.Debt,
                Credit = detail.Credit
            };

            return true;
        }

        public bool DeleteDetail(EntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Edit))
                return Fail(RequestState.NoPermission);

            if (model.EntryId <= 0 || model.DetailForm.EntryDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var entry = UnitOfWork.Entries.GetEntryWithDetails(model.EntryId);

            if (entry == null)
                return Fail(RequestState.NotFound);

            if (entry.IsDeported)
                return Fail(Messages.CannotModifyDeportedEntry);

            var detail = entry.EntryDetails
                .FirstOrDefault(d => d.EntryDetailId == model.DetailForm.EntryDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.EntryDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.ManualEntry_Edit))
                return Fail(UnitOfWork.Message);

            Reload(model, entry);

            return SuccessDelete();
        }


        public bool Delete(EntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Delete))
                return Fail(RequestState.NoPermission);

            if (model.EntryId <= 0)
                return Fail(RequestState.BadRequest);

            var entry = UnitOfWork.Entries.Find(model.EntryId);

            if (entry == null || entry.IsDeported)
                return Fail(RequestState.NotFound);

            UnitOfWork.Entries.Remove(entry);

            return !UnitOfWork.TryComplete(n => n.ManualEntry_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }

        public bool Deport(EntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Deport))
                return Fail(RequestState.NoPermission);

            if (!model.ReadyForDeport)
                return Fail(Messages.EntryDifferentialShouldBeZero);

            if (model.EntryId <= 0)
                return Fail(RequestState.BadRequest);

            var entry = UnitOfWork.Entries.Find(model.EntryId);

            if (entry == null)
                return Fail(RequestState.NotFound);

            if (!entry.TryDeport())
                return Fail(Messages.EntryAlreadyDeported);

            UnitOfWork.Complete(n => n.ManualEntry_Deport);

            return Success(Messages.SucceedDeport);
        }

        private bool IsValid(EntryFormModel model)
        {
            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.DetailForm.AccountingManualId, Settings.SingleAnalyticalLevel))
                return Fail(Messages.AnalyticalAccountShouldSelected);

            return true;
        }
        private void Reload(EntryFormModel model, Entry entry)
        {
            model.DetailForm = new EntryDetailForm()
            {
                CostCenterList = model.DetailForm.CostCenterList,
                ManualForm =
                {
                    Grid = model.DetailForm.ManualForm.Grid,
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                DetailGrid = entry.EntryDetails.ToGrid()
            };

            model.Confirm = false;
            model.EntryId = entry.EntryId;
        }

        public bool Reopen(EntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ExternalEntry_Reopen))
                return Fail(RequestState.NoPermission);

            if (model == null)
                return false;

            var entry = UnitOfWork.Entries.Find(model.EntryId);

            if (entry == null)
                return Fail("Entry Null");

            if (entry.IsDeported)
                return Fail(Messages.EntryAlreadyDeported);

            var document = UnitOfWork.Entries.GetDocumentByEntryId(model.EntryId);

            if (document == null)
                return Fail("closedDocument is null");

            if (!document.IsClosed)
                return false;

            long? entryId;
            document.Reopen(out entryId);

            UnitOfWork.Entries.Remove(entry);

            UnitOfWork.Complete(n => n.ExternalEntry_Reopen);

            return Success(Messages.SucceedReopen);
        }
    }
}