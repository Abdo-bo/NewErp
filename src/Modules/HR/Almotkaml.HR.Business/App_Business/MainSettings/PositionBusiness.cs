using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Linq;
using Almotkaml.HR.Abstraction;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class PositionBusiness : Business, IPositionBusiness
    {
        public PositionBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Position && permission;


        public PositionModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Position_Create))
                return Null<PositionModel>(RequestState.NoPermission);

            return new PositionModel()
            {
                CanCreate = ApplicationUser.Permissions.Position_Create,
                CanEdit = ApplicationUser.Permissions.Position_Edit,
                CanDelete = ApplicationUser.Permissions.Position_Delete,
                PositionGrid = UnitOfWork.Positions
                    .GetAll()
                    .Select(a => new PositionGridRow()
                    {
                        PositionId = a.PositionId,
                        Name = a.Name
                    }),
            };
        }

        public void Refresh(PositionModel model)
        {

        }

        public bool Select(PositionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Position_Edit))
                return Fail(RequestState.NoPermission);
            if (model.PositionId <= 0)
                return Fail(RequestState.BadRequest);

            var position = UnitOfWork.Positions.Find(model.PositionId);

            if (position == null)
                return Fail(RequestState.NotFound);

            model.Name = position.Name;
            return true;

        }

        public bool Create(PositionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Position_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (UnitOfWork.Positions.NameIsExisted(model.Name))
                return NameExisted();
            var position = Position.New(model.Name);
            UnitOfWork.Positions.Add(position);

            UnitOfWork.Complete(n => n.Position_Create, "قام بالإضافه على المناصب" + " " + position.Name);

            return SuccessCreate();


        }

        public bool Edit(PositionModel model)
        {
            if (model.PositionId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Position_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var position = UnitOfWork.Positions.Find(model.PositionId);

            if (position == null)
                return Fail(RequestState.NotFound);

            if (UnitOfWork.Positions.NameIsExisted(model.Name, model.PositionId))
                return NameExisted();
            position.Modify(model.Name);

            UnitOfWork.Complete(n => n.Position_Edit, "قام بالتعديل على المناصب" + " " + position.Name);

            return SuccessEdit();
        }

        public bool Delete(PositionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Position_Delete))
                return Fail(RequestState.NoPermission);

            if (model.PositionId <= 0)
                return Fail(RequestState.BadRequest);

            var position = UnitOfWork.Positions.Find(model.PositionId);

            if (position == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.Positions.Remove(position);

            if (!UnitOfWork.TryComplete(n => n.Position_Delete, "قام بالحذف من المناصب" + " " + position.Name))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

    }
}