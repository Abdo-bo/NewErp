using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class SettlementAbsenceReportBusiness : Business, ISettlementAbsenceReportBusiness
    {
        public SettlementAbsenceReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.SettlementAbsenceReport && permission;
        public SettlementAbsenceReportModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.SettlementAbsenceReport))
                return Null<SettlementAbsenceReportModel>(RequestState.NoPermission);

            return new SettlementAbsenceReportModel()
            {
                DateFrom = DateTime.Now.Date.FormatToString(),
                DateTo = DateTime.Now.Date.FormatToString(),
                SanctionTypeList = UnitOfWork.SanctionTypes.GetAll().ToList(),
            };
        }
        public bool View(SettlementAbsenceReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            DateTime Date = model.DateFrom.ToDateTime();
            var GetSalary = UnitOfWork.Salaries.GetAll().ToList().OrderBy(s => s.MonthDate);

            var absences = model.AbsenceType > 0 ? UnitOfWork.Absences.GetAbsentEmployeesBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()).Where(a => a.AbsenceType == model.AbsenceType)
                : UnitOfWork.Absences.GetAbsentEmployeesBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());

            var grid = new List<SettlementAbsenceReportGridRow>();
            var Salary = GetSalary?.Where(p => absences.Any(p2 => p2.EmployeeId == p.EmployeeId));
            foreach (var salary in Salary)
            {
                var datasources = new List<SettlementAbsenceReportGridRow>();
                foreach (var absence in absences.Where(a => a.EmployeeId == salary.EmployeeId && (new DateTime(a.DeductionYear, a.DeductionMonth, 1)) == salary.MonthDate))
                {
                    if (!datasources.Any(d => d.Name == absence.Employee.GetFullName()))
                    {

                        datasources.Add(new SettlementAbsenceReportGridRow()
                        {
                            Note = absence?.Note,
                            Center = absence.Employee?.JobInfo?.Center?.Name,
                            Name = absence.Employee?.GetFullName(),
                            NationalNumber = absence.Employee?.SalaryInfo?.FinancialNumber,
                            Unit = absence.Employee?.JobInfo?.Unit?.Name,
                            Division = absence.Employee?.JobInfo?.Division?.Name,
                            Department = absence.Employee?.JobInfo?.Department?.Center?.Name,
                            JobNumber = absence.Employee?.JobInfo?.JobNumber.ToString() ?? "",
                            DaysCount = absence?.AbsenceDay ?? 0,
                            AbsenceValue = salary?.Absence() ?? 0,
                        });
                        grid.AddRange(datasources);
                    }
                }
            }


            model.Grid = grid;

            return true;
        }
        public bool ViewSanction(SettlementAbsenceReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            DateTime Date = model.DateFrom.ToDateTime();
            var GetSalary = UnitOfWork.Salaries.GetAll().ToList().OrderBy(s => s.MonthDate);

            var sanctions = model.SanctionTypeId > 0 ? UnitOfWork.Sanctions.GetSanctionEmployeesBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()).Where(s => s.SanctionTypeId == model.SanctionTypeId)
                : UnitOfWork.Sanctions.GetSanctionEmployeesBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());

            var grid = new List<SettlementAbsenceReportGridRow>();
            var Salary = GetSalary?.Where(p => sanctions.Any(p2 => p2.EmployeeId == p.EmployeeId));
            foreach (var salary in Salary)
            {
                var datasources = new List<SettlementAbsenceReportGridRow>();
                foreach (var sanction in sanctions.Where(a => a.EmployeeId == salary.EmployeeId && (new DateTime(a.DeductionYear, a.DeductionMonth, 1)) == salary.MonthDate))
                {
                    if (!datasources.Any(d => d.Name == sanction.Employee.GetFullName()))
                    {

                        datasources.Add(new SettlementAbsenceReportGridRow()
                        {
                            //Note = sanctions?.Note,
                            Center = sanction.Employee?.JobInfo?.Center?.Name,
                            Name = sanction.Employee?.GetFullName(),
                            NationalNumber = sanction.Employee?.SalaryInfo?.FinancialNumber,
                            Unit = sanction.Employee?.JobInfo?.Unit?.Name,
                            Division = sanction.Employee?.JobInfo?.Division?.Name,
                            Department = sanction.Employee?.JobInfo?.Department?.Center?.Name,
                            JobNumber = sanction.Employee?.JobInfo?.JobNumber.ToString() ?? "",
                            DaysCount = sanction?.SanctionDay ?? 0,
                            AbsenceValue = salary?.Sanction1() ?? 0,
                        });
                        grid.AddRange(datasources);
                    }
                }
            }


            model.Grid = grid;

            return true;
        }

        public TimesheetReportModel PrepareT()
        {
            return new TimesheetReportModel();
        }

        public bool View(TimesheetReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);
            if (filter.Select(p => p.IsImportExcel).First() == true)
            {
                salaries = salaries.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended == false)&&(s.AbsenceValue >0 || s.Sanction >0 || s.SickVacationValue >0)).ToList();
            }
            else
            {
                salaries = salaries.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false) && (s.AbsenceValue > 0 || s.Sanction > 0 || s.SickVacationValue > 0)).ToList();
            }
            if (salaries == null)
                return false;

            var grid = new HashSet<TimesheetReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new TimesheetReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,
                    TotalSalary = salary.TotalSalaryValue ?? 0,
                    AbsenceValue= salary.AbsenceValue ?? 0,
                    SanctionValue = salary.Sanction  ,
                    SickVacationValue = salary.SickVacationValue ?? 0,

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }
    }
}