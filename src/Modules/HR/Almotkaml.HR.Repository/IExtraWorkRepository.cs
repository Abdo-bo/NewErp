using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface IExtraWorkRepository : IRepository<Extrawork>
    {
        IEnumerable<Extrawork> GetEmployeeWithExtraWork();
        IEnumerable<Extrawork> GetExtraWorkByEmployeeId(int employeeid);
        int HaveExtraWorkCount(DateTime date);
        bool GetExtraworkWithEmployee(int employeeId, DateTime dateFrom, DateTime dateTo);
        bool CheckSalaryMonthIsClosed(int datempnth, int dateyear, ISettings setting);
        bool CheckExtraDateMonth(DateTime monthDate, ISettings setting);
    }
}
