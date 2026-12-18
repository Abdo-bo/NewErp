using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class PromotionSettingBusiness : Business, IPromotionSettingBusiness
    {
        public PromotionSettingBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.PromotionSetting && permission;

        public PromotionSettingModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.PromotionSetting_Create))
                return Null<PromotionSettingModel>(RequestState.NoPermission);

            return new PromotionSettingModel()
            {
                CanCreate = ApplicationUser.Permissions.PromotionSetting_Create,
                CanEdit = ApplicationUser.Permissions.PromotionSetting_Edit,
                CanDelete = ApplicationUser.Permissions.PromotionSetting_Delete,
                Grid = UnitOfWork.PromotionSettings.GetAll().Where(p=>p.IsDeleted ==false ).OrderBy(u => u.FromDegree ).ToGrid()
            };
        }

        public void Refresh(PromotionSettingModel model)
        {
        }

        public bool Select(PromotionSettingModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.PromotionSetting_Edit))
                return Fail(RequestState.NoPermission);
            if (model.PromotionSettingId <= 0)
                return Fail(RequestState.BadRequest);

            var promotionSetting = UnitOfWork.PromotionSettings.Find(model.PromotionSettingId);

            if (promotionSetting == null)
                return Fail(RequestState.NotFound);



            model.FromDegree  = promotionSetting.FromDegree ;
            model.ToDegree  = promotionSetting.ToDegree ;
            model.YearsCount  = promotionSetting.YearsCount ;

            return true;
        }

        public bool Create(PromotionSettingModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.PromotionSetting_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var a= UnitOfWork.PromotionSettings.PromotionSettingsIsExisted(model.FromDegree, model.ToDegree);
          
            foreach (var Overlap in a)
            {
                for (var j = Overlap.FromDegree ; j <= Overlap .ToDegree; j++)
                {
                    if (j == model.FromDegree || j == model.ToDegree)
                    {
                        ModelState.AddError(m => model.ToDegree, "الرجاء التأكد من  الدرجات المدخلة");
                        return false;
                    }
                }
            }

            if (model.ToDegree <= model .FromDegree )
            {
                ModelState.AddError(m => model.ToDegree, "الرجاء التأكد من  الدرجات المدخلة ");
                return false;
            }


            if (model.YearsCount  <= 0 || model.YearsCount > 10)
            {
                ModelState.AddError(m => model.ToDegree, "الرجاء إدخال عدد السنوات ");
                return false;
            }

            var promotionSetting = PromotionSetting.New(model.FromDegree, model.ToDegree, model.YearsCount??0 ,false );

            UnitOfWork.PromotionSettings .Add(promotionSetting);

            UnitOfWork.Complete(n => n.PromotionSetting_Create, " " + " " + model.FromDegree  );

            return SuccessCreate();
        }

        public bool Edit(PromotionSettingModel model)
        {
            if (model.PromotionSettingId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.PromotionSetting_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var promotionSetting = UnitOfWork.PromotionSettings .Find(model.PromotionSettingId);

            if (promotionSetting == null)
                return Fail(RequestState.NotFound);

            var a = UnitOfWork.PromotionSettings.PromotionSettingsIsExisted(model.FromDegree, model.ToDegree).Where(p=>p.PromotionSettingId != promotionSetting.PromotionSettingId);

            foreach (var Overlap in a)
            {
                for (var j = Overlap.FromDegree; j <= Overlap.ToDegree; j++)
                {
                    if (j == model.FromDegree || j == model.ToDegree)
                    {
                        ModelState.AddError(m => model.ToDegree, "الرجاء التأكد من  الدرجات المدخلة");
                        return false;
                    }
                }
            }
            promotionSetting.Modify(model.FromDegree ,model.ToDegree ,model .YearsCount ??0);

            UnitOfWork.Complete(n => n.PromotionSetting_Edit, "" + " " + model.FromDegree );

            return SuccessEdit();
        }

        public bool Delete(PromotionSettingModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.PromotionSetting_Delete))
                return Fail(RequestState.NoPermission);

            if (model.PromotionSettingId <= 0)
                return Fail(RequestState.BadRequest);

            var promotionSetting = UnitOfWork.PromotionSettings .Find(model.PromotionSettingId);

            if (promotionSetting == null)
                return Fail(RequestState.NotFound);


            promotionSetting.Modify(true );

            UnitOfWork.Complete(n => n.PromotionSetting_Edit, "" + " " + model.FromDegree);


            //UnitOfWork.PromotionSettings .Remove(promotionSetting);
            //if (!UnitOfWork.TryComplete(n => n.PromotionSetting_Delete, " " + " " + model.FromDegree ))
            //    return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }
    }
}