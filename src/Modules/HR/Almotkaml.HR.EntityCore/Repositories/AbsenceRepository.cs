using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class AbsenceRepository : Repository<Absence>, IAbsenceRepository
    {
        private HrDbContext Context { get; }

        internal AbsenceRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<Absence> GetAbsenceByEmployeeId(int employeeid)
        {
            return Context.Absences
                .Include(e => e.Employee)
                .Where(e => e.EmployeeId == employeeid);
        }

        public bool CheckAbsenceBy(int employeeId, DateTime date)
        {
            return Context.Absences
                .Include(e => e.Employee)
                .Any(e => e.EmployeeId == employeeId && e.Date.Date == date);
        }
        public bool CheckAbsenceDaysInMonth(int employeeId, DateTime date, int AddAbsenceDay)
        {
            return (Context.Absences
                .Include(e => e.Employee)
                .Where(e => e.EmployeeId == employeeId && e.Date.Date == date).Select(e => e.AbsenceDay).Sum() + (AddAbsenceDay)) > 30;
        }
        public int AbsentEmployeesCount(DateTime date)
            => Context.Absences.Count(a => a.Date.Date == date.Date);

        public IEnumerable<Absence> GetAbsentEmployeesByType(DateTime dateFrom, DateTime dateTo, AbsenceType absenceType)
        {
            return Context.Absences
                .Include(e => e.Employee)
                .ThenInclude(s => s.SalaryInfo)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(j => j.Unit)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(u => u.Division)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(d => d.Department)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(d => d.Center)
                .Where(e => e.AbsenceType == absenceType
                        && e.Date.Date >= dateFrom.Date
                        && e.Date.Date <= dateTo.Date);
        }

        public IEnumerable<Absence> GetAbsentEmployeesBy(DateTime dateFrom, DateTime dateTo)
        {
            return Context.Absences
                .Include(e => e.Employee)
                .ThenInclude(s => s.SalaryInfo)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(j => j.Unit)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(u => u.Division)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(d => d.Department)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(d => d.Center)
                .Where(e => e.Date.Date >= dateFrom.Date
                        && e.Date.Date <= dateTo.Date);
        }

        public bool CheckDeductionAbsence(int datemonth, int dateyear, ISettings setting)
        {
            return Context.Salaries
                .Include(e => e.Employee)
                .Any(e => e.MonthDate.Month == datemonth && e.MonthDate.Year == dateyear && e.IsClose);
        }

        public bool CheckDeductionDate(int datemonth, int dateyear, ISettings setting)
        {
            return Context.Salaries
                .Include(e => e.Employee)
                .Any(e => e.IsClose && datemonth < setting.Date.Month && dateyear <= setting.Date.Year);
        }
    }
}