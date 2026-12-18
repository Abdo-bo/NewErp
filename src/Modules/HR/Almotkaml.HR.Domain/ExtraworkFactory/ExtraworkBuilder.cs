using System;

namespace Almotkaml.HR.Domain.ExtraworkFactory
{
    public class ExtraworkBuilder : IEmployeeIdHolder,IHoursCountHolder, IDecisionNumberHolder, IDateHolder, IDateFromHolder
        , IDateToHolder, IExtraworkHoursCountHolder, IExtraWorkVacationHoursCountHolder, IExtraDateMonthHolder, IExtraDateYearHolder, IBuild
    {

        internal ExtraworkBuilder() { }
        private Extrawork Extrawork { get; } = new Extrawork();


        public IHoursCountHolder WithEmployeeId(int employeeId)
        {
            Check.MoreThanZero(employeeId, nameof(employeeId));
            Extrawork.EmployeeId = employeeId;
            return this;
        }

        public IHoursCountHolder WithEmployee(Employee employee)
        {
            Check.NotNull(employee, nameof(employee));
            Extrawork.Employee = employee;
            Extrawork.EmployeeId = employee.EmployeeId;

            return this;
        }

        public IDecisionNumberHolder WithHoursCount(int hoursCount)
        {
            Check.NotNull(hoursCount, nameof(hoursCount));
            Extrawork.HoursCount = hoursCount;
            return this;
        }

        public IDateHolder WithDecisionNumber(string decisionNumber)
        {
            Check.NotNull(decisionNumber, nameof(decisionNumber));
            Extrawork.DecisionNumber = decisionNumber;
            return this;
        }

        public IDateFromHolder WithDate(DateTime date)
        {
            Check.NotNull(date, nameof(date));
            Extrawork.Date = date;
            return this;

        }

        public IDateToHolder WithIDateFrom(DateTime datefrom)
        {
            Check.NotNull(datefrom, nameof(datefrom));
            Extrawork.DateFrom = datefrom;
            return this;
        }

        public IExtraworkHoursCountHolder WithDateTo(DateTime dateto)
        {
            Extrawork.DateTo = dateto;
            return this;
        }

        public IExtraWorkVacationHoursCountHolder WithExtraworkHoursCount(int extraworkHoursCount)
        {
            Extrawork.ExtraworkHoursCount  = extraworkHoursCount;
            return this;
        }
        public IExtraDateMonthHolder WithExtraWorkVacationHoursCount(int extraWorkVacationHoursCount)
        {
            Extrawork.ExtraWorkVacationHoursCount = extraWorkVacationHoursCount;
            return this;
        }
        public IExtraDateYearHolder WithExtraDateMonth(int extraDateMonth)
        {
            Extrawork.ExtraDateMonth = extraDateMonth;
            return this;
        }
        public IBuild WithExtraDateYear(int extraDateYear)
        {
            Extrawork.ExtraDateYear = extraDateYear;
            return this;
        }
        public Extrawork Biuld()
        {
            return Extrawork;
        }
    }

}