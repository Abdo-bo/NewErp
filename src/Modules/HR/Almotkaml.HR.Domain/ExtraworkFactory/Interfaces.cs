using System;

namespace Almotkaml.HR.Domain.ExtraworkFactory
{
    public interface IEmployeeIdHolder
    {
        IHoursCountHolder WithEmployeeId(int employeeId);
        IHoursCountHolder WithEmployee(Employee employee);
    }
    public interface IHoursCountHolder
    {
        IDecisionNumberHolder WithHoursCount(int hoursCount);
    }
    public interface IDecisionNumberHolder
    {
        IDateHolder WithDecisionNumber(string decisionNumber);
    }
    public interface IDateHolder
    {
        IDateFromHolder WithDate(DateTime date);
    }
    public interface IDateFromHolder
    {
        IDateToHolder WithIDateFrom(DateTime datefrom);
    }
    public interface IDateToHolder
    {
        IExtraworkHoursCountHolder WithDateTo(DateTime dateto);
    }
    public interface IExtraworkHoursCountHolder
    {
        IExtraWorkVacationHoursCountHolder WithExtraworkHoursCount(int extraworkHoursCount);
    }
    public interface IExtraWorkVacationHoursCountHolder
    {
        IExtraDateMonthHolder WithExtraWorkVacationHoursCount(int extraWorkVacationHoursCount);
    }
    public interface IExtraDateMonthHolder
    {
        IExtraDateYearHolder WithExtraDateMonth(int extraDateMonth);
    }
    public interface IExtraDateYearHolder
    {
        IBuild WithExtraDateYear(int extraDateYear);
    }
    public interface IBuild
    {
        Extrawork Biuld();
    }
}