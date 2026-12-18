using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Assets
{
    public sealed class AssetGroupBusiness : Business, IAssetGroupBusiness
    {
        internal AssetGroupBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.AssetGroup && permission;

        public AssetGroupIndexModel Index()
        {
            if (!HavePermission())
                return Null<AssetGroupIndexModel>(RequestState.NoPermission);

            return new AssetGroupIndexModel()
            {
                Grid = UnitOfWork.AssetGroups.GetGroupsWithManual().ToGrid(),
                CanCreate = ApplicationUser.Permissions.AssetGroup_Create,
                CanEdit = ApplicationUser.Permissions.AssetGroup_Edit,
                CanDelete = ApplicationUser.Permissions.AssetGroup_Delete,
            };
        }

        public AssetGroupFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.AssetGroup_Create))
                return Null<AssetGroupFormModel>(RequestState.NoPermission);

            var accountingManuals = Enumerable.ToList(UnitOfWork.AccountingManuals.GetManualsWithLevels());

            return new AssetGroupFormModel()
            {
                CanSubmit = true,
                CreditAccount =
                {
                    Grid = accountingManuals.ToGrid(),
                },
                DebtAccount =
                {
                    Grid = accountingManuals.ToGrid()
                },
            };
        }

        public AssetGroupFormModel Find(int assetGroupId)
        {
            if (!HavePermission())
                return Null<AssetGroupFormModel>(RequestState.NoPermission);

            if (assetGroupId <= 0)
                return Null<AssetGroupFormModel>(RequestState.BadRequest);

            var assetGroup = UnitOfWork.AssetGroups.GetWithFields(assetGroupId);

            if (assetGroup == null)
                return Null<AssetGroupFormModel>(RequestState.NotFound);

            var accountingManuals = Enumerable.ToList(UnitOfWork.AccountingManuals.GetManualsWithLevels());

            return new AssetGroupFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.AssetGroup_Edit,
                CreditAccount =
                {
                    Grid = accountingManuals.ToGrid(),
                    AccountingManualId = assetGroup.CreditAccountId
                },
                DebtAccount =
                {
                    Grid = accountingManuals.ToGrid(),
                    AccountingManualId = assetGroup.DebtAccountId
                },
                Name = assetGroup.Name,
                DepreciationRate = assetGroup.DepreciationRate,
                AssetGroupId = assetGroupId,
                FieldForm =
                {
                    Grid = assetGroup.AssetGroupFields.ToGrid(),
                },
                AssetsTitle = assetGroup.AssetsTitle
            };
        }

        public void Refresh(AssetGroupFormModel model)
        {

        }

        public bool Save(AssetGroupFormModel model) => model.AssetGroupId > 0
            ? Edit(model)
            : Create(model);

        private bool Create(AssetGroupFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AssetGroup_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (UnitOfWork.AssetGroups.NameIsExisted(model.Name))
                return NameExisted(m => model.Name);

            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.DebtAccountId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.DebtAccountId, Messages.AnalyticalAccountShouldSelected);

            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.CreditAccountId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.CreditAccountId, Messages.AnalyticalAccountShouldSelected);

            var assetGroup = AssetGroup.New(model.Name, model.DepreciationRate, model.DebtAccountId, model.CreditAccountId, model.AssetsTitle);

            UnitOfWork.AssetGroups.Add(assetGroup);

            UnitOfWork.Complete(n => n.AssetGroup_Create);

            model.AssetGroupId = assetGroup.AssetGroupId;

            return SuccessCreate();
        }

        private bool Edit(AssetGroupFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AssetGroup_Edit))
                return Fail(RequestState.NoPermission);

            if (model.AssetGroupId <= 0)
                return Fail(RequestState.BadRequest);

            var assetGroup = UnitOfWork.AssetGroups.GetWithFields(model.AssetGroupId);

            if (assetGroup == null)
                return Fail(RequestState.NotFound);

            if (!ModelState.IsValid(model))
                return false;

            if (UnitOfWork.AssetGroups.NameIsExisted(model.Name, model.AssetGroupId))
                return NameExisted(m => model.Name);

            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.DebtAccountId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.DebtAccountId, Messages.AnalyticalAccountShouldSelected);

            if (!UnitOfWork.AccountingManuals.IsAnalyticalAccount(model.CreditAccountId, Settings.SingleAnalyticalLevel))
                return ModelState.AddError(m => model.CreditAccountId, Messages.AnalyticalAccountShouldSelected);

            assetGroup.Modify(model.Name, model.DepreciationRate, model.DebtAccountId, model.CreditAccountId, model.AssetsTitle);

            UnitOfWork.Complete(n => n.AssetGroup_Edit);

            return SuccessEdit();
        }

        public bool SaveField(AssetGroupFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AssetGroup_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model.FieldForm))
                return false;

            if (model.AssetGroupId <= 0)
                return Fail(RequestState.BadRequest);

            var assetGroup = UnitOfWork.AssetGroups.GetWithFields(model.AssetGroupId);

            if (assetGroup == null)
                return Fail(RequestState.NotFound);

            var done = model.FieldForm.AssetGroupFieldId > 0
                ? EditField(model, assetGroup)
                : AddField(model, assetGroup);

            if (!done)
                return false;

            UnitOfWork.Complete(n => n.AssetGroup_Edit);

            ResetFieldsForm(model, assetGroup);

            return Success(Messages.AssetGroupGroupSaved);
        }

        private bool AddField(AssetGroupFormModel model, AssetGroup assetGroup)
        {
            var fieldForm = model.FieldForm;

            var assetGroupField = AssetGroupField.New(fieldForm.Name, assetGroup, fieldForm.Type, fieldForm.Options);

            assetGroup.AssetGroupFields.Add(assetGroupField);

            return true;
        }

        private bool EditField(AssetGroupFormModel model, AssetGroup assetGroup)
        {
            var fieldForm = model.FieldForm;

            var assetGroupField = assetGroup.AssetGroupFields
                .FirstOrDefault(a => a.AssetGroupFieldId == fieldForm.AssetGroupFieldId);

            if (assetGroupField == null)
                return Fail(RequestState.NotFound);

            assetGroupField.Modify(fieldForm.Name, fieldForm.Type , fieldForm.Options);

            return true;
        }

        public bool SelectField(AssetGroupFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AssetGroup_Edit))
                return Fail(RequestState.NoPermission);

            if (model.FieldForm.AssetGroupFieldId <= 0)
                return Fail(RequestState.BadRequest);

            var assetGroupField = UnitOfWork.AssetGroupFields.Find(model.FieldForm.AssetGroupFieldId);

            if (assetGroupField == null)
                return Fail(RequestState.NotFound);

            model.FieldForm = new AssetGroupFieldForm()
            {
                Grid = model.FieldForm.Grid,
                Name = assetGroupField.Name,
                Type = assetGroupField.Type,
                AssetGroupFieldId = assetGroupField.AssetGroupFieldId,
                Options = assetGroupField.Options
            };

            return true;
        }

        public bool RemoveField(AssetGroupFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AssetGroup_Edit))
                return Fail(RequestState.NoPermission);

            if (model.AssetGroupId <= 0 || model.FieldForm.AssetGroupFieldId <= 0)
                return Fail(RequestState.BadRequest);

            var assetGroup = UnitOfWork.AssetGroups.GetWithFields(model.AssetGroupId);

            if (assetGroup == null)
                return Fail(RequestState.NotFound);

            var assetGroupField = assetGroup.AssetGroupFields
                .FirstOrDefault(a => a.AssetGroupFieldId == model.FieldForm.AssetGroupFieldId);

            if (assetGroupField == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.AssetGroupFields.Remove(assetGroupField);

            if (!UnitOfWork.TryComplete(n => n.AssetGroup_Edit))
                return Fail(UnitOfWork.Message);

            ResetFieldsForm(model, assetGroup);

            return SuccessDelete();
        }

        public bool Delete(AssetGroupFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AssetGroup_Delete))
                return Fail(RequestState.NoPermission);

            if (model.AssetGroupId <= 0)
                return Fail(RequestState.BadRequest);

            var assetGroup = UnitOfWork.AssetGroups.Find(model.AssetGroupId);

            if (assetGroup == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.AssetGroups.Remove(assetGroup);

            return !UnitOfWork.TryComplete(n => n.AssetGroup_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }


        private void ResetFieldsForm(AssetGroupFormModel model, AssetGroup assetGroup)
        {
            model.FieldForm = new AssetGroupFieldForm()
            {
                Grid = assetGroup.AssetGroupFields.ToGrid(),
            };
        }
    }
}