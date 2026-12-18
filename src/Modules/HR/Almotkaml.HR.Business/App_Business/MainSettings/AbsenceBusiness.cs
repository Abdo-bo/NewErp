using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class AbsenceBusiness : Business, IAbsenceBusiness
    {
        public AbsenceBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Absence && permission;

        public AbsenceModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Absence_Create))
                return Null<AbsenceModel>(RequestState.NoPermission);

            return new AbsenceModel()
            {
                CanCreate = ApplicationUser.Permissions.Absence_Create,
                CanEdit = ApplicationUser.Permissions.Absence_Edit,
                CanDelete = ApplicationUser.Permissions.Absence_Delete,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                AbsenceGrid = UnitOfWork.Absences.GetAbsenceByEmployeeId(0).ToGrid(),
            };
        }

        public void Refresh(AbsenceModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
            model.AbsenceGrid = UnitOfWork.Absences.GetAbsenceByEmployeeId(model.EmployeeId).ToGrid();
        }

        public bool Select(AbsenceModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Absence_Edit))
                return Fail(RequestState.NoPermission);
            if (model.AbsenceId <= 0)
                return Fail(RequestState.BadRequest);

            var absence = UnitOfWork.Absences.Find(model.AbsenceId);

            if (absence == null)
                return Fail(RequestState.NotFound);
            model.AbsenceId = absence.AbsenceId;
            model.EmployeeId = absence.EmployeeId;
            model.Note = absence.Note;
            model.AbsenceType = absence.AbsenceType;
            model.Date = absence.Date.FormatToString();
            model.DeductionMonth = absence.DeductionMonth;
            model.DeductionYear = absence.DeductionYear;
            model.AbsenceDay = absence.AbsenceDay;
            return true;
        }

        public bool Create(AbsenceModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Absence_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            //التأكد من عدم تسجيل الغياب في نفس الشهر وذلك بعدم تجاوز 30 يوم
            var absences = UnitOfWork.Absences.CheckAbsenceDaysInMonth(model.EmployeeId, model.Date.ToDateTime(), model.AbsenceDay);
            if (absences)
            {
                ModelState.AddError(m => model.EmployeeId, "لقد تم تسجيل الغياب لهذا الموظف في هذا الشهر - لا يسمح بتجاوز عدد 30 يوم");
                return false;
            }


            var _DeductionMonth = model.DeductionMonth ?? 0;
            var _DeductionYear = model.DeductionYear ?? 0;
            if (model.AbsenceType == AbsenceType.NoExcuse)
            {
                if (_DeductionMonth == 0 || _DeductionYear == 0)
                {
                    ModelState.AddError(m => model.DeductionMonth, "الرجاء التأكد من تاريخ الإستقطاع قبل المتابعة");
                    return false;
                }

                // التأكد من عدم تسجيل الغياب في  الشهر المغلق
                var absences1 = UnitOfWork.Absences.CheckDeductionAbsence(_DeductionMonth, _DeductionYear, Settings);
                if (absences1)
                {
                    ModelState.AddError(m => model.EmployeeId, "هذا الشهر مقفل لايمكنك الاستقطاع منه");
                    return false;
                }

                var absences2 = UnitOfWork.Absences.CheckDeductionDate(_DeductionMonth, _DeductionYear, Settings);
                if (absences2)
                {
                    ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد هذا الشهر غير موجود في المرتبات ");
                    return false;
                }
            }


            var absence = Absence.New()
                .WithAbsenceType(model.AbsenceType)
                .WithDate(model.Date.ToDateTime())
                .WithDeductionMonth(_DeductionMonth)
                .WithDeductionYear(_DeductionYear)
                .WithNote(model.Note)
                .WithDay(model.AbsenceDay)
                .WithEmployeeId(model.EmployeeId)
                .Biuld();

            UnitOfWork.Absences.Add(absence);

            UnitOfWork.Complete(n => n.Absence_Create, "قام بالإضافه على بيانات غياب ");
            model.AbsenceGrid = UnitOfWork.Absences.GetAbsenceByEmployeeId(model.EmployeeId).ToGrid();
            Clear(model);
            return SuccessCreate();
        }

        public bool Edit(AbsenceModel model)
        {
            if (model.AbsenceId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Absence_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var _DeductionMonth = model.DeductionMonth ?? 0;
            var _DeductionYear = model.DeductionYear ?? 0;
            if (model.AbsenceType == AbsenceType.NoExcuse)
            {
                if (_DeductionMonth == 0 || _DeductionYear == 0)
                {
                    ModelState.AddError(m => model.DeductionMonth, "الرجاء التأكد من تاريخ الإستقطاع قبل المتابعة");
                    return false;
                }

                // التأكد من عدم تسجيل الغياب في  الشهر المغلق
                var absences1 = UnitOfWork.Absences.CheckDeductionAbsence(_DeductionMonth, _DeductionYear, Settings);
                if (absences1)
                {
                    ModelState.AddError(m => model.EmployeeId, "هذا الشهر مقفل لايمكنك الاستقطاع منه");
                    return false;
                }

                var absences2 = UnitOfWork.Absences.CheckDeductionDate(_DeductionMonth, _DeductionYear, Settings);
                if (absences2)
                {
                    ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد هذا الشهر غير موجود في المرتبات ");
                    return false;
                }
            }

            var absence = UnitOfWork.Absences.Find(model.AbsenceId);

            if (absence == null)
                return Fail(RequestState.NotFound);

            //التأكد من عدم تسجيل الغياب في نفس الشهر وذلك بعدم تجاوز 30 يوم
            var _newDateAbsence = model.Date.ToDateTime();
            var _oldDateAbsence = absence.Date;
            if (_newDateAbsence != _oldDateAbsence)
            {
                absence.Modify().Date(model.Date.ToDateTime()).Confirm();
                UnitOfWork.Complete(n => n.Absence_Edit, "قام بالتحديث على بيانات الغياب");
            }
            var editDay = model.AbsenceDay - absence.AbsenceDay;
            var absences = UnitOfWork.Absences.CheckAbsenceDaysInMonth(model.EmployeeId, model.Date.ToDateTime(), editDay);
            if (absences && (_newDateAbsence != _oldDateAbsence))
            {
                absence.Modify().Date(_oldDateAbsence).Confirm();
                UnitOfWork.Complete(n => n.Absence_Edit, "قام بالتحديث على بيانات الغياب");

                ModelState.AddError(m => model.EmployeeId, "لقد تم تسجيل الغياب لهذا الموظف في هذا الشهر - لا يسمح بتجاوز عدد 30 يوم");
                return false;
            }
            if (absences)
            {
                ModelState.AddError(m => model.EmployeeId, "لقد تم تسجيل الغياب لهذا الموظف في هذا الشهر - لا يسمح بتجاوز عدد 30 يوم");
                return false;
            }

            absence.Modify()
                .AbsenceType(model.AbsenceType)
                .Date(model.Date.ToDateTime())
                .DeductionMonth(_DeductionMonth)
                .DeductionYear(_DeductionYear)
                .Note(model.Note)
                .Days(model.AbsenceDay)
                .Confirm();

            UnitOfWork.Complete(n => n.Absence_Edit, "قام بالتحديث على بيانات الغياب");

            Clear(model);
            model.AbsenceGrid = UnitOfWork.Absences.GetAbsenceByEmployeeId(model.EmployeeId).ToGrid();
            return SuccessEdit();
        }

        public bool Delete(AbsenceModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Absence_Delete))
                return Fail(RequestState.NoPermission);

            if (model.AbsenceId <= 0)
                return Fail(RequestState.BadRequest);

            var absence = UnitOfWork.Absences.Find(model.AbsenceId);

            if (absence == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.Absences.Remove(absence);

            if (!UnitOfWork.TryComplete(n => n.Absence_Delete, "قام بحذف في بيانات الغياب "))
                return Fail(UnitOfWork.Message);

            model.AbsenceGrid = UnitOfWork.Absences.GetAbsenceByEmployeeId(model.EmployeeId).ToGrid();
            return SuccessDelete();
        }

        private void Clear(AbsenceModel model)
        {
            model.AbsenceId = 0;
            model.Date = "";
            model.Note = "";
            model.AbsenceType = 0;
            model.DeductionMonth = 0;
            model.DeductionYear = 0;
            model.AbsenceDay = 0;
        }

    }
}