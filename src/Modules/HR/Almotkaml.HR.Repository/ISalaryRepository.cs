using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface ISalaryRepository : IRepository<Salary>
    {
        IEnumerable<Salary> GetSalaryByDateEndJob(DateTime dateFrom, DateTime dateTo);
        IEnumerable<Employee> GetEmployeeReport(EmployeeReportDto employeeReport);
        IEnumerable<Employee> GetEmployeeReportDate(EmployeeReportDto employeeReport);
        IEnumerable<Employee> GetEmployeeReportDate();
        IEnumerable<SalaryPremium> GettAllSalaryPremmium();
        IEnumerable<SalaryPremium> GetAllSalaryPremmium(); 
        IEnumerable<Salary> GetSerchSalaryAdvPayement(int BankId, int BankBranshId, int Year, int Month);
        IEnumerable<Salary> GetSalaryByEmployeeID(int employeeId);
        IEnumerable<Salary> GetEndServiceSalaryByEmployeeID(int employeeId,DateTime dateFrom,DateTime dateTo);
        IEnumerable<Salary> GetCertificateOfLastPayment(int employeeId);
        IEnumerable<Salary> GetSerchSalarySummary(int Year, int Month);
        IEnumerable<Salary> GetSerchSalary(int BankId, int BankBranshId, int Year, int Month);
        IEnumerable<Salary> GetClipboardBanking(int BankId, int BankBranshId, int Year, int Month);
        IEnumerable<Salary> GetAlimony(int courtId, int Year, int Month);
        IEnumerable<Salary> GetSerchSalaryDifrancess(int BankId, int BankBranshId, int Year, int Month);
        IEnumerable<HistorySubsended> GetHistorySubsended();
        IEnumerable<Salary> GetClosedSalary();
        IEnumerable<Salary> GetClosedSalaryByMonth(int year, int month);
        IEnumerable<Salary> GetOpenedSalary();
        IEnumerable<Salary> GetOpenedSalarybyfin();
        Salary GetOpenedSalaryByNationalNumber2(string nationalNumber);
        Salary GetOpenedSalaryByNationalNumber(string nationalNumber);
        IEnumerable<Salary> GetSalaryByMonth(int year, int month);
        IEnumerable<Salary> CheckExsistByMonth(int year, int month);
        IEnumerable<Salary> GetSalaryBySubsended(int year, int month);
        IEnumerable<Salary> GetSalaryByEmployeeAndMonth(int year, int month, int salaryId);
        IEnumerable<Salary> GetSalaryByEmployeeIdAndDate(int employeeId, DateTime dateFrom, DateTime dateTo);
        IEnumerable<Salary> GetSalaryByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<Salary> GetSalaryBy(DateTime date, int month);
        Salary GetSalaryBy(int employeeId, DateTime date);
        IEnumerable<Salary> GetSalaryBy(int employeeId, DateTime dateFrom, DateTime dateTo);
        Salary GetLastSalary();
        Salary GetLastSalaryByEmpId(int id); 
        Salary GetLastClosedSalary();
        IEnumerable<TemporaryPremium> GetTemporaryPremium(long salaryId);
        void RemoveTemporaryPremium(TemporaryPremium temporaryPremium);
        void RemoveSalaryPremium(IEnumerable<SalaryPremium> salaryPremiums);
        TemporaryPremium FindTemporaryPremium(int temporaryPremiumId);
        //IEnumerable<SalaryPremium> FindSalaryPremium(int premiumId, long salaryId);
        bool TemporaryPremiumIsExisted(int temporaryPremiumId, long salaryId);
        bool TemporaryPremiumIsExisted(int temporaryPremiumId, long salaryId, int idToExcept);
        IEnumerable<SalaryPremium> GetSalaryPremiumBy(long salaryId);
        IEnumerable<SalaryPremium> GetTemSalaryPremiumBy(long salaryId);
        IEnumerable<SalaryPremium> GetTemSalaryPremium();
        IEnumerable<EmployeePremium> GetNotTemEmployeePremiumBy(int employeeId);
        IEnumerable<AdvancePaymentDetails> GetSalaryAdvanceDetailsBy(DateTime deductionDate);
        int SuspendedSalaryCount();
        bool AdvancePremiumFreeze1();
        bool FinancialImport();
        IEnumerable<AdvancePayment> GetSalaryAdvanceBy(int employee);
        bool AdvanceDetailsFreeze(int advancePaymentDetailsId);
        IEnumerable<Salary> GetSalary(EmployeeReportDto employeeReport);
        IEnumerable<Employee> GetAllEmployee();
        DateTime GetMonthDateOpenedSalary();
    }
}