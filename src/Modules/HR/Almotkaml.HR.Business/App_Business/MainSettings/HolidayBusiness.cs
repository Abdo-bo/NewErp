using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;
using Almotkaml.Extensions;
using System.Linq;
using System.Collections.Generic;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class HolidayBusiness : Business, IHolidayBusiness
    {
        public HolidayBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Holiday && permission;


        public HolidayModel Prepare()
        {

            if (!HavePermission(ApplicationUser.Permissions.Holiday_Create))
                return Null<HolidayModel>(RequestState.NoPermission);

            return new HolidayModel()
            {
                CanCreate = ApplicationUser.Permissions.Holiday_Create,
                CanEdit = ApplicationUser.Permissions.Holiday_Edit,
                CanDelete = ApplicationUser.Permissions.Holiday_Delete,
                HolidayGrid = UnitOfWork.Holidays.GetAll().ToGrid()
            };
        }

        public void Refresh(HolidayModel model)
        {

        }

        public bool Select(HolidayModel model)
        {

            if (!HavePermission(ApplicationUser.Permissions.Holiday_Edit))
                return Fail(RequestState.NoPermission);
            if (model.HolidayId <= 0)
                return Fail(RequestState.BadRequest);

            var holiday = UnitOfWork.Holidays.Find(model.HolidayId);

            if (holiday == null)
                return Fail(RequestState.NotFound);

            model.Name = holiday.Name;
            model.DayFrom = holiday.DayFrom;
            model.DayTo = holiday.DayTo;
            model.MonthFrom = holiday.MonthFrom;
            model.MonthTo = holiday.MonthTo;
            return true;
        }

        public bool Create(HolidayModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Holiday_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (UnitOfWork.Holidays.NameIsExisted(model.Name))
                return NameExisted();
            var holidays = UnitOfWork.Holidays.HolidaysIsExisted(model.DayFrom, model.DayTo);
            var dateFrom = new DateTime(DateTime.Now.Year, model.MonthFrom, model.DayFrom);
            var dateTo = new DateTime(DateTime.Now.Year, model.MonthTo, model.DayTo);
            foreach (var s in holidays)
            {
                var holidayStart = new DateTime(DateTime.Now.Year, s.MonthFrom, s.DayFrom);
                var holidayEnd = new DateTime(DateTime.Now.Year, s.MonthTo, s.DayTo);

                for (var i = dateFrom; i <= dateTo;)
                {
                    if (i >= holidayStart && i <= holidayEnd)
                    {
                        ModelState.AddError(m => model.DayFrom, "الرحاء التأكد من التاريخ لتداخل هده العطلة مع عطلة أخرى");
                        return false;
                    }
                    i = i.AddDays(1);
                }
            }

            var holiday = Holiday.New(model.Name, model.DayFrom, model.DayTo, model.MonthFrom, model.MonthTo);
            UnitOfWork.Holidays.Add(holiday);

            UnitOfWork.Complete(n => n.Holiday_Create, "تم اضافة الى العطل");

            var From = new DateTime(DateTime.Now.Year, model.MonthFrom, model.DayFrom);
            var To = new DateTime(DateTime.Now.Year, model.MonthTo, model.DayTo);

            var EmployeeInVacations = UnitOfWork.Vacations.GetHolidayEmployeesBy(From, To);
           
            foreach (var vac in EmployeeInVacations)
            {
                var CountBalance = UnitOfWork.Holidays.HolidayCountWithOutWeeklyHoliday2(vac .DateFrom , vac .DateTo );
                var Vacationbalance = vac.Employee .VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();
                var VacationbalanceYear = vac.Employee.VacationBalanceDetails.VacationYearBalance;
                
             if ( vac.VacationType.VacationEssential==VacationEssential.Year)
                {
                    vac.Employee.VacationBalanceDetails?.Modify()
                   .VacationYearBalance(vac.Employee.VacationBalanceDetails.VacationYearBalance + CountBalance);
                }
             else
                { 
                Vacationbalance = Vacationbalance.Select(l => new VacationTypeListItem()
                {
                    Name = l.Name,
                    VacationTypeId = l.VacationTypeId,
                    VacationEssential = l.VacationEssential,
                    Days = (l.VacationTypeId == vac.VacationTypeId) ? (Vacationbalance.Where(f => f.VacationTypeId == vac.VacationTypeId).Select(m => m.Days).Single() + CountBalance) : l.Days,

                }).ToList();

                vac.Employee.VacationBalanceDetails?.Modify()
             .BalanceDetails(Vacationbalance.ToSerializedObject());
                }

            }
            UnitOfWork.Complete(n => n.Holiday_Create, "تم اضافة الى العطل");

            return SuccessCreate();
        }

        public bool Edit(HolidayModel model)
        {
            if (model.HolidayId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Holiday_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var holiday = UnitOfWork.Holidays.Find(model.HolidayId);

            if (holiday == null)
                return Fail(RequestState.NotFound);

           var holidays = UnitOfWork.Holidays.HolidaysIsExisted(model.DayFrom, model.DayTo).Where(h=>h.HolidayId != holiday.HolidayId );
            var dateFrom = new DateTime(DateTime.Now.Year, model.MonthFrom, model.DayFrom);
            var dateTo = new DateTime(DateTime.Now.Year, model.MonthTo, model.DayTo);
            foreach (var s in holidays)
            {
                var holidayStart = new DateTime(DateTime.Now.Year, s.MonthFrom, s.DayFrom);
                var holidayEnd = new DateTime(DateTime.Now.Year, s.MonthTo, s.DayTo);

                for (var i = dateFrom; i <= dateTo;)
                {
                    if (i >= holidayStart && i <= holidayEnd)
                    {
                        ModelState.AddError(m => model.DayFrom, "الرحاء التأكد من التاريخ لتداخل هده العطلة مع عطلة أخرى");
                        return false;
                    }
                    i = i.AddDays(1);
                }
            }

            if (UnitOfWork.Holidays.NameIsExisted(model.Name, model.HolidayId))
                return NameExisted();
            holiday.Modify(model.Name, model.DayFrom, model.DayTo, model.MonthFrom, model.MonthTo);

            UnitOfWork.Complete(n => n.Holiday_Edit, "تم تعديل على العطل");

            return SuccessEdit();
        }

        public bool Delete(HolidayModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Holiday_Delete))
                return Fail(RequestState.NoPermission);

            if (model.HolidayId <= 0)
                return Fail(RequestState.BadRequest);

            var holiday = UnitOfWork.Holidays.Find(model.HolidayId);

            if (holiday == null)
                return Fail(RequestState.NotFound);

            

            var From = new DateTime(DateTime.Now.Year, holiday.MonthFrom, holiday.DayFrom);
            var To = new DateTime(DateTime.Now.Year, holiday.MonthTo, holiday.DayTo);

            var EmployeeInVacations = UnitOfWork.Vacations.GetHolidayEmployeesBy(From, To);

            foreach (var vac in EmployeeInVacations)
            {
                var CountBalance = UnitOfWork.Holidays.HolidayCountWithOutWeeklyHoliday2(vac.DateFrom, vac.DateTo);
                var Vacationbalance = vac.Employee.VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();
                var VacationbalanceYear = vac.Employee.VacationBalanceDetails.VacationYearBalance;

                if (vac.VacationType.VacationEssential == VacationEssential.Year)
                {
                    vac.Employee.VacationBalanceDetails?.Modify()
                   .VacationYearBalance(vac.Employee.VacationBalanceDetails.VacationYearBalance - CountBalance);
                }
                else
                {
                    Vacationbalance = Vacationbalance.Select(l => new VacationTypeListItem()
                    {
                        Name = l.Name,
                        VacationTypeId = l.VacationTypeId,
                        VacationEssential = l.VacationEssential,
                        Days = (l.VacationTypeId == vac.VacationTypeId) ? (Vacationbalance.Where(f => f.VacationTypeId == vac.VacationTypeId).Select(m => m.Days).Single() - CountBalance) : l.Days,

                    }).ToList();

                    vac.Employee.VacationBalanceDetails?.Modify()
                 .BalanceDetails(Vacationbalance.ToSerializedObject());
                }
            }

            UnitOfWork.Holidays.Remove(holiday);

            if (!UnitOfWork.TryComplete(n => n.Holiday_Delete, "تم حذف من العطل"))
                return Fail(UnitOfWork.Message);
            return SuccessDelete();
        }
    }
}