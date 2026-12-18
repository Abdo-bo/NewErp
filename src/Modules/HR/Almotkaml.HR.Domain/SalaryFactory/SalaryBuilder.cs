using System;

namespace Almotkaml.HR.Domain.SalaryFactory
{
    public class SalaryBuilder : IMonthDateHolder, IEmployeeHolder, IJobNumberHolder, IAbsenceDaysHolder
        , IExtraValueHolder, IExtraGeneralValueHolder, IBankBranchHolder, IBondNumberHolder, IFileNumberHolder
        , IBasicSalaryHolder, IAdvancePremiumInsideHolder, IAdvancePremiumOutsideHolder, ISanctionHolder, IAccumulatedValueHolder, IRewindValueHolder
        , ISalaryPremiumHolder,IAdvancePaymentDetailsHolder, IsickVacationHolder, IsickLeaveHolder, IsolidarityFundHolder, IsubsistenceHolder, 
        IemployeeShareHolder, IcompanyShareHolder, IsafeShareHolder, IsubjectSalaryHolder,IstampTaxHolder, IjihadTaxHolder, ItotalDiscountHolder
        , IincomeTaxHolder, IexemptionTaxHolder, InetSalaryHolder, ItotalSalaryHolder, IextraWorkHolder, IabsenceHolder, IextraWorkVacationHolder,
         IfinalSalaryHolder, IrewardValueHolder, IAlimonyValueHolder,IClampExtraValueHolder,IBuild
    {

        internal SalaryBuilder()
        {
        }

        private Salary Salary { get; } = new Salary();

        public IEmployeeHolder WithMonthDate(DateTime monthDate)
        {
            Salary.MonthDate = monthDate;
            return this;
        }

        public IJobNumberHolder WithEmployee(Employee employee)
        {
            Salary.Employee = employee;
            Salary.EmployeeId = employee.EmployeeId;

            return this;
        }

        public IJobNumberHolder WithEmployee(int employeeId)
        {
            Salary.EmployeeId = employeeId;
            return this;
        }

        public IAbsenceDaysHolder WithJobNumber(string jobNumber)
        {
            Salary.JobNumber = jobNumber;
            return this;
        }

        public IExtraValueHolder WithAbsenceDays(int absenceDays)
        {
            Salary.AbsenceDays = absenceDays;
            return this;
        }

        public IExtraGeneralValueHolder WithExtraValue(decimal extraValue)
        {
            Salary.ExtraValue = extraValue;
            return this;
        }

        public IBankBranchHolder WithExtraGeneralValue(decimal extraGeneralValue)
        {
            Salary.ExtraGeneralValue = extraGeneralValue;
            return this;
        }

        public IBondNumberHolder WithBankBranch(BankBranch bankBranch)
        {
            Salary.BankBranch = bankBranch;
            Salary.BankBranchId = bankBranch.BankBranchId;
            return this;
        }

        public IBondNumberHolder WithBankBranch(int bankBranchId)
        {
            Salary.BankBranchId = bankBranchId;
            return this;
        }

        public IFileNumberHolder WithBondNumber(string bondNumber)
        {
            Salary.BondNumber = bondNumber;
            return this;
        }

        public IBasicSalaryHolder WithFileNumber(string fileNumber)
        {
            Salary.FileNumber = fileNumber;
            return this;
        }

        public IAdvancePremiumInsideHolder WithBasicSalary(decimal basicSalary)
        {
            Salary.BasicSalary = basicSalary;
            return this;
        }

        public IAdvancePremiumOutsideHolder WithAdvancePremiumInside(decimal advancePremiumInside)
        {
            Salary.AdvancePremiumInside = advancePremiumInside;
            return this;
        }

        public ISanctionHolder WithAdvancePremiumOutside(decimal advancePremiumOutside)
        {
            Salary.AdvancePremiumOutside = advancePremiumOutside;
            return this;
        }

        public IAccumulatedValueHolder WithSanction(decimal sanction)
        {
            Salary.Sanction = sanction;
            return this;
}
        public IRewindValueHolder WithAccumulatedValue(decimal accumulatedValue)
        {
            Salary.AccumulatedValue = accumulatedValue; ;
            return this;
        }
        public ISalaryPremiumHolder WithRewindValue(decimal rewindValue)
        {
            Salary.RewindValue = rewindValue; ;
            return this;
        }
        public IAdvancePaymentDetailsHolder WithSalaryPremium(Employee employee)
        {
            foreach (var premium in employee.Premiums)
            {
                Salary.SalaryPremiums.Add(new SalaryPremium()
                {
                    PremiumId = premium.PremiumId,
                    Premium = premium.Premium,
                    Salary = Salary,
                    Value = premium.Value,
                    IsAdvansePremmium = premium.Premium?.ISAdvancePremmium ?? 0,
                    IsTemporary = premium.Premium?.IsTemporary ?? 0,
                });
            }
            return this;
        }
        public IsickVacationHolder WithIAdvancePaymentDetailsHolder(Employee employee)
        {
            if(employee.AdvancePayments!=null)
            foreach (var premium in employee.AdvancePayments)
            {
                Salary.AdvancePaymentDetails.Add(new AdvancePaymentDetails()
                {
                   AdvancePaymentId= premium.AdvancePaymentId,
                    Salary = Salary,
                    Value = premium.RestValue,
                    IsTemporary= premium.Premium?.IsTemporary??0,
                    IsFrozen = premium.Premium?.IsFrozen ?? 0,
                    MonthDate= Salary.MonthDate,
                });
            }
            return this;
        }

        public IsickLeaveHolder WithsickVacation(decimal sickVacation)
        {
            Salary.SickVacationValue = sickVacation; 
            return this;
        }
        public IsolidarityFundHolder WithsickLeave(decimal sickLeave)
        {
            Salary.SickLeaveValue = sickLeave;
            return this;
        }
        public IsubsistenceHolder WithsolidarityFund(decimal solidarityFund)
        {
            Salary.SolidarityFundValue = solidarityFund;
            return this;
        }
        public IcompanyShareHolder Withsubsistence(decimal subsistence)
        {
            Salary.SubsistenceValue = subsistence;
            return this;
        }
        public IemployeeShareHolder WithcompanyShare(decimal companyShare)
        {
            Salary.CompanyShareValue = companyShare;
            return this;
        }
        public IsafeShareHolder WithemployeeShare(decimal employeeShare)
        {
            Salary.EmployeeShareValue = employeeShare;
            return this;
        }
        public IsubjectSalaryHolder WithsafeShare(decimal safeShare)
        {
            Salary.SafeShareValue = safeShare;
            return this;
        }
        public IstampTaxHolder WithsubjectSalary(decimal subjectSalary)
        {
            Salary.SubjectSalaryValue = subjectSalary;
            return this;
        }
        public IjihadTaxHolder WithstampTax(decimal stampTax)
        {
            Salary.StampTaxValue = stampTax;
            return this;
        }
        public ItotalDiscountHolder WithjihadTax(decimal jihadTax)
        {
            Salary.JihadTaxValue = jihadTax;
            return this;
        }
        public IincomeTaxHolder WithtotalDiscount(decimal totalDiscount)
        {
            Salary.TotalDiscountValue = totalDiscount;
            return this;
        }
        public IexemptionTaxHolder WithincomeTax(decimal incomeTax)
        {
            Salary.IncomeTaxValue = incomeTax;
            return this;
        }
        public InetSalaryHolder WithexemptionTax(decimal exemptionTax)
        {
            Salary.ExemptionTaxValue = exemptionTax;
            return this;
        }
        public ItotalSalaryHolder WithnetSalary(decimal netSalary)
        {
            Salary.NetSalaryValue = netSalary;
            return this;
        }
        public IextraWorkHolder WithtotalSalary(decimal totalSalary)
        {
            Salary.TotalSalaryValue = totalSalary;
            return this;
        }
        public IabsenceHolder WithextraWork(decimal extraWork)
        {
            Salary.ExtraWorkValue = extraWork;
            return this;
        }
        public IextraWorkVacationHolder Withabsence(decimal absence)
        {
            Salary.AbsenceValue = absence;
            return this;
        }
        public IfinalSalaryHolder WithextraWorkVacationy(decimal extraWorkVacation)
        {
            Salary.ExtraWorkVacationValue = extraWorkVacation;
            return this;
        }
        public IrewardValueHolder WithfinalSalary(decimal finalSalary)
        {
            Salary.FinalSalaryValue = finalSalary;
            return this;
        }
        public IAlimonyValueHolder WithrewardValue(decimal rewardValue)
        {
            Salary.Reward = rewardValue;
            return this;
        }
        public IClampExtraValueHolder  WithalimonyValue(decimal alimonyValue)
        {
            Salary.AlimonyValue  = alimonyValue;
            return this;
        }

        public IBuild WithClampExtraValue(decimal clampExtraValue)
        {
            Salary.ClampExtraValue = clampExtraValue;
            return this;
        }
        public Salary Biuld()
        {
            Salary.IsClose = true;
            return Salary;
        }
    }
}