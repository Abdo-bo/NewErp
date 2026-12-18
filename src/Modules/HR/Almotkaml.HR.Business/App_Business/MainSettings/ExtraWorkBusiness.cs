using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class ExtraWorkBusiness : Business, IExtraWorkBusiness
    {

        public ExtraWorkBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
                  => ApplicationUser.Permissions.Extrawork && permission;


        public ExtraWorkModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Extrawork_Create))
                return Null<ExtraWorkModel>(RequestState.NoPermission);

            return new ExtraWorkModel()
            {
                CanCreate = ApplicationUser.Permissions.Extrawork_Create,
                CanEdit = ApplicationUser.Permissions.Extrawork_Edit,
                CanDelete = ApplicationUser.Permissions.Extrawork_Delete,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                ExtraWorkGridRows = UnitOfWork.ExtraWorks.GetExtraWorkByEmployeeId(0).ToGrid()

            };
        }

        public void Refresh(ExtraWorkModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);
            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
            model.ExtraWorkGridRows = UnitOfWork.ExtraWorks.GetExtraWorkByEmployeeId(model.EmployeeId).ToGrid();
        }

        public bool Select(ExtraWorkModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Extrawork_Edit))
                return Fail(RequestState.NoPermission);
            if (model.ExtraWorkId <= 0)
                return Fail(RequestState.BadRequest);

            var extraWork = UnitOfWork.ExtraWorks.Find(model.ExtraWorkId);

            if (extraWork == null)
                return Fail(RequestState.NotFound);
            model.ExtraWorkId = extraWork.ExtraworkId;
            model.EmployeeId = extraWork.EmployeeId;
            model.Date = extraWork.Date.FormatToString();
            model.DateFrom = extraWork.DateFrom.FormatToString();
            model.DateTo = extraWork.DateTo.FormatToString();
            model.DecisionNumber = extraWork.DecisionNumber;
            model.HoursCount = extraWork.HoursCount;

            return true;
        }

        public bool Create(ExtraWorkModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Extrawork_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            //حساب إجمالي عدد ساعات العمل الإضافي العادي
            var extraworkHoursCount = GetExtraWorkHours(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), Settings,model );
            //حساب إجمالي عدد ساعات العمل الإضافي العادي الممتاز
            var extraworkVacationHoursCount = GetVacationExtraWorkHours(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), Settings, model);

            var extrawork = UnitOfWork.ExtraWorks.GetExtraworkWithEmployee(model.EmployeeId, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());

            if (extrawork)
            {
                ModelState.AddError(m => model.EmployeeId, "لقد تم تكليف هدا الموظف في هده الفترة الزمنية فما سبق الرجاء التأكد");
                return false;
            }

            var extrawork2 = UnitOfWork.ExtraWorks .CheckExtraDateMonth (new DateTime (model .ExtraDateYear ,model.ExtraDateMonth ,1), Settings);
            if (extrawork2)
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد هدا الشهر غير موجود في المرتبات ");
                return false;
            }
            // التأكد من عدم تسجيل العمل الإضافي في  الشهر المغلق
            var extrawork1 = UnitOfWork.ExtraWorks.CheckSalaryMonthIsClosed (model.ExtraDateMonth, model.ExtraDateYear, Settings);
            if (extrawork1)
            {
                ModelState.AddError(m => model.EmployeeId, "هدا الشهر مقفل لايمكنك الاستقطاع منه");
                return false;
            }


            var extraWork = Extrawork.New()
                 .WithEmployeeId(model.EmployeeId)
                        .WithHoursCount(model.HoursCount)
                        .WithDecisionNumber(model.DecisionNumber)
                        .WithDate(model.Date.ToDateTime())
                        .WithIDateFrom(model.DateFrom.ToDateTime())
                        .WithDateTo(model.DateTo.ToDateTime())
                        .WithExtraworkHoursCount(extraworkHoursCount)
                        .WithExtraWorkVacationHoursCount(extraworkVacationHoursCount)
                        .WithExtraDateMonth (model .ExtraDateMonth )
                        .WithExtraDateYear (model .ExtraDateYear )
                        .Biuld();
            UnitOfWork.ExtraWorks.Add(extraWork);

            UnitOfWork.Complete(n => n.Extrawork_Create, "تم اضافة عمل اضافي");
            Clear(model);

            return SuccessCreate();
        }

        public bool Edit(ExtraWorkModel model)
        {
            if (model.ExtraWorkId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Extrawork_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var extraWork = UnitOfWork.ExtraWorks.Find(model.ExtraWorkId);

            //حساب إجمالي عدد ساعات العمل الإضافي العادي
            var extraworkHoursCount = GetExtraWorkHours(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), Settings, model);
            //حساب إجمالي عدد ساعات العمل الإضافي العادي الممتاز
            var extraworkVacationHoursCount = GetVacationExtraWorkHours(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), Settings, model);

            var extraworks = UnitOfWork.ExtraWorks.GetExtraworkWithEmployee(model.EmployeeId, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());

            if (extraworks)
            {
                ModelState.AddError(m => model.EmployeeId, "لقد تم تكليف هدا الموظف في هده الفترة الزمنية فما سبق الرجاء التأكد");
                return false;
            }

            var extrawork2 = UnitOfWork.ExtraWorks.CheckExtraDateMonth(new DateTime(model.ExtraDateYear, model.ExtraDateMonth, 1), Settings);
            if (extrawork2)
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد هدا الشهر غير موجود في المرتبات ");
                return false;
            }
            // التأكد من عدم تسجيل العمل الإضافي في  الشهر المغلق
            var extrawork1 = UnitOfWork.ExtraWorks.CheckSalaryMonthIsClosed(model.ExtraDateMonth, model.ExtraDateYear, Settings);
            if (extrawork1)
            {
                ModelState.AddError(m => model.EmployeeId, "هدا الشهر مقفل لايمكنك الاستقطاع منه");
                return false;
            }


            if (extraWork == null)
                return Fail(RequestState.NotFound);

                 extraWork.Modify()
                .Employee(model.EmployeeId)
                .HoursCount(model.HoursCount)
                .DecisionNumber(model.DecisionNumber)
                .Date(model.Date.ToDateTime())
                .DateFrom(model.DateFrom.ToDateTime())
                .DateTo(model.DateTo.ToDateTime())
                .Confirm();

            UnitOfWork.Complete(n => n.Extrawork_Edit, "تم تعديل على عمل اضافي");

            Clear(model);
            return SuccessEdit();
        }

        public bool Delete(ExtraWorkModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Extrawork_Delete))
                return Fail(RequestState.NoPermission);

            if (model.ExtraWorkId <= 0)
                return Fail(RequestState.BadRequest);

            var extraWork = UnitOfWork.ExtraWorks.Find(model.ExtraWorkId);

            if (extraWork == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.ExtraWorks.Remove(extraWork);

            if (!UnitOfWork.TryComplete(n => n.Extrawork_Delete, "تم حذف عمل اضافي"))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

        private void Clear(ExtraWorkModel model)
        {
            model.Date = "";
            model.DateFrom = "";
            model.DateTo = "";
            model.DecisionNumber = "";
            model.ExtraWorkId = 0;
            model.HoursCount = 0;
            model.ExtraDateMonth = 0;
            model.ExtraDateYear = 0;
       

        }

        public int GetExtraWorkHours(DateTime dateFrom, DateTime dateTo, ISettings settings, ExtraWorkModel model)
        {

            var FromDate = dateFrom;
            var ToDate = dateTo;

            var DaysCount = 0;
            for (var i = FromDate; i <= ToDate;)
            {
                switch (FromDate.DayOfWeek)
                {
                    case DayOfWeek.Saturday:
                        if (!settings.Saturday)
                            DaysCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Sunday:
                        if (!settings.Sunday)
                            DaysCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Monday:
                        if (!settings.Monday)
                            DaysCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Tuesday:
                        if (!settings.Tuesday)
                            DaysCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Wednesday:
                        if (!settings.Wednesday)
                            DaysCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Thursday:
                        if (!settings.Thursday)
                            DaysCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Friday:
                        if (!settings.Friday)
                            DaysCount += 1;
                        i = i.AddDays(1);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(FromDate));
                }
                // التأكد من التاريخ(اخر يوم من الشهر)
                if (FromDate.Day < DateTime.DaysInMonth(FromDate.Year, FromDate.Month))
                    FromDate = FromDate.AddDays(1);
                else if (FromDate.Day == DateTime.DaysInMonth(FromDate.Year, FromDate.Month))
                    FromDate = FromDate.AddDays(1);
                else
                    break;
            }

           DaysCount = DaysCount * model .HoursCount ;
            return DaysCount ;
        }
        public int GetVacationExtraWorkHours(DateTime dateFrom, DateTime dateTo, ISettings settings, ExtraWorkModel model)
        {

            var FromDate = dateFrom;
            var ToDate = dateTo;

            var DaysVacationCount = 0;
            for (var i = FromDate; i <= ToDate;)
            {
                switch (FromDate.DayOfWeek)
                {
                    case DayOfWeek.Saturday:
                        if (settings.Saturday)
                            DaysVacationCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Sunday:
                        if (settings.Sunday)
                            DaysVacationCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Monday:
                        if (settings.Monday)
                            DaysVacationCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Tuesday:
                        if (settings.Tuesday)
                            DaysVacationCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Wednesday:
                        if (settings.Wednesday)
                            DaysVacationCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Thursday:
                        if (settings.Thursday)
                            DaysVacationCount += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Friday:
                        if (settings.Friday)
                            DaysVacationCount += 1;
                        i = i.AddDays(1);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(FromDate));
                }
                // التأكد من التاريخ(اخر يوم من الشهر)
                if (FromDate.Day < DateTime.DaysInMonth(FromDate.Year, FromDate.Month))
                    FromDate = FromDate.AddDays(1);
                else if (FromDate.Day == DateTime.DaysInMonth(FromDate.Year, FromDate.Month))
                    FromDate = FromDate.AddDays(1);
                else
                    break;
            }

            DaysVacationCount = DaysVacationCount * model.HoursCount;
            return DaysVacationCount;
        }
    }
}
