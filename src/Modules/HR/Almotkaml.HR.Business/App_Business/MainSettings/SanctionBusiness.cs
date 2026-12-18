using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class SanctionBusiness : Business, ISanctionBusiness
    {
        public SanctionBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Sanction && permission;

        public SanctionModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Sanction_Create))
                return Null<SanctionModel>(RequestState.NoPermission);

            return new SanctionModel()
            {
                CanCreate = ApplicationUser.Permissions.Sanction_Create,
                CanEdit = ApplicationUser.Permissions.Sanction_Edit,
                CanDelete = ApplicationUser.Permissions.Sanction_Delete,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                SanctionGrid = UnitOfWork.Sanctions.GetSanctionByEmployeeId(0).ToGrid(),
                SanctionTypeList = UnitOfWork.SanctionTypes.GetAll().ToList(),
            };
        }

        public void Refresh(SanctionModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

            if (employee == null)
                return;
            var sanctionType = UnitOfWork.SanctionTypes.Find(model.SanctionTypeId);
            model.EmployeeName = employee.GetFullName();
            model.SanctionGrid = UnitOfWork.Sanctions.GetSanctionByEmployeeId(model.EmployeeId).ToGrid();
            model.SanctionTypeList = UnitOfWork.SanctionTypes.GetAll().ToList();
            model.SanctionClassification = sanctionType?.SanctionClassification ?? 0;
        }

        public bool Select(SanctionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Sanction_Edit))
                return Fail(RequestState.NoPermission);
            if (model.SanctionId <= 0)
                return Fail(RequestState.BadRequest);

            var sanction = UnitOfWork.Sanctions.Find(model.SanctionId);

            if (sanction == null)
                return Fail(RequestState.NotFound);
            model.SanctionId = sanction.SanctionId;
            model.EmployeeId = sanction.EmployeeId;
            model.Cause = sanction.Cause;
            model.SanctionTypeId = sanction.SanctionTypeId;
            model.Date = sanction.Date.FormatToString();
            model.SanctionClassification = sanction?.SanctionType?.SanctionClassification ?? 0;
            model.SanctionsDay = sanction.SanctionDay;
            model.DeductionMonth = sanction.DeductionMonth;
            model.DeductionYear = sanction.DeductionYear;
            return true;
        }

        public bool Create(SanctionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Sanction_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var _DeductionMonth = model.DeductionMonth ?? 0;
            var _DeductionYear = model.DeductionYear ?? 0;
            if (model.SanctionClassification == SanctionClassification.FinancialSanction && (_DeductionMonth == 0 || _DeductionYear == 0))
            {
                ModelState.AddError(m => model.DeductionMonth, "الرجاء التأكد من تاريخ الإستقطاع قبل المتابعة");
                return false;
            }

            var sanction = Sanction.New()
                .WithSanctionTypeId(model.SanctionTypeId)
                .WithDate(model.Date.ToDateTime())
                .WithCause(model.Cause)
                .WithSanctionDay(model.SanctionsDay)
                .WithDeductionMonth(_DeductionMonth)
                .WithDeductionYear(_DeductionYear)
                .WithEmployeeId(model.EmployeeId)
                .Biuld();
            UnitOfWork.Sanctions.Add(sanction);

            UnitOfWork.Complete(n => n.Sanction_Create, "تم اضافة عقوبه");
            Clear(model);
            return SuccessCreate();
        }

        public bool Edit(SanctionModel model)
        {
            if (model.SanctionId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Sanction_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var _DeductionMonth = model.DeductionMonth ?? 0;
            var _DeductionYear = model.DeductionYear ?? 0;
            if (model.SanctionClassification == SanctionClassification.FinancialSanction && (_DeductionMonth == 0 || _DeductionYear == 0))
            {
                ModelState.AddError(m => model.DeductionMonth, "الرجاء التأكد من تاريخ الإستقطاع قبل المتابعة");
                return false;
            }

            var sanction = UnitOfWork.Sanctions.Find(model.SanctionId);
            if (sanction == null)
                return Fail(RequestState.NotFound);

            sanction.Modify()
                .SanctionType(model.SanctionTypeId)
                .Date(model.Date.ToDateTime())
                .Cause(model.Cause)
                .SanctionsDay(model.SanctionsDay)
                .DeductionMonth(_DeductionMonth)
                .DeductionYear(_DeductionYear)
                .Employee(model.EmployeeId)
                .Confirm();

            UnitOfWork.Complete(n => n.Sanction_Edit, "تم تعديل على عقوبه");

            Clear(model);
            return SuccessEdit();
        }

        public bool Delete(SanctionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Sanction_Delete))
                return Fail(RequestState.NoPermission);

            if (model.SanctionId <= 0)
                return Fail(RequestState.BadRequest);

            var sanction = UnitOfWork.Sanctions.Find(model.SanctionId);

            if (sanction == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.Sanctions.Remove(sanction);

            if (!UnitOfWork.TryComplete(n => n.Sanction_Delete, "تم حذف عقوبه"))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

        private void Clear(SanctionModel model)
        {
            model.SanctionId = 0;
            model.Date = "";
            model.Cause = "";
            model.SanctionTypeId = 0;
            model.SanctionsDay = 0;
            model.DeductionMonth = 0;
            model.DeductionYear = 0;
        }

    }
}