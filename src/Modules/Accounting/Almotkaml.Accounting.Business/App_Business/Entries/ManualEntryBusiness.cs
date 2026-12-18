using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Linq;
using Almotkaml.Accounting.Abstraction;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Business.App_Business.Entries
{
    public sealed class ManualEntryBusiness : Business, IManualEntryBusiness
    {
        internal ManualEntryBusiness(Accounting accounting)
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
                CanReopen = ApplicationUser.Permissions.ExternalEntry_Reopen,
                CanDeport = ApplicationUser.Permissions.ManualEntry_Deport
            };
        }

        public bool Deport(EntryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Deport))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var numberOfDeports = 0;

            foreach (var row in model.EntryGrid.Where(r => r.IsSelected))
            {
                var entry = UnitOfWork.Entries.GetEntryWithDetails(row.EntryId);

                numberOfDeports++;

                if (entry != null && !entry.IsDeported)
                    entry.TryDeport();
            }

            UnitOfWork.Complete(n => n.ManualEntry_Deport);

            model.EntryGrid = UnitOfWork.Entries
                .GetNonDeportedEntries(EntryType.Manual)
                .ToGrid();

            return Success(string.Format(Messages.SucceedMultiDeport, numberOfDeports));
        }

        public void Refresh(ref ManualEntryFormModel model, bool numberIsChanged, bool accountingManualChanged = false)
        {
            model.CanChangeNumber = ApplicationUser.Permissions.ManualEntry_InsertNumber;

            if (!numberIsChanged && !accountingManualChanged)
                return;
            
            var _accountingManualId = model.Grid.FirstOrDefault(e => e.AccountingManualId > 0);
            var accountingManual = _accountingManualId?.AccountingManualId > 0
               ? UnitOfWork.AccountingManuals.Find(_accountingManualId.AccountingManualId)
               : null;
            
            if (accountingManualChanged )
            {
                if(accountingManual?.ParentId == Settings.Banks)
                {
                    _accountingManualId.BondBeginSequence = accountingManual.AsBank().BondBeginSequence;
                    _accountingManualId.BondEndSequence = accountingManual.AsBank().BondEndSequence;
                    _accountingManualId.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(_accountingManualId.AccountingManualId);

                    if (_accountingManualId.BondNumber < _accountingManualId.BondBeginSequence || _accountingManualId.BondNumber > _accountingManualId.BondEndSequence)
                        ModelState.AddError(m => _accountingManualId.BondNumber, Messages.BondNumberOutOfRange);
                }
                return;
            }

            if (!model.CanChangeNumber)
            {
                model.Number = ApplicationUser.NowDate.Month
                               + "-"
                               + UnitOfWork.Entries.GetMaxNumber(ApplicationUser.NowDate);

                return;
            }

            var field = model.EvaluteNumber();

            if (!field.IsValid)
                return;

            var entry = UnitOfWork.Entries.GetByNumber(field.Number, field.Date.ToDateTime());

            if (entry == null)
            {
                var number = model.Number;
                model = Prepare();
                model.Number = number;
                model.Date = field.Date;
                return;
            }

            model = Find(entry.EntryId);

        }

        public bool UpdateBondSequence(ManualEntryDetailGridRow model)
        {
            if (!model.BondSequenceAreValid(ModelState) || model.AccountingManualId <= 0)
                return false;

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.AccountingManualId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.AccountingManualId, Messages.AccountingManualNotFound);

            accountingManual.AsBank().Set(model.BondBeginSequence ?? 0, model.BondEndSequence ?? 0);

            UnitOfWork.Complete(n => n.GovernmentBill_ChangeSequence);

            model.BondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(accountingManual.AccountingManualId);

            return Success(Messages.BondSequenceUpdated);
        }

        public ManualEntryFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Create))
                return Null<ManualEntryFormModel>(RequestState.NoPermission);

            var number = ApplicationUser.NowDate.Month
                + "-"
                + UnitOfWork.Entries.GetMaxNumber(ApplicationUser.NowDate);
            //var number =  UnitOfWork.Entries.GetMaxNumber(ApplicationUser.NowDate);

            return new ManualEntryFormModel()
            {
                CanDeport = ApplicationUser.Permissions.ManualEntry_Deport,
                CanReopen = ApplicationUser.Permissions.ExternalEntry_Reopen,
                CanSubmit = true,
                CanChangeNumber = ApplicationUser.Permissions.ManualEntry_InsertNumber,
                CanChangeBondSequence= ApplicationUser.Permissions.ManualEntry_ChangeSequence,
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                Date = ApplicationUser.NowDate.FormatToString(),
                Number = number.ToString(),
                AccountingManualGrid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid()
            };
        }

        public ManualEntryFormModel Find(long id)
        {
            if (!HavePermission())
                return Null<ManualEntryFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<ManualEntryFormModel>(RequestState.BadRequest);

            var entry = UnitOfWork.Entries.GetEntryWithDetails(id);

            if (entry == null)
                return Null<ManualEntryFormModel>(RequestState.NotFound);

            var accountingManualGrid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid();

            var costCenterList = UnitOfWork.CostCenters.GetAll().ToList();

            return new ManualEntryFormModel()
            {
                Grid = entry.EntryDetails.ToGrid(accountingManualGrid, Settings.SingleAnalyticalLevel),
                Number = entry.GetNumber(),
                //Number = entry.Number.ToString(),
                CostCenterList = costCenterList,
                Date = entry.Date.FormatToString(),
                EntryId = entry.EntryId,
                Statement = entry.Statement,
                CanChangeNumber = ApplicationUser.Permissions.ManualEntry_InsertNumber,
                CanSubmit = ApplicationUser.Permissions.ManualEntry_Edit && !entry.IsDeported && entry.Type == EntryType.Manual,
                CanDeport = ApplicationUser.Permissions.ManualEntry_Deport && !entry.IsDeported,
                CanReopen = false,
                CanChangeBondSequence= ApplicationUser.Permissions.ManualEntry_ChangeSequence,
                AccountingManualGrid = accountingManualGrid,
                ImageIds = UnitOfWork.Entries.GetEntryImagesIds(id).AsIList()
            };
        }

        public bool Save(ManualEntryFormModel model) => model.EntryId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(ManualEntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            if (LimitExceeded(UnitOfWork.Entries, RepositoryLimit.Fifty))
                return false;

            var number = ApplicationUser.Permissions.ManualEntry_InsertNumber
                ? model.EvaluteNumber().Number
                : UnitOfWork.Entries.GetMaxNumber(model.Date.ToDateTime());

            var entry = Entry
                .New(model.Date.ToDateTime(), number, model.Statement);

            foreach (var row in model.Grid)
            {
                var result = row.GetValueResult();

                if (!IsValid(row))
                    return false;

                if(row.BondNumber !=null)
                {
                     long bondNumber;
                    if (!BondNumberValidate(row, null, out bondNumber))
                        return false;
                }
               
                var entryDetail = EntryDetail.New()
                    .WithEntry(entry)
                    .WithValue(result.Value, result.Type)
                     .WithBondNumber(row.BondNumber)
                    .WithDocumentNumber(row.DocumentNumber)
                    .WithNotes(row.Notes)
                    .WithAccountingManualId(row.AccountingManualId)
                    .WithCostCenterId(row.CostCenterId)
                    .Biuld();

                entry.EntryDetails.Add(entryDetail);
            }

            UnitOfWork.Entries.Add(entry);
            SaveImages(model, entry);
            UnitOfWork.Complete(n => n.ManualEntry_Create);

            ReloadGrid(entry, model);

            if( model.Differentialdec() != 0) return SuccessCreatewithnote();

            return SuccessCreate();
        }

        private bool Edit(ManualEntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (YearNotExistedOrClosed(model.Date.ToDateTime().Year))
                return false;

            var entry = UnitOfWork.Entries.GetEntryWithDetails(model.EntryId);

            if (entry == null)
                return Fail(RequestState.NotFound);

            if (entry.Type != EntryType.Manual)
                return Fail(Messages.CannotModifyAutoEntries);

            if (entry.IsDeported)
                return Fail(Messages.CannotModifyDeportedEntry);

            entry.Modify(model.Statement);

            foreach (var row in model.Grid)
            {
                var valueResult = row.GetValueResult();

                if (!IsValid(row))
                    return false;

                if (row.EntryDetailId > 0)
                {
                    var entryDetail = entry.EntryDetails.FirstOrDefault(d => d.EntryDetailId == row.EntryDetailId);

                    if (row.BondNumber != null)
                    {
                        long bondNumber;
                        if (!BondNumberValidate(row, null, out bondNumber))
                            return false;
                    }

                    entryDetail?.Modify()
                        .Value(valueResult.Value, valueResult.Type)
                        .AccountingManual(row.AccountingManualId)
                        .CostCenter(row.CostCenterId)
                        .DocumentNumber(row.DocumentNumber)
                        .Notes(row.Notes)
                        .BondNumber(row.BondNumber)
                        .Confirm();

                    continue;
                }

                var detail = EntryDetail.New()
                    .WithEntry(entry)
                    .WithValue(valueResult.Value, valueResult.Type)
                    .WithBondNumber(row.BondNumber)
                    .WithDocumentNumber(row.DocumentNumber)
                    .WithNotes(row.Notes)
                    .WithAccountingManualId(row.AccountingManualId)
                    .WithCostCenterId(row.CostCenterId)
                    .Biuld();

                entry.EntryDetails.Add(detail);
            }
            SaveImages(model, entry);
            UnitOfWork.Complete(n => n.ManualEntry_Edit);

            ReloadGrid(entry, model);

            return SuccessEdit();
        }

        public bool DeleteDetail(ManualEntryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ManualEntry_Edit))
                return Fail(RequestState.NoPermission);

            if (model.EntryId <= 0 || model.EntryDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var entry = UnitOfWork.Entries.GetEntryWithDetails(model.EntryId);

            if (entry == null)
                return Fail(RequestState.NotFound);

            if (entry.IsDeported)
                return Fail(Messages.CannotModifyDeportedEntry);

            var detail = entry.EntryDetails
                .FirstOrDefault(d => d.EntryDetailId == model.EntryDetailId);

            if (detail == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.EntryDetails.Remove(detail);

            if (!UnitOfWork.TryComplete(n => n.ManualEntry_Edit))
                return Fail(UnitOfWork.Message);

            var manualGrid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid();

            model.Grid = entry.EntryDetails.ToGrid(manualGrid, Settings.SingleAnalyticalLevel);

            return SuccessDelete();
        }

        public bool Deport(ManualEntryFormModel model)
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
        private static void SaveImages(ManualEntryFormModel model, Entry entry)
        {
            foreach (var savedImage in model.SavedImages)
            {
                var image = EntryImage.New(entry, savedImage);
                entry.EntryImages.Add(image);
            }
            model.SavedImages = new List<byte[]>();
        }

        public byte[] LoadImage(long entryImageId)
        {
            if (!HavePermission())
                return Null<byte[]>(RequestState.NoPermission);

            if (entryImageId <= 0)
                return Null<byte[]>(RequestState.BadRequest);

            var image = UnitOfWork.Entries.LoadImage(entryImageId);

            return image ?? Null<byte[]>(RequestState.NotFound);
        }

        public bool DeleteImage(long entryImageId)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (entryImageId <= 0)
                return Fail(RequestState.BadRequest);

            UnitOfWork.Entries.RemoveImage(entryImageId);
            UnitOfWork.Complete(n => n.ManualEntry_Edit);
            return true;
        }
        private void ReloadGrid(Entry entry, ManualEntryFormModel model)
        {
            var accountingManualGrid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid();

            model.EntryId = entry.EntryId;
            model.Grid = entry.EntryDetails.ToGrid(accountingManualGrid, Settings.SingleAnalyticalLevel);
        }
        private bool BondNumberValidate(ManualEntryDetailGridRow model, EntryDetail entryDetail, out long bondNumber)
        {
            if (ApplicationUser.Permissions.ManualEntry_ChangeSequence)
            {
                bondNumber = model.BondNumber.GetValueOrDefault();

                if (bondNumber <= 0)
                    return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);

                if (entryDetail == null)
                {
                    var nextBondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.AccountingManualId);

                    // next bond number is not used at all and will remain empty , notify about making it canceled ...
                    if (!UnitOfWork.BankReconciliations.BondNumberExisted(nextBondNumber) && bondNumber > nextBondNumber &&
                        model.Confirm == false)
                    {
                        model.BondNumber = nextBondNumber;
                        model.Confirm = true;
                        return ModelState.AddError(m => model.BondNumber,
                            string.Format(Messages.BondNumberSequenceInterrupted1, nextBondNumber, bondNumber));
                    }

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
                    if (model.BondNumber != entryDetail.BondNumber && model.Confirm == false)
                    {
                        model.Confirm = true;
                        return ModelState.AddError(m => model.BondNumber,
                            string.Format(Messages.BondNumberSequenceInterrupted, entryDetail.BondNumber));
                    }

                    //if (model.BondNumber != governmentBill.BondNumber && model.Confirm)
                    //    UnitOfWork.CanceledBonds.Add(CanceledBondes.New(entryDetail.BondNumber?.ToString(),
                    //        model.CreditAccountId, model.Date.ToDateTime(), model.Value, model.Receiver, model.Note/*, ApplicationUser.Id, DateTime.Now)*/));
                }
            }
            else
            {
                bondNumber = UnitOfWork.BankReconciliations.GetNextBondNumber(model.AccountingManualId);

                if (bondNumber == 0)
                    return ModelState.AddError(m => model.BondBeginSequence, Messages.BondNumberNotSet);
            }

            if (model.EntryDetailId > 0)
            {
                if (UnitOfWork.EntryDetails.BondNumberExisted(bondNumber, model.EntryDetailId))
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

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.AccountingManualId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.AccountingManualId, Messages.AccountingManualNotFound);

            if (!(UnitOfWork.GovernmentBills.GetByBondNumber(model.BondNumber ?? 0, model.AccountingManualId) != null))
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
        private bool IsValid(ManualEntryDetailGridRow row)
            => UnitOfWork.AccountingManuals.IsAnalyticalAccount(row.AccountingManualId, Settings.SingleAnalyticalLevel)
                || ModelState.AddError(m => row.AccountingManualId, Messages.AnalyticalAccountShouldSelected);
    }
}