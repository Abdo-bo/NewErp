

using System;

namespace Almotkaml.HR.Domain
{
    public class Vacation
    {
     
        internal Vacation()
        {

        }
        public long VacationId { get; private set; }
        public int EmployeeId { get; internal set; }
        public Employee Employee { get; internal set; }
        public DateTime DateFrom { get; internal set; }
        public DateTime DateTo { get; internal set; }
        public int VacationTypeId { get; internal set; }
        public VacationType VacationType { get; internal set; }
        public string DecisionNumber { get; internal set; }
        public string Note { get; internal set; }
        public int DeductionMonth { get; internal set; }
        public int DeductionYear { get; internal set; }
        public int? CountDays { get; internal set; }
        public DateTime? DecisionDate { get; internal set; }
        public bool Place { get; internal set; }
        public int DeductionDays { get; internal set; }
        public string WithoutPayMonths { get; internal set; }

        public void Modify(DateTime dateFrom, DateTime dateTo, int vacationTypeId, bool place, string decisionNumber, DateTime decisionDate
            , int holidayCount, string note, int countdaysvacation, int deductionMonth, int deductionYear,int deductionDays,
            string withoutPayMonths)
        {
            Check.MoreThanZero(vacationTypeId, nameof(vacationTypeId));
            if (dateTo < dateFrom)
                throw new Exception("date from less than date to ...");

            Note = note;
            DateFrom = dateFrom;
            DateTo = dateTo;
             VacationTypeId = vacationTypeId;
            //EmployeeId = employeeid;
            DecisionNumber = decisionNumber;
            DecisionDate = decisionDate;
            Place = place;
            DeductionMonth = deductionMonth;
            DeductionYear = deductionYear;
            CountDays = countdaysvacation;
            DeductionDays = deductionDays;
            WithoutPayMonths = withoutPayMonths;
        }

        public void Modify(DateTime dateFrom, DateTime dateTo, VacationType vacationType, bool place
            , string decisionNumber, DateTime decisionDate, int holidayCount, int deductionMonth, int deductionYear)
        {
            Check.NotNull(vacationType, nameof(vacationType));
            if (dateFrom < dateTo)
                throw new Exception("date from less than date to ...");
            /////////////
            var friday = DayOfWeek.Friday;////////////////////
            var saturday = DayOfWeek.Saturday;////////////////////

            var countFriday = Domain.JobInfo.CountDays(friday, dateFrom, dateTo);
            var countSaturday = Domain.JobInfo.CountDays(saturday, dateFrom, dateTo);

            var countFridayOld = Domain.JobInfo.CountDays(friday, DateFrom, DateTo);
            var countSaturdayOld = Domain.JobInfo.CountDays(saturday, DateFrom, DateTo);

            var countHoliday = countFriday + countSaturday;

            var countHolidayOld = countFridayOld + countSaturdayOld;

            var dayOld = (int)(DateTo - DateFrom).TotalDays;

            var days = (int)(dateTo - dateFrom).TotalDays;

            if (VacationType.VacationEssential == VacationEssential.Year)
            {
                if (Employee.JobInfo.VacationBalance + dayOld - countHolidayOld < days)
                    throw new Exception("the days is more than Balance ...");

                Employee.JobInfo.VacationBalance -= days - countHoliday - holidayCount;
                Place = place;
            }
            //else
            //{
            //    days = days - VacationType.Days;

            //    if (days > 0)
            //        throw new Exception("the days is more than Vacation ...");
            //}
            if (VacationType.VacationEssential == VacationEssential.WithoutPay)
            {
                DecisionDate = decisionDate;
                DecisionNumber = decisionNumber;
                Place = place;
            }

            DateFrom = dateFrom;
            DateTo = dateTo;
            VacationTypeId = vacationType.VacationTypeId;
            VacationType = vacationType;
            DeductionMonth = deductionMonth;
            DeductionYear = deductionYear;
        }

        public static Vacation New(DateTime dateFrom, DateTime dateTo, int vacationTypeId, bool place, string decisionNumber, DateTime decisionDate
            , int holidayCount, string note, int countdaysvacation, int deductionMonth, int deductionYear
            ,int employeeid, int deductionDays,string withoutPayMonths)
                             
        {

            var vacation = new Vacation()
            {
                Note = note,
                DateFrom = dateFrom,
                DateTo = dateTo,
                VacationTypeId = vacationTypeId,
                EmployeeId = employeeid,
                DecisionNumber = decisionNumber,
                DecisionDate = decisionDate,
                Place = place,
                DeductionMonth = deductionMonth,
                DeductionYear = deductionYear,
                CountDays =countdaysvacation, 
                DeductionDays = deductionDays,
                WithoutPayMonths =withoutPayMonths 
            };


            return vacation;
        }

    }
}