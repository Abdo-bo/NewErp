using Almotkaml.HR.Models;
using System;
using Almotkaml.HR.Abstraction;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.General
{
    public class HomeBusiness : Business, IHomeBusiness
    {
        public HomeBusiness(HumanResource humanResource) : base(humanResource)
        {
        }

        public HomeModel View()
        {

            //**إضافة رصيد الإجازة السنوية للموظفين********************************************
            //var employees = UnitOfWork.Employees.GetAll().ToList().OrderBy(e => e.EmployeeId);
            //var dateVacationBalanceYear = DateTime.Now.Date.Year;
            //if (!(employees.FirstOrDefault()?.JobInfo?.VacationBalanceYear >= dateVacationBalanceYear))
            //foreach (var employee in employees)
            //{
            //    var balanc = 0;
            //    balanc = UnitOfWork.Employees.VacationBalanc(employee.EmployeeId);
            //    employee.JobInfo?.Modify(dateVacationBalanceYear, balanc);
            //}
            //***********************************************************************************
            var dd = UnitOfWork.Employees.EmployeesDeserveBounsCount();
            return new HomeModel()
            {
                DeserveBouneshr = UnitOfWork.Employees.EmployeesDeserveBounshrCount(),

                AreAbsent = UnitOfWork.Absences.AbsentEmployeesCount(DateTime.Today),
                DeserveBounes = UnitOfWork.Employees.EmployeesDeserveBounsCount(),
                DeserveDegree = UnitOfWork.Employees.EmployeesDeserveDegreeCount(),
                EmployeesWithoutJobInfo = UnitOfWork.Employees.EmployeesWithoutJobInfoCount(),
                EmployeesWithoutSalaryInfo = UnitOfWork.Employees.EmployeesWithoutSalaryInfoCount(),
                HaveExtraWork = UnitOfWork.ExtraWorks.HaveExtraWorkCount(DateTime.Today),
                InVacation = UnitOfWork.Vacations.EmployeesInVacationCount(DateTime.Today),
                SuspendedSalary = UnitOfWork.Employees.EmployeesCount()
            };
          
        }
    }
}