using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        IEnumerable<Employee> GetGride();
        IEnumerable<EmployeePremium> GetEmployeePremium();
        IEnumerable<AdvancePayment> GetEmployeeAdvance();
        IEnumerable<SalaryInfo> GettSalaryInfo();
        Employee GetEmployeeNameById(int id);
        IEnumerable<Employee> GetRetirementEmployee();
        IEnumerable<Employee> GetEndContractEmployee();
        IEnumerable<Employee> GetEmployeeBouns();
        IEnumerable<Employee> GetEmployeeBounshr();
        IEnumerable<Employee> GetAllNew(DateTime monthDate);
        IEnumerable<Employee> GetEmployeeEndServices();
        IEnumerable<Employee> GetEmployeeDegree();
        IEnumerable<Employee> GetEmployeeWithoutSaraies(DateTime monthDate);
        IEnumerable<EmployeePremium> GetTemEmployeePremiumBy(int employeeId);
        IEnumerable<EmployeePremium> GetTemEmployeePremiumBy(int employeeId, DateTime monthDate);
        IEnumerable<EmployeePremium> GetGeneralorSingleEmployeePremium(int employeeId, DateTime monthDate);
        IEnumerable<EmployeePremium> GetTemEmployeePremiumBy(DateTime monthDate);
        IEnumerable<EmployeePremium> GetTemEmployeePremium();
        IEnumerable<AdvancePayment> GetEmployeeAdvanceBy(int employeeId);
        IEnumerable<EmployeePremium> GettAllEmplyeeePremmium();
        IEnumerable<AdvancePayment> GettAllEmplyeeeAdvancse();
        IEnumerable<Employee> SalaryGrid();
        void AddSalaryInfo(SalaryInfo salaryInfo);
        void RemoveMilitaryData(MilitaryData militaryData);
        MilitaryData FindMilitaryData(int employeeId);
        int EmployeesDeserveBounsCount();
        int EmployeesCount();
        int EmployeesDeserveBounshrCount();
        int EmployeesDeserveDegreeCount();
        int EmployeesWithoutJobInfoCount();
        int EmployeesWithoutSalaryInfoCount();
        byte[] GetImageById(int employeeId);
        int VacationBalanc(int employeeId);
        int VacationBalanc2(int employeeId);
        IEnumerable<Employee> GetEmployeeReport(EmployeeReportDto employeeReport);
        IEnumerable<ManPowerReportGridRow> GetEmployeeReport2();
        //int GetJobNumber();
        IEnumerable<Employee> GetEmployeeWithoutSalaries(DateTime monthDate, int currentSituationId);
        bool jobNumberIsExisted(int jobnumber);
        bool jobNumberIsExistedWithEmployee(int employeeId, int jobNumber);
        bool FinancialNumIsExistedWithEmployee(int employeeId, string FinancialNumber);
        bool FunNumberIsExisted(string finannumber);
        IEnumerable<Employee> NAMEFound(int finannumber, bool Active);
        IEnumerable<EmployeePremium> GetEmployeePremiumMonthDate(int year, int month);
        IEnumerable<EmployeePremium> GetEmployeePremiumMonthDate(int year, int month, int employeeId);
       
    }
}