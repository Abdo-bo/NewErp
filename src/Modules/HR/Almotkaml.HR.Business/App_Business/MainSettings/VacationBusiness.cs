using Almotkaml.Extensions;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Models;
using System.Linq;
using Almotkaml.HR.Abstraction;
using System;
using Almotkaml.HR.Domain;
using System.Collections.Generic;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class VacationBusiness : Business, IVacationBusiness
    {
        public VacationBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Vacation && permission;

        public VacationModel Prepare()
        {
            if (!HavePermission())
                return Null<VacationModel>(RequestState.NoPermission);
            var settings = UnitOfWork.Settings.Load();
            var model = new VacationModel()
            {

                //VacationGrid = UnitOfWork.Vacations.GetVacationByEmployeeId(0).ToGrid(),
                CanCreate = ApplicationUser.Permissions.Vacation_Create,
                CanEdit = ApplicationUser.Permissions.Vacation_Edit,
                CanDelete = ApplicationUser.Permissions.Vacation_Delete,
                CanVacationBalance = ApplicationUser.Permissions.Vacation_BalancYear,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                VacationTypeList = UnitOfWork.VacationTypes.GetAll().ToList()
            };

            if (!settings.VacationIncludesHolidays)
                model.VacationGrid = UnitOfWork.Vacations.GetVacationByEmployeeId(0).ToGrid();
            else
                model.VacationGrid = UnitOfWork.Vacations.GetVacationByEmployeeId(0).ToGrid2();
            //*********************************
            var vacationBalanceYear = UnitOfWork.Employees.GetAll().ToList().OrderBy(e => e.EmployeeId)
                .FirstOrDefault()?.VacationBalanceDetails ?.YearOfBalance ;
            model.VacationBalanceYear = vacationBalanceYear ?? 0;
            //*********************************
            return model;
        }

        public void Refresh(VacationModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

            var settings = UnitOfWork.Settings.Load();

            var vacationType = model.VacationTypeId > 0 ? UnitOfWork.VacationTypes.GetAll().Where(v => v.VacationTypeId == model.VacationTypeId) : UnitOfWork.VacationTypes.GetAll();
            var vacationEssential = model.VacationTypeId > 0 ? UnitOfWork.VacationTypes.Find(model.VacationTypeId).VacationEssential
                : VacationEssential.UnKounw;
            model.VacationEssential = vacationEssential;
            model.VacationTypeName = model.VacationTypeId > 0 ? UnitOfWork.VacationTypes.Find(model.VacationTypeId).Name : "";

            if (employee == null)
                return;

            model.EmployeeName = employee.GetFullName();
            if (!settings.VacationIncludesHolidays)
                model.VacationGrid = UnitOfWork.Vacations.GetVacationByEmployeeId(model.EmployeeId).ToGrid();
            else
                model.VacationGrid = UnitOfWork.Vacations.GetVacationByEmployeeId(model.EmployeeId).ToGrid2();

            model.CenterName = employee.JobInfo?.Center?.Name;
            model.DepartmentName = employee.JobInfo?.Department?.Name;
            model.DivisionName = employee.JobInfo?.Division?.Name;
            model.UnitName = employee.JobInfo?.Unit?.Name;


            if (employee?.VacationBalanceDetails?.BalanceDetails == null)
            { 
                ModelState.AddError(m => model.EmployeeId, "لايوحد بيانات رصيد إجازات لهدا الموظف الرجاء إدخال الرصيد السابق ");
                return ;
            }
            //split json
            var Vacationbalance = employee.VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();
            //عملية جلب رصيد افجازات
            if(model.VacationTypeId !=0 )
            { 
            if (model.VacationEssential == VacationEssential.Year)
            {
                model.Balance = employee.VacationBalanceDetails.VacationYearBalance;
            }
            else
            {
                model.Balance = Vacationbalance.Where(b => model.VacationTypeId == b.VacationTypeId).Select(m => m.Days).Single();
            }
            }

         
            switch (model.VacationEssential)
            {
                ///احتساب الإجازة السنوية

                case VacationEssential.Year:
                    if (settings.VacationIncludesHolidays)
                    {
                        if (model.DateFrom != null && model.DateTo != null && model.DateFrom.ToDateTime() <= model.DateTo.ToDateTime())
                        {
                            var holidayCount = UnitOfWork.Holidays.HolidayCount(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), Settings);
                            var count = GetVacationDays(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), holidayCount, Settings);

                            var DaysVc = ((model.DateTo.ToDateTime() - model.DateFrom.ToDateTime()).TotalDays) - count;
                            model.Days = Convert.ToInt32(DaysVc);
                        }
                    }
                    break;

                ///إجازة مرضية
                case VacationEssential.Sick:

                    if (model.DateFrom != null && model.DateTo != null && model.DateFrom.ToDateTime() <= model.DateTo.ToDateTime())
                    {
                        var holidayCount = UnitOfWork.Holidays.HolidayCountWithOutWeeklyHoliday(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                        var DaysVc = ((model.DateTo.ToDateTime() - model.DateFrom.ToDateTime()).TotalDays);
                        model.Days = Convert.ToInt32(DaysVc)- holidayCount;
                    }
                    var deductionDays = Vacationbalance.Where(b => b.VacationTypeId == model.VacationTypeId).Select(m => m.Days).Single() -model.Days;
                    if(deductionDays <0)
                    { 
                    model .DeductionDays  = Math.Abs(deductionDays);
                    }
                    else
                    {
                        model.DeductionDays = 0;
                    }
                    break;
                ///إصابة عمل
                case VacationEssential.Sickleave:

                    if (model.DateFrom != null && model.DateTo != null && model.DateFrom.ToDateTime() <= model.DateTo.ToDateTime())
                    {
                        var holidayCount = UnitOfWork.Holidays.HolidayCountWithOutWeeklyHoliday(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                        var DaysVc = ((model.DateTo.ToDateTime() - model.DateFrom.ToDateTime()).TotalDays);
                        model.Days = Convert.ToInt32(DaysVc) - holidayCount;
                    }
                    var deductionDays1 = Vacationbalance.Where(b => b.VacationTypeId == model.VacationTypeId).Select(m => m.Days).Single() - model.Days;
                    if (deductionDays1 < 0)
                    {
                        model.DeductionDays = Math.Abs(deductionDays1);
                    }
                    else
                    {
                        model.DeductionDays = 0;
                    }
                    break;
                ///إجازة بدون مرتب
                case VacationEssential.WithoutPay:

                    if (model.DateFrom != null && model.DateTo != null && model.DateFrom.ToDateTime() <= model.DateTo.ToDateTime())
                    {
                        var holidayCount = UnitOfWork.Holidays.HolidayCountWithOutWeeklyHoliday(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                        var DaysVc = ((model.DateTo.ToDateTime() - model.DateFrom.ToDateTime()).TotalDays);
                        model.Days = Convert.ToInt32(DaysVc) - holidayCount;
                    }
                    var a = CountDaysFrom(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model);
                    model.WithoutPayMonths = CountDaysFrom(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model).ToSerializedObject();
                    break;

                default:

                    if (model.DateFrom != null && model.DateTo != null && model.DateFrom.ToDateTime() <= model.DateTo.ToDateTime())
                    {
                        var holidayCount = UnitOfWork.Holidays.HolidayCountWithOutWeeklyHoliday(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                        var DaysVc = ((model.DateTo.ToDateTime() - model.DateFrom.ToDateTime()).TotalDays);
                        model.Days = Convert.ToInt32(DaysVc) - holidayCount;
                    }

                    break;
                    //throw new ArgumentOutOfRangeException(nameof(model.VacationEssential));
            }
        }

        public void Refresh2(VacationModel model)
        {
            var settings = UnitOfWork.Settings.Load();

            //model.DateTo = model.DateFrom2.AddDays(model.Days-1);
            //model.DateTo2 = (model.DateTo.Date);
           
            //var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);
            //if (model.DateTo!=null)
            //{
            //    var holidayCount = UnitOfWork.Holidays.HolidayCount(model.DateFrom.ToDateTime(),
            //            model.DateTo , Settings);

            //   //var count = employee.GetVacationDays2(model.DateFrom.ToDateTime(), model.DateTo, holidayCount,model.VacationTypeId);
            //    var count = GetVacationDays(model.DateFrom.ToDateTime(), model.DateTo, holidayCount, model.VacationTypeId,Settings);


            //    count = count + holidayCount;

            //    var vac = UnitOfWork.VacationTypes.Find(model.VacationTypeId).VacationEssential;//model.VacationEssential;

            //    if (settings.VacationIncludesHolidays || vac == VacationEssential.WithoutPay)
            //        model.DateTo3 = model.DateTo2.ToString("yyyy-MM-dd");
            //    else if (settings.VacationIncludesHolidays || vac != VacationEssential.Year)
            //        model.DateTo3 = model.DateTo2.ToString("yyyy-MM-dd");
            //    else
            //        model.DateTo3 = model.DateTo2.AddDays(count).ToString("yyyy-MM-dd");

            //    model.DateTo = model.DateTo3.ToDateTime();
            //}
        }

        public int GetVacationDays(DateTime dateFrom, DateTime dateTo, int holidayCount, ISettings settings)
        {
            var HdateFrom = dateFrom;
            var HdateTo = dateTo;
            var DaysHoliday = 0;
            var DaysVacation = 0;
            for (var i = dateFrom; i <= dateTo;)
            {
                switch (dateFrom.DayOfWeek)
                {
                    case DayOfWeek.Friday:
                        if (!settings.Friday)
                            DaysVacation += 1;
                        i = i.AddDays(1);
                        break;
                    case DayOfWeek.Monday:
                        if (!settings.Monday)
                            DaysVacation += 1;
                        i = i.AddDays(1);
                        break;

                    case DayOfWeek.Saturday:
                        if (!settings.Saturday)
                            DaysVacation += 1;
                        i = i.AddDays(1);
                        break;

                    case DayOfWeek.Sunday:
                        if (!settings.Sunday)
                            DaysVacation += 1;
                        i = i.AddDays(1);
                        break;

                    case DayOfWeek.Thursday:
                        if (!settings.Thursday)
                            DaysVacation += 1;
                        i = i.AddDays(1);
                        break;

                    case DayOfWeek.Tuesday:
                        if (!settings.Tuesday)
                            DaysVacation += 1;
                        i = i.AddDays(1);
                        break;

                    case DayOfWeek.Wednesday:
                        if (!settings.Wednesday)
                            DaysVacation += 1;
                        i = i.AddDays(1);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(dateFrom));
                }
                // التأكد من التاريخ(اخر يوم من الشهر)
                if (dateFrom.Day < DateTime.DaysInMonth(dateFrom.Year, dateFrom.Month))
                    dateFrom = dateFrom.AddDays(1);
                else if (dateFrom.Day == DateTime.DaysInMonth(dateFrom.Year, dateFrom.Month))
                    dateFrom = dateFrom.AddDays(1);
                else
                    break;
            }

            DaysHoliday = ((int)(HdateTo-HdateFrom).TotalDays +1) - DaysVacation;
            return DaysHoliday+ holidayCount;
        }

        internal static int CountDays(DateTime start, DateTime end)
        {
            var ts = end - start; // Total duration
            var count = (int)(ts.TotalDays / 7); // Number of whole weeks
            var remainder = (int)(ts.TotalDays % 7); // Number of remaining days
 
            return remainder;
        }

        public bool Select(VacationModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Vacation_Edit))
                return Fail(RequestState.NoPermission);
            if (model.VacationId <= 0)
                return Fail(RequestState.BadRequest);

            var vacation = UnitOfWork.Vacations.Find(model.VacationId);
            var settings = UnitOfWork.Settings.Load();
            if (vacation == null)
                return Fail(RequestState.NotFound);
            var vacationType = UnitOfWork.VacationTypes.Find(vacation.VacationTypeId);

            var Vacationbalance = vacation.Employee .VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();

            model.VacationId = (int)vacation.VacationId;
            model.EmployeeId = vacation.EmployeeId;
            model.DateFrom = vacation.DateFrom.FormatToString();
            model.VacationTypeId = vacation.VacationTypeId;
            model.DateTo = vacation.DateTo.FormatToString();
            model.Balance = vacation.VacationType?.VacationEssential==VacationEssential.Year ? vacation.Employee?.VacationBalanceDetails ?.VacationYearBalance ?? 0
                : Vacationbalance.Where(b => model.VacationTypeId == b.VacationTypeId).Select(m => m.Days).Single();
            model.CenterName = vacation.Employee?.JobInfo?.Center?.Name;
            model.DepartmentName = vacation.Employee?.JobInfo?.Department?.Name;
            model.DivisionName = vacation.Employee?.JobInfo?.Division?.Name;
            model.UnitName = vacation.Employee?.JobInfo?.Unit?.Name;
            model.DecisionDate = vacation.DecisionDate.FormatToString ();
            model.DecisionNumber = vacation.DecisionNumber;
            model.Place = vacation.Place;
            model.DeductionMonth  = vacation.DeductionMonth;
            model.DeductionYear = vacation.DeductionYear;
            model.Note = vacation.Note;
            model.Days = vacation.CountDays??0;
            model.DeductionDays = vacation?.DeductionDays ?? 0;

            return true;
        }

        public bool Create(VacationModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Vacation_Create))
                return Fail(RequestState.NoPermission);

            //if (!ModelState.IsValid(model))
            //    return false;

            var vacation = UnitOfWork.Vacations.GetVacationWithEmployee(model.EmployeeId, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                 
            if (vacation)
            {
                ModelState.AddError(m => model.EmployeeId, "لقد قام هدا الموظف بأحد اجازة في نفس هده الفترة");
                return false;
            }

            var employee = UnitOfWork.Employees.Find(model.EmployeeId);

     
            if (employee == null)
                return false;

            if ((model.Balance < model.Days && model.VacationEssential != VacationEssential.Sick )
             && (model.Balance < model.Days && model.VacationEssential != VacationEssential.Sickleave )
             && (model.Balance < model.Days && model.VacationEssential != VacationEssential.WithoutPay))
            { 
                ModelState.AddError(m => model.EmployeeId, "لقد تجاوز عدد ايام الإجازة المظلوبة رصيد الإجازة لديك ");
            return false;
            }
            if (model.DecisionDate.ToDateTime() > model .DateFrom.ToDateTime())
            { 
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من تاريخ القرار ");
            return false;
            }
            if ( model.DateFrom.ToDateTime().Year < DateTime .Now .Year )
            { 
                ModelState.AddError(m => model.EmployeeId, "لايمكن إعطاء إجازة في السنة السابقة");
            return false;
            }
            if (model.DateTo.ToDateTime() < model.DateFrom.ToDateTime())
            { 
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من تاريخ العودة  ");
            return false;
            }
            if (employee.Gender == Gender.Male && ( model.VacationEssential == VacationEssential.maternityleave 
                || model.VacationEssential == VacationEssential.MaternityleaveChild|| model.VacationEssential == VacationEssential.MaternityleaveTwins))
            { 
                ModelState.AddError(m => model.EmployeeId, "لايمكن إعطاء نوع الإجازة لهدا الموظف ");
            return false;
            }
            if (employee.Gender == Gender.Female   && model.VacationEssential == VacationEssential.PaternityLeave)
            { 
                ModelState.AddError(m => model.EmployeeId, "لايمكن إعطاء نوع الإجازة لهدا الموظف ");
            return false;
            }
            if (model.DeductionMonth > 0 && model.DeductionYear> 0 &&(model.VacationEssential == VacationEssential.Sick || model.VacationEssential == VacationEssential.Sickleave || model.VacationEssential == VacationEssential.WithoutPay))
            {

            var MonthSalaryNotFound = UnitOfWork.Vacations.CheckDeductionDate(model.DeductionMonth, model.DeductionYear, Settings);
            if (MonthSalaryNotFound)
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد هدا الشهر غير موجود في المرتبات ");
                return false;
            }
            // التأكد من عدم تسجيل الغياب في  الشهر المغلق
            var MonthSalaryClosed = UnitOfWork.Vacations .CheckDeductionVacation(model.DeductionMonth, model.DeductionYear, Settings);
            if (MonthSalaryClosed)
            {
                ModelState.AddError(m => model.EmployeeId, "هدا الشهر مقفل لايمكنك الاستقطاع منه");
                return false;
            }

            }
            var Vacationbalance = employee.VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();
           

            var vacation1 = Vacation.New(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.VacationTypeId, model.Place
                , model.DecisionNumber, model.DecisionDate.ToDateTime(), 0, model.Note, model.Days      
                , model.DeductionMonth, model.DeductionYear, model .EmployeeId, model.DeductionDays, model.WithoutPayMonths);
                    
                 UnitOfWork.Vacations.Add(vacation1);
            if (model.VacationEssential == VacationEssential.Year)
            {
                employee.VacationBalanceDetails?.Modify()
             .VacationYearBalance(employee.VacationBalanceDetails.VacationYearBalance - model.Days);
            }
            else
            {
                Vacationbalance = Vacationbalance.Select(l => new VacationTypeListItem()
                {
                    Name = l.Name,
                    VacationTypeId = l.VacationTypeId,
                    VacationEssential = l.VacationEssential,
                    Days = l.VacationTypeId == model.VacationTypeId ? (Vacationbalance.Where(b => b.VacationTypeId == model.VacationTypeId).Select(m => m.Days).Single()) - model.Days + model .DeductionDays  :l.Days ,

                }).ToList();
                
                employee.VacationBalanceDetails?.Modify()
             .BalanceDetails(Vacationbalance.ToSerializedObject());
            
            }
          

            UnitOfWork.Complete(n => n.Vacation_Create, "تم اضافة إجازه");

            Clear(model);
            return SuccessCreate();
        }

        public bool Edit(VacationModel model)
        {
            if (model.VacationId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Vacation_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var vacationOld = UnitOfWork.Vacations
                 .GetVacationWithEmployee(model.EmployeeId, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()
                   , model.VacationId);

            if (vacationOld)
            {
                ModelState.AddError(m => model.EmployeeId, "the Employee take the vacation in this date ...");
            }

            var vacation = UnitOfWork.Vacations.Find(model.VacationId);

            if (vacation == null)
                return Fail(RequestState.NotFound);
            var employee = UnitOfWork.Employees.Find(vacation.EmployeeId);


            var Vacationbalance = employee.VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();

            if (model.VacationEssential == VacationEssential.Year)
            {
                employee.VacationBalanceDetails?.Modify()
             .VacationYearBalance(employee.VacationBalanceDetails.VacationYearBalance + (int)(vacation.CountDays) );
            }
            else
            {
                Vacationbalance = Vacationbalance.Select(l => new VacationTypeListItem()
                {
                    Name = l.Name,
                    VacationTypeId = l.VacationTypeId,
                    VacationEssential = l.VacationEssential,
                    Days = l.VacationTypeId == model.VacationTypeId ? (Vacationbalance.Where(b => b.VacationTypeId == model.VacationTypeId).Select(m => m.Days).Single()) + (int)(vacation.CountDays)- (int)(vacation.DeductionDays) : l.Days,

                }).ToList();

                employee.VacationBalanceDetails?.Modify()
             .BalanceDetails(Vacationbalance.ToSerializedObject());

            }

            if (model.Balance < model.Days && (model.VacationEssential != VacationEssential.Sick
                || model.VacationEssential != VacationEssential.Sickleave || model.VacationEssential != VacationEssential.WithoutPay))
                ModelState.AddError(m => model.EmployeeId, "لقد تجاوز عدد ايام الإجازة المظلوبة رصيد الإجازة لديك ");

            if (model.DecisionDate.ToDateTime() > model.DateFrom.ToDateTime())
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من تاريخ القرار ");

            if (model.DateFrom.ToDateTime().Year < DateTime.Now.Year)
                ModelState.AddError(m => model.EmployeeId, "لايمكن إعطاء إجازة في السنة السابقة");

            if (model.DateTo.ToDateTime() < model.DateFrom.ToDateTime())
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من تاريخ العودة  ");

            if (employee.Gender == Gender.Male && (model.VacationEssential == VacationEssential.maternityleave
                || model.VacationEssential == VacationEssential.MaternityleaveChild || model.VacationEssential == VacationEssential.MaternityleaveTwins))
                ModelState.AddError(m => model.EmployeeId, "لايمكن إعطاء نوع الإجازة لهدا الموظف ");

            if (employee.Gender == Gender.Female && model.VacationEssential == VacationEssential.PaternityLeave)
                ModelState.AddError(m => model.EmployeeId, "لايمكن إعطاء نوع الإجازة لهدا الموظف ");
            if (model.DeductionMonth > 0 && model.DeductionYear > 0 && (model.VacationEssential == VacationEssential.Sick || model.VacationEssential == VacationEssential.Sickleave || model.VacationEssential == VacationEssential.WithoutPay))
            {

                var MonthSalaryNotFound = UnitOfWork.Vacations.CheckDeductionDate(model.DeductionMonth, model.DeductionYear, Settings);
                if (MonthSalaryNotFound)
                {
                    ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد هدا الشهر غير موجود في المرتبات ");
                    return false;
                }
                // التأكد من عدم تسجيل الغياب في  الشهر المغلق
                var MonthSalaryClosed = UnitOfWork.Vacations.CheckDeductionVacation(model.DeductionMonth, model.DeductionYear, Settings);
                if (MonthSalaryClosed)
                {
                    ModelState.AddError(m => model.EmployeeId, "هدا الشهر مقفل لايمكنك الاستقطاع منه");
                    return false;
                }

            }

            vacation.Modify(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.VacationTypeId, model.Place
                , model.DecisionNumber, model.DecisionDate.ToDateTime(), 0, model.Note, model.Days
                , model.DeductionMonth, model.DeductionYear, model.DeductionDays, model.WithoutPayMonths);

            var Vacationbalance1 = employee.VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();

            if (model.VacationEssential == VacationEssential.Year)
            {
                employee.VacationBalanceDetails?.Modify()
             .VacationYearBalance(employee.VacationBalanceDetails.VacationYearBalance - model.Days);
            }
            else
            {
                Vacationbalance1 = Vacationbalance1.Select(l => new VacationTypeListItem()
                {
                    Name = l.Name,
                    VacationTypeId = l.VacationTypeId,
                    VacationEssential = l.VacationEssential,
                    Days = l.VacationTypeId == model.VacationTypeId ? (Vacationbalance1.Where(b => b.VacationTypeId == model.VacationTypeId).Select(m => m.Days).Single()) - model.Days + model.DeductionDays : l.Days,

                }).ToList();

                employee.VacationBalanceDetails?.Modify()
             .BalanceDetails(Vacationbalance1.ToSerializedObject());

            }


            UnitOfWork.Complete(n => n.Vacation_Edit, "تم تعديل اجازه");

            Clear(model);
            return SuccessEdit();
        }

        public bool Delete(VacationModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Vacation_Delete))
                return Fail(RequestState.NoPermission);

            if (model.VacationId <= 0)
                return Fail(RequestState.BadRequest);

            var vacation = UnitOfWork.Vacations.Find(model.VacationId);

            if (vacation == null)
                return Fail(RequestState.NotFound);

            var employee = UnitOfWork.Employees.Find(model.EmployeeId);

            if (employee == null)
                return false;

            //var holidayCount = UnitOfWork.Holidays.HolidayCount(vacation.DateFrom, vacation.DateTo,Settings);

            //employee.Vacation(vacation, holidayCount);

            var Vacationbalance2 = employee.VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();

            if (model.VacationEssential == VacationEssential.Year)
            {
                employee.VacationBalanceDetails?.Modify()
             .VacationYearBalance(employee.VacationBalanceDetails.VacationYearBalance + (int)(vacation.CountDays));
            }
            else
            {
                Vacationbalance2 = Vacationbalance2.Select(l => new VacationTypeListItem()
                {
                    Name = l.Name,
                    VacationTypeId = l.VacationTypeId,
                    VacationEssential = l.VacationEssential,
                    Days = l.VacationTypeId == model.VacationTypeId ? (Vacationbalance2.Where(b => b.VacationTypeId == model.VacationTypeId).Select(m => m.Days).Single()) + (int)(vacation.CountDays) : l.Days,

                }).ToList();

                employee.VacationBalanceDetails?.Modify()
             .BalanceDetails(Vacationbalance2.ToSerializedObject());

            }
            UnitOfWork.Vacations.Remove(vacation);

            if (!UnitOfWork.TryComplete(n => n.Vacation_Delete, "تم حذف اجازة"))
                return Fail(UnitOfWork.Message);

            Clear(model); 
            return SuccessDelete();
        }

        public bool VacationBalancYear(VacationModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Vacation_BalancYear))
                return Fail(RequestState.NoPermission);

            var employees = UnitOfWork.Employees.GetAll().ToList().Where( s=>s.VacationBalanceDetails != null ).OrderBy(e => e.EmployeeId);

            if (employees == null)
                return false;

            if (model.BalanceYear > DateTime.Now.Year)
                return NotCompleteOfDate();

            if (employees.FirstOrDefault().VacationBalanceDetails.YearOfBalance + 1 != model .BalanceYear )
                return MoreThanDateDate();

            var vacationTypeList = UnitOfWork.VacationTypes.GetAll().ToListDetails(); //new List<VacationTypeListItem>();
            var vacationBalanceDetails = vacationTypeList.ToSerializedObject();

            // تم ادخال الرصيد لهذه السنة

            foreach (var employee in employees)
            {
                var balanc = 0;
                balanc = UnitOfWork.Employees.VacationBalanc(employee.EmployeeId);
                employee.VacationBalanceDetails?.Modify()
                    .VacationYearBalance (employee .VacationBalanceDetails .VacationYearBalance + balanc )
                    .BalanceDetails(vacationBalanceDetails)
                    .YearOfBalance (model .BalanceYear );
            }

            UnitOfWork.Complete(n => n.Vacation_BalancYear,"تم اضافة رصيد اجازات");
            return SuccessCreate();
        }

        public bool VacationReport(VacationModel model, int id)
        {

            //if (!ModelState.IsValid(model))
            //    return false;

            var GetList = UnitOfWork.Vacations.GetByVectionID(id );
            var Nextlist = UnitOfWork.Vacations.GetVacationByEmployeeId(GetList.FirstOrDefault().EmployeeId).ToGrid();
            var _countNext = Nextlist.Where(v => v.VacationId >= id).Sum(v => v.Days);

            if (GetList == null)
                return false;


            DateTime dateForm = Convert.ToDateTime(model.DateFrom);
            DateTime dateTo = Convert.ToDateTime(model.DateTo);
            //    var count = UnitOfWork.Absences.GetAbsenceByEmployeeId();

            var grid = new HashSet<VacationReport>();

            foreach (var insert in GetList)
            {
                var row = new VacationReport()
                {

                    // JobNumber = insert.Employee?.JobInfo?.JobNumber.ToString(),
                    EmployeeName = insert.Employee.GetFullName(),
                    JopTitle = insert?.Employee?.JobInfo?.Job?.Name,
                    DateFrom = insert.DateFrom,
                    DateTo = insert.DateTo,
                    Degree = insert.Employee.JobInfo.DegreeNow ?? 0,
                    VacationBalance = (insert.Employee.JobInfo.VacationBalance ?? 0) + _countNext,
                    CenterName = insert?.Employee?.JobInfo?.Center?.Name ??"",
                    DepartmentName  = insert?.Employee?.JobInfo?.Department?.Name ?? "",
                    //Days = insert.GetDays(insert.DateFrom, insert.DateTo),
                    VacationEssential = insert.VacationType?.Name,
                    //DaysCount = new Maths.NumberToWord(insert.GetDays(insert.DateFrom, insert.DateTo)).ConvertToArabic()
                    // LeaveRemaining = insert.CountLeaveRemaining(insert.Employee.JobInfo.VacationBalance ?? 0,),
                };

                grid.Add(row);
            }

            model.VacationReport = grid;

            return true;
        }

        private void Clear(VacationModel model)
        {
            model.VacationId = 0;
            model.DecisionDate = "";
            model.DecisionNumber = "";
            model.Place = false;
            model.DateFrom = "";
            model.DateTo = "";
            model.Days = 0;
            model.VacationTypeId = 0;
            model.EmployeeName = "";
            model.EmployeeId = 0 ;
            model.Note = "";
            model.DeductionMonth = 0;
            model.DeductionYear = 0;
            model.CenterName = "";
            model.DepartmentName = "";
            model.DivisionName = "";
            model.UnitName = "";
            model.Balance = 0;
        }

        public List <SalaryMonthsListItem> CountDaysFrom(DateTime dateFrom, DateTime dateTo, VacationModel model)
        {

            var FromDate = dateFrom;
            var ToDate = dateTo;
            //var ToDate =new DateTime (dateFrom.Year , dateFrom.Month  , DateTime.DaysInMonth(FromDate.Year, FromDate.Month));

            int DaysCount =( ToDate - FromDate).Days ;

            //var Months = new SalaryMonthsListItem() ;

            ////var Vacationbalance = employee.VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<SalaryMonthsListItem>>();
            //Months.AddRange(
            //        vacationTypeList.Select(
            //            v => new SalaryMonthsListItem()
            //            {
            //                Month  = v.VacationTypeId,
            //                Year  = v.Days,
            //                CountDays  = v.Name,

            //            })
            //         );
            List<DateTime> allDates = new List<DateTime>();
            var allDateList = new List<SalaryMonthsListItem>();
            
            for (DateTime date = dateFrom; date <= dateTo; date = date.AddDays(1))
                allDates.Add(date);
            foreach (var d in allDates.GroupBy(d => d.Month))
            {
                var row = new SalaryMonthsListItem()
                {
                    CountDays = DateTime.DaysInMonth(d.FirstOrDefault().Year, d.FirstOrDefault().Month) - d.Count(),
                    Month = d.FirstOrDefault().Month,
                    Year = d.FirstOrDefault().Year,
                };
                allDateList.Add(row);
             }
    
            return allDateList.ToList();

            //return DaysCount +1;
        }
    }
}