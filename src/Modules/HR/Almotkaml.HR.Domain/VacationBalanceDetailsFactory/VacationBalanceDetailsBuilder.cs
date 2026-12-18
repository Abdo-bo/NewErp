using System;

namespace Almotkaml.HR.Domain.VacationBalanceDetailsFactory
{
    public class VacationBalanceDetailsBuilder : IEmployeeIdHolder, IBalanceDetailsHolder, IVacationYearBalanceHolder, IYearOfBalanceHolder, IBuild
    {

        internal VacationBalanceDetailsBuilder() { }
        private VacationBalanceDetails VacationBalanceDetails { get; } = new VacationBalanceDetails();


        public IBalanceDetailsHolder WithEmployeeId(int employeeId)
        {
            Check.MoreThanZero(employeeId, nameof(employeeId));
            VacationBalanceDetails.EmployeeId = employeeId;
            return this;
        }

        public IBalanceDetailsHolder WithEmployee(Employee employee)
        {
            Check.NotNull(employee, nameof(employee));
            VacationBalanceDetails.EmployeeId = employee.EmployeeId;
            VacationBalanceDetails.Employee = employee;
            return this;
        }

        public IVacationYearBalanceHolder WithBalanceDetails(string  balanceDetails)
        {
            VacationBalanceDetails.BalanceDetails  = balanceDetails;
            return this;
        }
        public IYearOfBalanceHolder WithVacationYearBalance(int vacationYearBalance)
        {
            VacationBalanceDetails.VacationYearBalance = vacationYearBalance;
            return this;
        }
        public IBuild WithYearOfBalance(int yearOfBalance)
        {
            VacationBalanceDetails.YearOfBalance = yearOfBalance;
            return this;
        }
        public VacationBalanceDetails Biuld()
        {
            return VacationBalanceDetails;
        }

    }

}