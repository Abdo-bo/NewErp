using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Assets
{
    public sealed class AssetBusiness : Business, IAssetBusiness
    {
        internal AssetBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Asset && permission;

        public AssetIndexModel Index() => Index(0);
        public AssetIndexModel Index(int assetGroupId)
        {
            if (!HavePermission())
                return Null<AssetIndexModel>(RequestState.NoPermission);

            var assetGroups = assetGroupId > 0
                ? UnitOfWork.AssetGroups.GetBy(ApplicationUser.Year, assetGroupId)
                : UnitOfWork.AssetGroups.GetBy(ApplicationUser.Year);

            return new AssetIndexModel()
            {
                CanCreate = ApplicationUser.Permissions.Asset_Create,
                CanEdit = ApplicationUser.Permissions.Asset_Edit,
                CanDelete = ApplicationUser.Permissions.Asset_Delete,
                AssetGroupId = assetGroupId,
                AssetGroupList = UnitOfWork.AssetGroups.GetAll().ToList(),
                GridGroups = assetGroups.ToList().ToGridGroup(),
            };
        }

        public void Refresh(AssetFormModel model)
        {
            if (model.AssetGroupId > 0)
            {
                var assetGroup = UnitOfWork.AssetGroups.GetWithFields(model.AssetGroupId);
                model.Number = UnitOfWork.Assets.GetMaxNumber(model.AssetGroupId);

                if (assetGroup == null)
                    return;

                model.AssetsTitle = assetGroup.AssetsTitle;
                model.AssetFieldForms = assetGroup.AssetGroupFields.ToFieldList(model.AssetFieldForms);
            }
            else
            {
                model.AssetsTitle = string.Empty;
                model.AssetFieldForms = new List<AssetFieldForm>();
                model.Number = 0;
            }
        }

        public void Refresh(AssetFormModel model, int id)
        {
            var asset = UnitOfWork.Assets.GetAssetWithFields(id);

            if (asset == null)
                return;

            if (model.AssetGroupId > 0)
            {
                var assetGroup = UnitOfWork.AssetGroups.GetWithFields(model.AssetGroupId);

                if (assetGroup == null)
                    return;

                model.AssetsTitle = assetGroup.AssetsTitle;
                model.AssetFieldForms = assetGroup.AssetGroupFields.ToFieldList(model.AssetFieldForms, asset.AssetFields);
            }
            else
            {
                model.AssetsTitle = string.Empty;
                model.AssetFieldForms = new List<AssetFieldForm>();
            }
        }

        public AssetFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Asset_Create))
                return Null<AssetFormModel>(RequestState.NoPermission);

            return new AssetFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.Asset_Create,
                AssetGroupList = UnitOfWork.AssetGroups.GetAll().ToList(),
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
            };
        }

        public bool Create(AssetFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Asset_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (LimitExceeded(UnitOfWork.Assets))
                return false;

            var asset = Asset.New()
                .WithNumber(UnitOfWork.Assets.GetMaxNumber(model.AssetGroupId))
                .WithShortDescription(model.ShortDescription)
                .UsedInDate(model.UseDate.ToDateTime())
                .PurchaseInDate(model.PurchaseDate?.ToNullableDateTime())
                .WithCost(model.Cost)
                .WithPastDepreciationValue(model.PastTotalDepreciationValue)
                .WithCostCenterId(model.CostCenterId)
                .RelatedToGroupId(model.AssetGroupId)
                .Build();

            foreach (var form in model.AssetFieldForms)
            {
                var assetGroupField = UnitOfWork.AssetGroupFields.Find(form.AssetGroupFieldId);

                if (assetGroupField == null)
                    continue;

                asset.AssetFields.Add(AssetField.New(assetGroupField, asset, form.Value));
            }

            UnitOfWork.Assets.Add(asset);

            UnitOfWork.Complete(n => n.Asset_Create);

            return SuccessCreate();
        }

        public AssetFormModel Find(int id)
        {
            if (!HavePermission())
                return Null<AssetFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<AssetFormModel>(RequestState.BadRequest);

            var asset = UnitOfWork.Assets.GetAssetWithFields(id);

            if (asset == null)
                return Null<AssetFormModel>(RequestState.NotFound);

            return new AssetFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.Asset_Edit,
                AssetGroupId = asset.AssetGroupId,
                CostCenterList = UnitOfWork.CostCenters.GetAll().ToList(),
                ShortDescription = asset.ShortDescription,
                CostCenterId = asset.CostCenterId,
                AssetFieldForms = UnitOfWork.AssetGroupFields.GetByAssetGroup(asset.AssetGroupId)
                    .ToFieldList(new List<AssetFieldForm>(), asset.AssetFields),
                AssetGroupList = UnitOfWork.AssetGroups.GetAll().ToList(),
                IsSuspended = asset.IsSuspended,
                Cost = asset.Cost,
                UseDate = asset.UseDate.FormatToString(),
                PastTotalDepreciationValue = asset.PastTotalDepreciationValue,
                PurchaseDate = asset.PurchaseDate.FormatToString(),
                SuspensionDate = asset.SuspensionDate.FormatToString(),
                SuspentionNote = asset.SuspentionNote,
                AssetsTitle = asset.AssetGroup?.AssetsTitle,
                Number = asset.Number
            };
        }

        public bool Edit(int id, AssetFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Asset_Edit))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var asset = UnitOfWork.Assets.GetAssetWithFields(id);

            if (asset == null)
                return Fail(RequestState.NotFound);

            if (!ModelState.IsValid(model))
                return false;

            // do suspend
            if (model.IsSuspended && asset.IsSuspended == false)
                asset.Suspend(model.SuspentionNote, model.SuspensionDate.ToDateTime());

            // do reactivate
            if (model.IsSuspended == false && asset.IsSuspended)
                asset.Activate();

            if (UnitOfWork.Assets.AssetIsUsed(id, asset.UseDate))
            {
                asset.Modify(model.ShortDescription, model.PurchaseDate?.ToNullableDateTime());
                Fail(Messages.AssetIsUsedAndNotModified);
            }
            else
            {
                asset.ModifyAll()
                    .ShortDescription(model.ShortDescription)
                    .Cost(model.Cost)
                    .PastDepreciationValue(model.PastTotalDepreciationValue)
                    .PurchaseDate(model.PurchaseDate?.ToNullableDateTime())
                    .RelatedToGroup(model.AssetGroupId, UnitOfWork.Assets.GetMaxNumber(model.AssetGroupId))
                    .UseDate(model.UseDate.ToDateTime())
                    .WithCostCenter(model.CostCenterId)
                    .Confirm();
            }

            foreach (var form in model.AssetFieldForms)
            {
                var assetField = asset.AssetFields
                    .FirstOrDefault(a => a.AssetGroupFieldId == form.AssetGroupFieldId);

                if (assetField == null)
                {
                    asset.AssetFields.Add(AssetField.New(form.AssetGroupFieldId, id, form.Value));
                    continue;
                }

                assetField.Modify(form.Value);
            }

            UnitOfWork.Complete(n => n.Asset_Edit);

            return SuccessEdit();
        }

        public bool Delete(int id, AssetFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Asset_Delete))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var asset = UnitOfWork.Assets.Find(id);

            if (asset == null)
                return Fail(RequestState.NotFound);

            if (!UnitOfWork.Assets.AssetIsUsed(id, asset.UseDate))
                return Fail(Messages.AssetIsUsedAndCantDeleted);

            UnitOfWork.Assets.Remove(asset);

            return !UnitOfWork.TryComplete(n => n.Asset_Delete)
                ? Fail(UnitOfWork.Message)
                : SuccessDelete();
        }
    }
}