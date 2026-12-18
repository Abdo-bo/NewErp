using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Entries
{
    public sealed class ExternalEntryBusiness : Business, IExternalEntryBusiness
    {
        internal ExternalEntryBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
         => ApplicationUser.Permissions.ExternalEntry && permission;

        public ExternalEntryIndexModel Index()
        {
            if (!HavePermission())
                return Null<ExternalEntryIndexModel>(RequestState.NoPermission);

            var grid = UnitOfWork.Entries
                .GetAllTypesExcept(EntryType.Manual, false)
                .Select(e => new ExternalEntryGridRow()
                {
                    EntryId = e.EntryId,
                    Date = e.Date.FormatToString(),
                    Type = typeof(EntryType).DisplayFieldName(e.Type.ToString()),
                    Statement = e.Statement,
                    IsDeported = e.IsDeported,
                    Number = e.Number,
                    IsCloseable = e.Type == EntryType.BillBond || e.Type == EntryType.BillCash || e.Type == EntryType.Custody
                        || e.Type == EntryType.External || e.Type == EntryType.ReceiptBond || e.Type == EntryType.ReceiptCash
                        || e.Type == EntryType.Revenue || e.Type == EntryType.CanceledBonde || e.Type == EntryType.Saleinvoce
                }).ToList();

            return new ExternalEntryIndexModel()
            {
                Date = ApplicationUser.NowDate.FormatToString(),
                ExternalEntryGrid = grid,
                CanDeport = ApplicationUser.Permissions.ExternalEntry_Deport,
                CanReopen = ApplicationUser.Permissions.DeportedEntry_CanReDeport
            };
        }


        public bool Deport(ExternalEntryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ExternalEntry_Deport))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var numberOfDeports = 0;

            foreach (var row in model.ExternalEntryGrid.Where(r => r.IsSelected))
            {
                var entry = UnitOfWork.Entries.GetEntryWithDetails(row.EntryId);

                numberOfDeports++;

                if (entry != null && !entry.IsDeported)
                    entry.TryDeport();
            }

            if (numberOfDeports == 0)
                return Fail(Messages.NoEntrySelected);

            UnitOfWork.Complete(n => n.ExternalEntry_Deport);

            model.ExternalEntryGrid = UnitOfWork.Entries
                .GetAllTypesExcept(EntryType.Manual, false)
                .Select(e => new ExternalEntryGridRow()
                {
                    EntryId = e.EntryId,
                    Date = e.Date.FormatToString(),
                    Type = typeof(EntryType).DisplayFieldName(e.Type.ToString()),
                    Statement = e.Statement,
                    IsDeported = e.IsDeported,
                    Number = e.Number,
                    IsCloseable = e.Type == EntryType.BillBond || e.Type == EntryType.BillCash || e.Type == EntryType.Custody
                        || e.Type == EntryType.External || e.Type == EntryType.ReceiptBond || e.Type == EntryType.ReceiptCash
                        || e.Type == EntryType.Revenue || e.Type == EntryType.CanceledBonde
                }).ToList();

            return Success(string.Format(Messages.SucceedMultiDeport, numberOfDeports));
        }

        public ExternalEntryFormModel Find(long entryId)
        {
            if (!HavePermission())
                return Null<ExternalEntryFormModel>(RequestState.NoPermission);

            if (entryId <= 0)
                return Null<ExternalEntryFormModel>(RequestState.BadRequest);

            var entry = UnitOfWork.Entries.GetEntryWithDetails(entryId);

            var grid = entry.EntryDetails.Select(b => new ExternalEntryDetailGridRow()
            {
                DocumentNumber = b.DocumentNumber,
                Notes = b.Notes,
                CostCenterName = b.CostCenter?.Name,
                Debt = b.Debt,
                Credit = b.Credit,
                AccountingManualName = b.AccountingManual?.Name,
                EntryDetailId = b.EntryDetailId,

            });

            return new ExternalEntryFormModel()
            {
                EntryId = entryId,
                Date = entry.Date.FormatToString(),
                ExternalEntryDetailGrid = grid,
                CanDeport = ApplicationUser.Permissions.ExternalEntry_Deport,
                CanReopen = ApplicationUser.Permissions.ExternalEntry_Reopen
            };
        }

        public bool Deport(ExternalEntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ExternalEntry_Deport))
                return Fail(RequestState.NoPermission);

            if (model == null)
                return false;

            var entry = UnitOfWork.Entries.Find(model.EntryId);

            if (entry == null || entry.Type == EntryType.Manual)
                return false;

            if (!entry.TryDeport())
                return Fail(Messages.EntryAlreadyDeported);

            UnitOfWork.Complete(n => n.ExternalEntry_Deport);

            return Success(Messages.SucceedDeport);
        }
        //ali alherbade 6-5-2019 الغاء الترحيل
        public bool ReDeport(long entryId)
        {
            if (!HavePermission(ApplicationUser.Permissions.DeportedEntry_CanReDeport))
                return Fail(RequestState.NoPermission);

            if (entryId == 0 )
                return false;

            var entry = UnitOfWork.Entries.Find(entryId);

            //if (entry == null || entry.Type == EntryType.Manual)
            //    return false;

            if (!entry.TryReDeport())
                return Fail(Messages.EntryAlreadyDeported);

            UnitOfWork.Complete(n => n.DeportedEntry_CanReDeport);

            return Success(Messages.SucceedReDeport);
        }

    }
}