using System;

namespace Almotkaml.HR.Domain.SalaryFactory
{
    public interface IMonthDateHolder
    {
        IEmployeeHolder WithMonthDate(DateTime monthDate);
    }
    public interface IEmployeeHolder
    {
        IJobNumberHolder WithEmployee(Employee employee);
        IJobNumberHolder WithEmployee(int employeeId);
    }
    public interface IJobNumberHolder
    {
        IAbsenceDaysHolder WithJobNumber(string jobNumber);
    }
    public interface IAbsenceDaysHolder
    {
        IExtraValueHolder WithAbsenceDays(int absenceDays);
    }
    public interface IExtraValueHolder
    {
        IExtraGeneralValueHolder WithExtraValue(decimal extraValue);
    }
    public interface IExtraGeneralValueHolder
    {
        IBankBranchHolder WithExtraGeneralValue(decimal extraGeneralValue);
    }
    public interface IBankBranchHolder
    {
        IBondNumberHolder WithBankBranch(BankBranch bankBranch);
        IBondNumberHolder WithBankBranch(int bankBranchId);
    }
    public interface IBondNumberHolder
    {
        IFileNumberHolder WithBondNumber(string bondNumber);
    }
    public interface IFileNumberHolder
    {
        IBasicSalaryHolder WithFileNumber(string fileNumber);
    }
    public interface IBasicSalaryHolder
    {
        IAdvancePremiumInsideHolder WithBasicSalary(decimal basicSalary);
    }
    public interface IAdvancePremiumInsideHolder
    {
        IAdvancePremiumOutsideHolder WithAdvancePremiumInside(decimal advancePremiumInside);
    }
    public interface IAdvancePremiumOutsideHolder
    {
        ISanctionHolder WithAdvancePremiumOutside(decimal advancePremiumOutside);
    }
    public interface ISanctionHolder
    {
        IAccumulatedValueHolder WithSanction(decimal sanction);
    }
    //--****////
    public interface   IAccumulatedValueHolder
    {
        IRewindValueHolder WithAccumulatedValue(decimal AccumulatedValue);
    }
    public interface  IRewindValueHolder
    {
        ISalaryPremiumHolder WithRewindValue(decimal RewindValue);
    }

    public interface ISalaryPremiumHolder
    {
        IAdvancePaymentDetailsHolder WithSalaryPremium(Employee employee);
    }
    public interface IAdvancePaymentDetailsHolder
    {
        IsickVacationHolder WithIAdvancePaymentDetailsHolder(Employee employee);
    }
    public interface ISalaryCheck
    {
        IsickVacationHolder WithIAdvancePaymentDetailsHolder(Employee employee);
    }
    public interface ISalaryTotal
    {
        IsickVacationHolder WithIAdvancePaymentDetailsHolder(Employee employee);
    }
    public interface IsickVacationHolder
    {
        IsickLeaveHolder WithsickVacation(decimal sickVacation);
    }
    public interface IsickLeaveHolder
    {
        IsolidarityFundHolder WithsickLeave(decimal sickLeave);
    }
    public interface IsolidarityFundHolder
    {
        IsubsistenceHolder WithsolidarityFund(decimal solidarityFund);
    }
    public interface IsubsistenceHolder
    {
        IcompanyShareHolder Withsubsistence(decimal subsistence);
    }
    public interface IcompanyShareHolder
    {
        IemployeeShareHolder WithcompanyShare(decimal companyShare);
    }
    public interface IemployeeShareHolder
    {
        IsafeShareHolder WithemployeeShare(decimal employeeShare);
    }
    public interface IsafeShareHolder
    {
        IsubjectSalaryHolder WithsafeShare(decimal safeShare);
    }
    public interface IsubjectSalaryHolder
    {
        IstampTaxHolder WithsubjectSalary(decimal subjectSalary);
    }
    public interface IstampTaxHolder
    {
        IjihadTaxHolder WithstampTax(decimal stampTax);
    }
    public interface IjihadTaxHolder
    {
        ItotalDiscountHolder WithjihadTax(decimal jihadTax);
    }
    public interface ItotalDiscountHolder
    {
        IincomeTaxHolder WithtotalDiscount(decimal totalDiscount);
    }
    public interface IincomeTaxHolder
    {
        IexemptionTaxHolder WithincomeTax(decimal incomeTax);
    }
    public interface IexemptionTaxHolder
    {
        InetSalaryHolder WithexemptionTax(decimal exemptionTax);
    }
    public interface InetSalaryHolder
    {
        ItotalSalaryHolder WithnetSalary(decimal netSalary);
    }
    public interface ItotalSalaryHolder
    {
        IextraWorkHolder WithtotalSalary(decimal totalSalary);
    }
    public interface IextraWorkHolder
    {
        IabsenceHolder WithextraWork(decimal extraWork);
    }
    public interface IabsenceHolder
    {
        IextraWorkVacationHolder Withabsence(decimal absence);
    }
    public interface IextraWorkVacationHolder
    {
        IfinalSalaryHolder WithextraWorkVacationy(decimal extraWorkVacation);
    }
    public interface IfinalSalaryHolder
    {
        IrewardValueHolder WithfinalSalary(decimal finalSalary);
    }
    public interface IrewardValueHolder
    {
        IAlimonyValueHolder WithrewardValue(decimal rewardValue);
    }
    public interface IAlimonyValueHolder
    {
        IClampExtraValueHolder WithalimonyValue(decimal alimonyValue);
    }
    public interface IClampExtraValueHolder
    {
        IBuild WithClampExtraValue(decimal clampExtraValue);
    }




    public interface IBuild
    {
        Salary Biuld();
    }
}