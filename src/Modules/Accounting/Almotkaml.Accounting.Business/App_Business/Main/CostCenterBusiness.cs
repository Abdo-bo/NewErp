using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Main
{
    public sealed class CostCenterBusiness : Business, ICostCenterBusiness
    {

        public CostCenterBusiness(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
          => ApplicationUser.Permissions.CostCenter && permission;
        public CostCenterIndexModel Index()
        {
            if (!HavePermission())
                return Null<CostCenterIndexModel>(RequestState.NoPermission);

            var grid = UnitOfWork.CostCenters
                .GetAll().Select(c => new CostCenterGridRow()
                {
                    CostCenterId = c.CostCenterId,
                    Name = c.Name,
                    Code = c.Code
                });

            return new CostCenterIndexModel()
            {
                CostCenterGrid = grid,
                CanCreate = ApplicationUser.Permissions.CostCenter_Create,
                CanEdit = ApplicationUser.Permissions.CostCenter_Edit,
                CanDelete = ApplicationUser.Permissions.CostCenter_Delete,
            };
        }

        public void Refresh(CostCenterFormModel model)
        {

        }

        public CostCenterFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.CostCenter_Create))
                return Null<CostCenterFormModel>(RequestState.NoPermission);

            return new CostCenterFormModel()
            {
                CanSubmit = ApplicationUser.Permissions.CostCenter_Create
            };

        }

        public bool Create(CostCenterFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.CostCenter_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (LimitExceeded(UnitOfWork.CostCenters))
                return false;

            if (UnitOfWork.CostCenters.NameIsExisted(model.Name))
                return NameExisted(m => model.Name);

            var costCenter = CostCenter.New(model.Name, model.Code);

            UnitOfWork.CostCenters.Add(costCenter);

            UnitOfWork.Complete(n => n.CostCenter_Create);

            return SuccessCreate();
        }

        public CostCenterFormModel Find(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.CostCenter_Edit))
                return Null<CostCenterFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<CostCenterFormModel>(RequestState.BadRequest);

            var costCenter = UnitOfWork.CostCenters.Find(id);

            return new CostCenterFormModel()
            {
                Name = costCenter.Name,
                Code = costCenter.Code,
                CanSubmit = ApplicationUser.Permissions.CostCenter_Edit
            };
        }

        public bool Edit(int id, CostCenterFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.CostCenter_Edit))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            if (!ModelState.IsValid(model))
                return false;

            var costCenter = UnitOfWork.CostCenters.Find(id);

            if (costCenter == null)
                return Fail(RequestState.NotFound);

            if (UnitOfWork.CostCenters.NameIsExisted(model.Name, id))
                return NameExisted(m => model.Name);

            costCenter.Modify(model.Name, model.Code);

            UnitOfWork.Complete(n => n.CostCenter_Edit);

            return SuccessEdit();
        }

        public bool Delete(int id, CostCenterFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.CostCenter_Delete))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var costCenter = UnitOfWork.CostCenters.Find(id);

            if (costCenter == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.CostCenters.Remove(costCenter);

            return UnitOfWork.TryComplete(n => n.CostCenter_Delete) || Fail(UnitOfWork.Message);
        }
    }
}