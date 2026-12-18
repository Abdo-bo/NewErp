using Almotkaml.HR.Domain.JobInfoFactory;
using System;


namespace Almotkaml.HR.Domain
{
    public class JobInfo
    {

        protected internal JobInfo()
        {

        }

        internal JobInfo(Employee employee)
        {
            Employee = employee;
        }
        public SiutiontnType? Situons { get; internal set; }
        public int? SituionsNumber { get; internal set; }
        public Employee Employee { get; set; }
        public Adjective Adjective { get; internal set; }
        public string OldJobNumber { get; internal set; }
        public EmploymentValues EmploymentValues { get; internal set; }
        public DateTime? DirectlyDate { get; internal set; } // تاريخ المباشرة
        public int? Degree { get; internal set; } // درجة التوظيف
        public int? JobId { get; internal set; }
        public JobType JobType { get; internal set; }
        public Job Job { get; internal set; }
        public string DegreeNote { get; set; }
        public int? JobClassValu { get; internal set; }
        public JobClass JobClassV { get; set; }
        public int? ClassificationOnWorkId { get; set; }
        public ClassificationOnWork ClassificationOnWork { get; internal set; }
        public int? ClassificationOnSearchingId { get; internal set; }
        public ClassificationOnSearching ClassificationOnSearching { get; internal set; }
        public int JobNumber { get; internal set; } // الرقم الوظيفي 
        public int? JobNumberApproved { get; internal set; } // ر.و لدى الملاك الوظيفي
        public int? CurrentSituationId { get; internal set; }
        public CurrentSituation CurrentSituation { get; internal set; } // الوضع الحالي
        public int? UnitId { get; internal set; }
        public Unit Unit { get; internal set; }
        public int? DepartmentId { get; internal set; }
        public Department Department { get; internal set; }
        public int? CenterId { get; internal set; }
        public Center Center { get; internal set; }
        public int? DivisionId { get; internal set; }
        public Division Division { get; internal set; }
        public int? DegreeNow { get; internal set; }
        public DateTime? DateDegreeNow { get; internal set; } // تاريخ الدرجة
        public DateTime? DateMeritDegreeNow { get; internal set; } // تاريخ استحقاق الدرجة
        public int? Bouns { get; internal set; } // العلاوات
        public int? Bounshr { get; internal set; } // العلاوات
        public DateTime? DateBounshr { get; internal set; }
        public DateTime? DateBouns { get; internal set; } // تاريخ العلاوة
        public DateTime? DateMeritBouns { get; internal set; } // تاريخ استحقاق العلاوة
        public DateTime? DateBounsLast { get; internal set; } // تاريخ العلاوة
        public int? AdjectiveEmployeeId { get; internal set; }
        public int? PositionId { get; internal set; }
        public Position Position { get; internal set; }
        public AdjectiveEmployee AdjectiveEmployee { get; internal set; }
        public int? StaffingId { get; internal set; }
        public Staffing Staffing { get; internal set; } // الملاك الوظيفي
        public int? StaffingClassificationId { get; internal set; } // تصنيف الملاك الوظيفي
        public StaffingClassification StaffingClassification { get; internal set; } // تصنيف الملاك الوظيفي
        public int? VacationBalance { get; internal set; }//رصيد الاجازة السنوية
        public int? VacationBalanceYear { get; internal set; }//سنة الإجازة السنوية
        public SalayClassification? SalayClassification { get; internal set; }
        //public ClampDegree? ClampDegree { get; internal set; }
        public string Notes { get; internal set; }
        //public string GetJobNumber() => JobNumber.ToString();
      //  public int ExpDate => Int32.Parse((DateTime.Now.Year - (DirectlyDate.Value.Year)).ToString());
        public LeaderType? leaderType { get; set; }
        public Redirection Redirection { get; set; }
        public string RedirectionNote { get; set; }
        public string HealthStatus { get; set; }
        public string CurrentClassification { get; set; }
        public string PreviousJobPlace { get; internal set; } // مكان العمل السابق
        public int YearsOfPreviousJob { get; internal set; } // سنوات الخدمة سابقا
        public JobInfoModifier Modify()
        {
            return new JobInfoModifier(this);
        }

        public void Modify(int? vacationBalanceYear, int balanc)
        {
            VacationBalanceYear = vacationBalanceYear;
            VacationBalance = (VacationBalance ?? 0) + balanc;
        }
        public void SetVacation(DateTime dateFrom, DateTime dateTo, int vacationTypeId, bool place
                                    , string decisionNumber, DateTime decisionDate, int holidayCount, string note, int countdaysvacation, int deductionMonth, int deductionYear)
        {


            if (dateTo < dateFrom)
                throw new Exception("date from less than date to ...");

            var friday = DayOfWeek.Friday;////////////////////
            var saturday = DayOfWeek.Saturday;//////////////////////

            var countFriday = CountDays(friday, dateFrom, dateTo);
            var countSaturday = CountDays(saturday, dateFrom, dateTo);

            var countHoliday = countFriday + countSaturday;

            var day = dateTo - dateFrom;

            var days = (int)day.TotalDays + 1;

            if (vacationTypeId == 1)
            {
                if (VacationBalance < countdaysvacation)
                    throw new Exception("الايام اكبر من رصيد الاجازة ...");

                VacationBalance -= countdaysvacation;
            }


            var vacation = new Vacation()
            {
                Note = note,
                DateFrom = dateFrom,
                DateTo = dateTo,
                VacationTypeId = vacationTypeId,
                EmployeeId = Employee.EmployeeId,
                DecisionNumber = decisionNumber,
                DecisionDate = decisionDate,
                Place = place,
                DeductionMonth = deductionMonth,
                DeductionYear = deductionYear,
            };

            Employee.Vacations.Add(vacation);
        }
        public void SetVacation(DateTime dateFrom, DateTime dateTo, VacationEssential vacationEssential, int vacationTypeId, bool place
                                         , string decisionNumber, DateTime decisionDate
            , int holidayCount, string note, int countdaysvacation
           , int deductionMonth, int deductionYear, ISettings settings)
        {


            if (dateTo < dateFrom)
                throw new Exception("date from less than date to ...");



            if (vacationEssential == VacationEssential.Year)
            {
                if (VacationBalance < countdaysvacation)
                    throw new Exception("الايام اكبر من رصيد الاجازة ...");

                VacationBalance -= countdaysvacation;
            }

            var vacation = new Vacation()
            {
                Note = note,
                DateFrom = dateFrom,
                DateTo = dateTo,
                VacationTypeId = vacationTypeId,
                EmployeeId = Employee.EmployeeId,
                DecisionNumber = decisionNumber,
                DecisionDate = decisionDate,
                Place = place,
                DeductionMonth = deductionMonth,
                DeductionYear = deductionYear,
                CountDays = countdaysvacation,
            };

            Employee.Vacations.Add(vacation);
        }

        internal static int CountDays(DayOfWeek day, DateTime start, DateTime end)
        {
            var ts = end - start; // Total duration
            var count = (int)Math.Floor(ts.TotalDays / 7); // Number of whole weeks
            var remainder = (int)(ts.TotalDays % 7); // Number of remaining days
            var sinceLastDay = end.DayOfWeek - day; // Number of days since last [day]
            if (sinceLastDay < 0) sinceLastDay += 7; // Adjust for negative days since last [day]

            // If the days in excess of an even week are greater than or equal to the number days since the last [day], then count this one, too.
            if (remainder >= sinceLastDay) count++;

            return count;
        }




    }

}