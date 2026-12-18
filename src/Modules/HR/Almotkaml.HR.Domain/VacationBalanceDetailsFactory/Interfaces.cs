using System;

namespace Almotkaml.HR.Domain.VacationBalanceDetailsFactory
{
    public interface IEmployeeIdHolder
    {
        IBalanceDetailsHolder WithEmployeeId(int employeeId);
        IBalanceDetailsHolder WithEmployee(Employee employee);
    }
    public interface IBalanceDetailsHolder
    {
        IVacationYearBalanceHolder WithBalanceDetails(string balanceDetails);
    }
    public interface IVacationYearBalanceHolder
    {
        IYearOfBalanceHolder WithVacationYearBalance(int vacationYearBalance);
    }
    public interface IYearOfBalanceHolder
    {
        IBuild WithYearOfBalance(int yearOfBalance);
    }
    public interface IBuild
    {
        VacationBalanceDetails Biuld();
    }
}