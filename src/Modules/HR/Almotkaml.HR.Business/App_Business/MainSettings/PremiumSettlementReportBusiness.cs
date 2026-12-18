using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class PremiumSettlementReportBusiness : Business, IPremiumSettlementReportBusiness
    {
        public PremiumSettlementReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.PremiumSettlementReport && permission;

        public PremiumSettlementReportModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.PremiumSettlementReport))
                return Null<PremiumSettlementReportModel>(RequestState.NoPermission);

            return new PremiumSettlementReportModel()
            {
                DateFrom = DateTime.Now.Date.FormatToString(),
                DateTo = DateTime.Now.Date.FormatToString(),
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                PremiumListRE = UnitOfWork.Premiums.GetAll().ToListRE(),
            };
        }

        public void Refresh(PremiumSettlementReportModel model)
        {
            model.PremiumListRE = UnitOfWork.Premiums.GetAll().ToListRE();
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId??0);

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
        }

        public bool View(PremiumSettlementReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;
            var employeeReportDto = new EmployeeReportDto()
            {
                JobNumberInt = model.EmployeeId ?? 0,
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
            };
            var GetSalary = new List<Salary>();
            var employees = new List<Employee>();

                GetSalary = UnitOfWork.Salaries.GetSalaryByMonth(model.Year ?? 0, model.Month ?? 0).ToList();
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year ?? 0, model.Month ?? 0);
            if (filter.Select(p => p.IsImportExcel).FirstOrDefault() == true)
            {
                GetSalary = GetSalary.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended  == false)).ToList();
            }
            else
            {
                GetSalary = GetSalary.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false)).ToList();
            }
                employees = UnitOfWork.Salaries.GetEmployeeReportDate(employeeReportDto).ToList();


            if (employees == null)
                return false;
            
             var grid = new List<EmployeeReportGridRow>();

            //foreach (var salary in salaries)
            //{
            //    var row = new PremiumSettlementReportGridRow
            //    {
            //        EmployeeName = salary.Employee?.GetFullName(),
            //        Month = salary.MonthDate.Year + "-" + salary.MonthDate.Month,
            //        NationalNumber = salary.Employee?.NationalNumber
            //    };
            //    foreach (var salaryPremium in salary.SalaryPremiums.Where(s => s.Premium.DiscountOrBoun == DiscountOrBoun.Boun))
            //    {
            //        row.Value = salaryPremium.Value;
            //        row.PremiumName = salaryPremium.Premium.Name;
            //        grid.Add(row);
            //    }
            //}

            //model.Grid = grid;

            //return true;

                foreach (var employee in employees)
                {
                    foreach (var salary in GetSalary?.Where(s => s.EmployeeId == employee.EmployeeId))
                    {
                        var Employeepremiums = model.PremiumNameID > 0 ? UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, (new DateTime(model.Year ?? 0, model.Month ?? 0, 1))).Where(p => p.PremiumId == model.PremiumNameID)
                          : UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, (new DateTime(model.Year ?? 0, model.Month ?? 0, 1)));
                        var salaryPremium = model.PremiumNameID > 0 ? UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId).Where(s => s.PremiumId == model.PremiumNameID)
                            : UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId);

                        //var Employeepremiums = model.PremiumNameID > 0 ? UnitOfWork.Salaries.GetNotTemEmployeePremiumBy(employee.EmployeeId).Where(p => p.PremiumId == model.PremiumNameID)
                        //    : UnitOfWork.Salaries.GetNotTemEmployeePremiumBy(employee.EmployeeId);
                        //var salaryPremium = model.PremiumNameID > 0 ? UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId).Where(s => s.PremiumId == model.PremiumNameID)
                        //    : UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId);

                        foreach (var row in Employeepremiums?.Where(p => p.Value > 0))
                        {

                            grid.Add(new EmployeeReportGridRow()
                            {
                                PremiumumName = row.Premium?.Name,
                                EmployeeName = employee.GetFullName(),
                                JobNumber = employee.JobInfo?.JobNumber.ToString() ?? "", ///////
                                Value = row.Value,
                                InstallmentValue = row.Value,
                                //Date = row2.DeductionDate,

                                Rest = 0,// row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside)
                                financialnumberMinistry = employee.JobInfo.JobNumber.ToString(),
                                CostCenterName = row.Premium?.Name,
                            });
                        }
                        foreach (var row in salaryPremium?.Where(p => p.Value > 0))
                        {

                            grid.Add(new EmployeeReportGridRow()
                            {
                                PremiumumName = row.Premium?.Name,
                                EmployeeName = employee.GetFullName(),
                                JobNumber = employee.JobInfo?.JobNumber.ToString() ?? "", ///////
                                Value = row.Value,
                                InstallmentValue = row.Value,
                                //Date = row2.DeductionDate,

                                Rest = 0,// row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside)
                                financialnumberMinistry = employee.SalaryInfo?.FinancialNumber,
                                CostCenterName = row.Premium?.Name,
                            });
                        }
                    }
                }

                model.GridPremium = grid;

                return true;

            
        }
    }
}