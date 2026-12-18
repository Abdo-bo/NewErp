using System;

namespace Almotkaml.HR.Domain.VacationBalanceDetailsFactory
{
    public class VacationBalanceDetailsModifier
    {
        internal VacationBalanceDetailsModifier(VacationBalanceDetails vacationBalanceDetails)
        {
            VacationBalanceDetails = vacationBalanceDetails;
        }
        private VacationBalanceDetails VacationBalanceDetails { get; }

        public VacationBalanceDetailsModifier EmployeeId(int employeeId)
        {
            Check.MoreThanZero(employeeId, nameof(employeeId));
            VacationBalanceDetails.EmployeeId = employeeId;
            return this;
        }

        public VacationBalanceDetailsModifier Employee(Employee employee)
        {
            Check.NotNull(employee, nameof(employee));
            VacationBalanceDetails.EmployeeId = employee.EmployeeId;
            VacationBalanceDetails.Employee = employee;
            return this;
        }
        public VacationBalanceDetailsModifier BalanceDetails(string balanceDetails)
        {
            VacationBalanceDetails.BalanceDetails = balanceDetails;
            return this;
        }

        public VacationBalanceDetailsModifier VacationYearBalance(int vacationYearBalance)
        {
            VacationBalanceDetails.VacationYearBalance = vacationYearBalance;
            return this;
        }
        public VacationBalanceDetailsModifier YearOfBalance(int yearOfBalance)
        {
            VacationBalanceDetails.YearOfBalance = yearOfBalance;
            return this;
        }
     
        public VacationBalanceDetails Confirm()
        {
            return VacationBalanceDetails;
        }
    }


}