using Almotkaml.HR.Domain.EmployeeFactory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Domain
{
    public class Employee
    {
        public static IFirstNameHolder New()
        {
            return new EmployeeBuilder();
        }

        protected internal Employee()
        {
            Passport = new Passport(this);
        }
        public string BookFamilySourceNumber { get; set; }
        public string NationaltyMother { get; set; }

        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string FatherName { get; set; }
        public string GrandfatherName { get; set; }
        public string LastName { get; set; }
        public string EnglishFirstName { get; set; }
        public string EnglishFatherName { get; set; }
        public string EnglishGrandfatherName { get; set; }
        public string EnglishLastName { get; set; }
        public string MotherName { get; set; }
        public Gender Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public string BirthPlace { get; set; }
        public string NationalNumber { get; set; }
        public Religion Religion { get; set; }
        public LibyanOrForeigner LibyanOrForeigner { get; set; }
        public int? NationalityId { get; set; }
        public Nationality Nationality { get; set; }
        public int? WifeNationalityId { get; set; }
        public Nationality WifeNationality { get; set; }
        public Place Place { get; set; }
        public int? PlaceId { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public SocialStatus SocialStatus { get; set; }
        public int? ChildernCount { get; set; }
        public BloodType BloodType { get; set; }
        public Booklet Booklet { get; set; }
        public Position Position { get; set; }
        public Passport Passport { get; set; }
        public ContactInfo ContactInfo { get; set; }
        public IdentificationCard IdentificationCard { get; set; }
        //public Promotion Promotion { get; set; }
        public VacationBalanceDetails VacationBalanceDetails { get; set; }
        public JobInfo JobInfo { get; set; }
        //public int? MilitaryDataId { get; set; }
        public MilitaryData MilitaryData { get; set; }
        public SalaryInfo SalaryInfo { get; set; }
        public byte[] Image { get; set; }
        public bool IsActive { get; internal set; }
        public bool IsDeleted { get; internal set; }
        public ICollection<HistorySubsended> HistorySubsendeds { get; } = new HashSet<HistorySubsended>();
        public ICollection<Qualification> Qualifications { get; set; } = new HashSet<Qualification>();
        public ICollection<Promotion> Promotions { get; set; } = new HashSet<Promotion>();
        public ICollection<TrainingCourse> TrainingCourses { get; set; } = new HashSet<TrainingCourse>(); //??????????????
        public ICollection<Sanction> Sanctions { get; set; } = new HashSet<Sanction>();
        public ICollection<Reward> Rewards { get; set; } = new HashSet<Reward>();
        public ICollection<Vacation> Vacations { get; set; } = new HashSet<Vacation>();
        public ICollection<WorkTimePaper> WorkTimePaper { get; set; } = new HashSet<WorkTimePaper>();
        public ICollection<Evaluation> Evaluations { get; set; } = new HashSet<Evaluation>();
        public ICollection<TransferHistory> TransferHistorys { get; set; } = new HashSet<TransferHistory>();
        public ICollection<Extrawork> Extraworks { get; set; } = new HashSet<Extrawork>();
        public ICollection<SelfCourses> SelfCourseses { get; set; } = new HashSet<SelfCourses>();
        public ICollection<SituationResolveJob> SituationResolveJobs { get; set; } = new HashSet<SituationResolveJob>();
        public ICollection<Absence> Absences { get; set; } = new HashSet<Absence>();
        public ICollection<Transfer> Transfers { get; set; } = new HashSet<Transfer>();
        public ICollection<EmployeePremium> Premiums { get; set; } = new HashSet<EmployeePremium>();
        public ICollection<AdvancePayment> AdvancePayments { get; set; } = new HashSet<AdvancePayment>();
        public ICollection<Salary> Salaries { get; set; } = new HashSet<Salary>();
        public ICollection<Document> Documents { get; } = new HashSet<Document>();
        public Department Department { get; set; } //= new HashSet<Department>();
        public Center Centers { get; set; }
        public Division Division { get; set; }
        public Unit Unit { get; set; }

        public EndServices EndedServices { get; internal set; }
        public VacationDecision VacationDecisions { get; internal set; }

        public EmployeeModifier Modify()
        {
            return new EmployeeModifier(this);
        }

        public void Active() => IsActive = true;
        public void UnActive() => IsActive = false;
        public void EndServices(CauseOfEndService causeOfEndService, DateTime decisionDate, string cause, string decisionNumber, string transferredTo)
        {
            Check.IsValidDate(decisionDate, nameof(decisionDate));

            EndedServices = new EndServices()
            {
                Employee = this,
                CauseOfEndService = causeOfEndService,
                EmployeeId = EmployeeId,
                Cause = cause,
                DecisionDate = decisionDate,
                DecisionNumber = decisionNumber,
                TransferredTo = transferredTo
            };

            JobInfo.CurrentSituationId = (int)causeOfEndService + 1;
            IsActive = false;
        }
        public void VacationDecision(int days, DateTime decisionDateVacationD, string decisionNumberVacationD, string note)
        {
            //Check.IsValidDate(decisionDateVacationD, nameof(decisionDateVacationD));

            VacationDecisions = new VacationDecision()
            {
                EmployeeId = EmployeeId,
                DecisionDate = decisionDateVacationD,
                DecisionNumber = decisionNumberVacationD,
                Note = note,
                CountDays = days,
            };

        }
        public int? GetAge() => DateTime.Now.Year - BirthDate?.Year;

        public int GetYearlyVacationBalance(Settings settings)
            => settings.YearlyVacationRule.GetYearlyVacationBalance(this);

        public string GetFullName() => FirstName + " " + FatherName + " " + GrandfatherName + " " + LastName;

        public decimal GetBasicSalaryByDegree(IList<SalaryUnit> salaryUnits, SalayClassification salayClassification)
        {
            decimal basicSalary = 0;
            if (JobInfo.JobType == JobType.Designation)
            {
               var salaryUnit = salaryUnits.FirstOrDefault(s => s.Degree == JobInfo  .DegreeNow  
                    && s.SalayClassification == salayClassification);

                if (salaryUnit == null)
                    return 0;

                var boun = JobInfo .Bouns  ?? 0;
                if (boun >= 10)
                    boun = 10;
                var bou = salaryUnit.PremiumValue * boun;
                var extra =( salaryUnit.BeginningValue + (salaryUnit.PremiumValue * boun)) *Convert.ToDecimal (0.4);
                if (JobInfo.SalayClassification==SalayClassification.Clamp)
                basicSalary = salaryUnit.BeginningValue + bou + extra;
                if (JobInfo.SalayClassification == SalayClassification.Default)
                    basicSalary = salaryUnit.BeginningValue + salaryUnit.PremiumValue * boun;

            }

            return basicSalary;
        }
        public string GetSubsendedNote(IList<Salary> salarysubsended, DateTime date)
        {
            string subsended = "";
            if (JobInfo.JobType == JobType.Designation)
            {
                var getsubsended = salarysubsended.FirstOrDefault(s => s.JobNumber == JobInfo.JobNumber.ToString()
                    && s.MonthDate == date);

                if (getsubsended == null)
                    return "";


                subsended = getsubsended.SuspendedNote;
            }
            return subsended;
        }
        public bool GetSubsended(IList<Salary> salarysubsended, DateTime date)
        {
            bool subsended = false;
            if (JobInfo.JobType == JobType.Designation)
            {
                var getsubsended = salarysubsended.FirstOrDefault(s => s.JobNumber == JobInfo.JobNumber.ToString()
                    && s.MonthDate == date);

                if (getsubsended == null)
                    return false;


                subsended = getsubsended.IsSuspended;
            }
            return subsended;
        }
        public decimal GetExtraValueByDegree(IList<SalaryUnit> salaryUnits, SalayClassification salayClassification)
        {
            decimal extraValue = 0;
            if (JobInfo.JobType == JobType.Designation)
            {
                var salaryUnit = salaryUnits.FirstOrDefault(s => s.Degree == JobInfo.DegreeNow
                    && s.SalayClassification == salayClassification);

                if (salaryUnit == null)
                    return 0;

                if (salayClassification == SalayClassification.Clamp)
                {
                    var boun = JobInfo.Bouns ?? 0;
                    if (boun >= 10)
                        boun = 10;
                    extraValue = (salaryUnit.BeginningValue + salaryUnit.PremiumValue * boun) * 40 / 100;
                }
                else
                {
                    extraValue = salaryUnit.ExtraValue;
                }
            }
            return extraValue;
        }
        public decimal GetExtraGeneralValueByDegree(IList<SalaryUnit> salaryUnits, SalayClassification salayClassification)
        {
            decimal extraGeneralValue = 0;
            if (JobInfo.JobType == JobType.Designation)
            {
                var salaryUnit = salaryUnits.FirstOrDefault(s => s.Degree == JobInfo.DegreeNow
                    && s.SalayClassification == salayClassification);

                if (salaryUnit == null)
                    return 0;

                extraGeneralValue = salayClassification == SalayClassification.Clamp ? 0 : salaryUnit.ExtraGeneralValue;
            }
            return extraGeneralValue;
        }
        public void RemoveSituationResolveJob(SituationResolveJob situationResolveJob)
        {
            JobInfo.Bouns = situationResolveJob.Boun;
            JobInfo.DateBouns = situationResolveJob.DateDegreeLast;
            JobInfo.DegreeNow = situationResolveJob.Degree;
            JobInfo.DateDegreeNow = situationResolveJob.DateDegreeLast;
            JobInfo.JobId = situationResolveJob.JobLastId;
            situationResolveJob.Employee = null;

            SituationResolveJobs.Remove(situationResolveJob);
        }
        public void Vacation(Vacation vacation, int holidayCount)
        {

            var dayOld = vacation.CountDays ?? 0;

            if (vacation.VacationType.VacationEssential == VacationEssential.Year)
            {
                JobInfo.VacationBalance = (JobInfo.VacationBalance ?? 0) + dayOld;

            }
        }


        public int GetVacationDays(DateTime dateFrom, DateTime dateTo, int holidayCount, int vacationTypeId)
        {
            var friday = DayOfWeek.Friday;
            var saturday = DayOfWeek.Saturday;
            var countFriday = JobInfo.CountDays(friday, dateFrom, dateTo);
            var countSaturday = JobInfo.CountDays(saturday, dateFrom, dateTo);

            var countHoliday = countFriday + countSaturday;

            var day = (int)(dateTo - dateFrom).TotalDays + 1;

            if (vacationTypeId == (int)VacationEssential.Year)
            {
                return day - countHoliday - holidayCount;
            }
            return day;
        }
        public int GetVacationDays2(DateTime dateFrom, DateTime dateTo, int holidayCount, int vacationTypeId)
        {
            var friday = DayOfWeek.Friday;
            var saturday = DayOfWeek.Saturday;

            var countFriday = CountDays(friday, dateFrom, dateTo);
            var countSaturday = CountDays(saturday, dateFrom, dateTo);

            var countHoliday = countFriday + countSaturday;

            var day = (int)(dateTo - dateFrom).TotalDays + 1;

            return countHoliday;
        }
        public int GetVacationDays(DateTime dateFrom, DateTime dateTo, int holidayCount, int vacationTypeId, ISettings settings)
        {
            var countHoliday = 0;

            while (dateFrom.Day <= dateTo.Day)
            {
                switch (dateFrom.DayOfWeek)
                {
                    case DayOfWeek.Friday:
                        if (!settings.Friday)
                            countHoliday += 1;
                        break;
                    case DayOfWeek.Monday:
                        if (!settings.Monday)
                            countHoliday += 1;
                        break;

                    case DayOfWeek.Saturday:
                        if (!settings.Saturday)
                            countHoliday += 1;
                        break;

                    case DayOfWeek.Sunday:
                        if (!settings.Sunday)
                            countHoliday += 1;
                        break;

                    case DayOfWeek.Thursday:
                        if (!settings.Thursday)
                            countHoliday += 1;
                        break;

                    case DayOfWeek.Tuesday:
                        if (!settings.Tuesday)
                            countHoliday += 1;
                        break;

                    case DayOfWeek.Wednesday:
                        if (!settings.Wednesday)
                            countHoliday += 1;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(dateFrom));
                }
                // التأكد من التاريخ(اخر يوم من الشهر)
                if (dateFrom.Day < DateTime.DaysInMonth(dateFrom.Year, dateFrom.Month))
                    dateFrom = dateFrom.AddDays(1);
                else
                    break;
            }
            return countHoliday;
        }

        public int GetVacationDays(DateTime dateFrom, DateTime dateTo, DateTime monthDate, int vacationTypeId)
        {
            var friday = DayOfWeek.Friday;
            var saturday = DayOfWeek.Saturday;
            var countFriday = JobInfo.CountDays(friday, dateFrom, dateTo);
            var countSaturday = JobInfo.CountDays(saturday, dateFrom, dateTo);
            int day = 0;
            var countHoliday = countFriday + countSaturday;

            if (dateFrom.Date.Month == monthDate.Date.Month && dateTo.Date.Month == monthDate.Date.Month)
            {
                day = (int)(dateTo - dateFrom).TotalDays + 1;

                if (vacationTypeId == (int)VacationEssential.Year)
                {
                    return day - countHoliday;
                }
            }
            else if (dateFrom.Date.Month == monthDate.Date.Month)
            {
                //if (DateTime.DaysInMonth(dateFrom.Date.year, dateFrom.Date.Month) == monthDate.Date.Month)
            }
            else if (dateTo.Date.Month == monthDate.Date.Month)
            {

            }
            return day;
        }
        public void AddSituationResolveJob(int degreeNow,/* int bounNow,*/ string decisionNumber, DateTime decisionDate,
            int jobNowId, string note)
        {
            SituationResolveJobs.Add(new SituationResolveJob()
            {
                Boun = JobInfo.Bouns,
                //BounNow = bounNow,
                DateDegreeLast = JobInfo.DateDegreeNow,
                // DateBounLast = JobInfo.DateBouns,
                DecisionDate = Convert.ToDateTime(JobInfo.DateDegreeNow),
                DecisionNumber = decisionNumber,
                Degree = JobInfo.DegreeNow,
                DegreeNow = degreeNow,
                Employee = this,
                EmployeeId = EmployeeId,
                JobLastId = JobInfo.JobId,
                JobLast = JobInfo.Job,
                JobNowId = jobNowId,
                Note = note,
            });
            // JobInfo.Bouns = bounNow;
            JobInfo.DegreeNow = degreeNow;
            JobInfo.DateBouns = decisionDate;
            JobInfo.DateDegreeNow = decisionDate;
            JobInfo.JobId = jobNowId;
        }
        public void Update(List<EmployeePremium> employeePremium)
        {
            foreach (var empPremium in employeePremium)
            {
                var premiums = new EmployeePremium()
                {
                    PremiumId = empPremium.PremiumId,
                    EmployeeId = EmployeeId,
                    ISAdvancePremmium = empPremium.ISAdvancePremmium,
                    IsAdvansePremmium = empPremium.IsAdvansePremmium,
                    IsTemporary = empPremium.IsTemporary,
                    Value = empPremium.Value,
                    MonthDate = empPremium.MonthDate,
                };
                Premiums.Add(premiums);
            }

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






