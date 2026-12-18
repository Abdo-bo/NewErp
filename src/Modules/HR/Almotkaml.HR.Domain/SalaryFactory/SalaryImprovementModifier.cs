using Almotkaml.HR.Domain;
using System;

namespace Almotkaml.HR.Domain.SalaryFactory
{
    public class SalaryImprovementModifier
    {
        internal SalaryImprovementModifier(SalaryImprovement salaryImprovement)
        {
            SalaryImprovement = salaryImprovement;
        }

       
        private SalaryImprovement SalaryImprovement { get; }

        public SalaryImprovementModifier BasicSalary(decimal  basicSalary)
        {
            SalaryImprovement.BasicSalary = basicSalary;
            return this;
        }
        public SalaryImprovementModifier Sanction(decimal sanction)
        {
            SalaryImprovement.Sanction = sanction;
            return this;
        }
        public SalaryImprovementModifier AccumulatedValue(decimal accumulatedValue)
        {
            SalaryImprovement.AccumulatedValue  = accumulatedValue;
            return this;
        }
        public SalaryImprovementModifier RewindValue(decimal rewindValue)
        {
            SalaryImprovement.RewindValue  = rewindValue;
            return this;
        }
        public SalaryImprovementModifier tadawel(decimal tadawel)
        {
            SalaryImprovement.Tadawel = tadawel;
            return this;
        }
        public SalaryImprovementModifier sickVacation(decimal sickVacation)
        {
            SalaryImprovement.SickVacationValue = sickVacation;
            return this;
        }
        public SalaryImprovementModifier sickLeave(decimal sickLeave)
        {
            SalaryImprovement.SickLeaveValue = sickLeave;
            return this;
        }
        public SalaryImprovementModifier solidarityFund(decimal solidarityFund)
        {
            SalaryImprovement.SolidarityFundValue = solidarityFund;
            return this;
        }
        public SalaryImprovementModifier subsistence(decimal subsistence)
        {
            SalaryImprovement.SubsistenceValue = subsistence;
            return this;
        }
        public SalaryImprovementModifier companyShare(decimal companyShare)
        {
            SalaryImprovement.CompanyShareValue = companyShare;
            return this;
        }
        public SalaryImprovementModifier employeeShare(decimal employeeShare)
        {
            SalaryImprovement.EmployeeShareValue = employeeShare;
            return this;
        }
        public SalaryImprovementModifier safeShare(decimal safeShare)
        {
            SalaryImprovement.SafeShareValue = safeShare;
            return this;
        }
        public SalaryImprovementModifier subjectSalary(decimal subjectSalary)
        {
            SalaryImprovement.SubjectSalaryValue = subjectSalary;
            return this;
        }
        public SalaryImprovementModifier stampTax(decimal stampTax)
        {
            SalaryImprovement.StampTaxValue = stampTax;
            return this;
        }
        public SalaryImprovementModifier jihadTax(decimal jihadTax)
        {
            SalaryImprovement.JihadTaxValue  = jihadTax;
            return this;
        }
        public SalaryImprovementModifier totalDiscount(decimal totalDiscount)
        {
            SalaryImprovement.TotalDiscountValue = totalDiscount;
            return this;
        }
        public SalaryImprovementModifier incomeTax(decimal incomeTax)
        {
            SalaryImprovement.IncomeTaxValue = incomeTax;
            return this;
        }
        public SalaryImprovementModifier exemptionTax(decimal exemptionTax)
        {
            SalaryImprovement.ExemptionTaxValue = exemptionTax;
            return this;
        }
        public SalaryImprovementModifier netSalary(decimal netSalary)
        {
            SalaryImprovement.NetSalaryValue  = netSalary;
            return this;
        }
        public SalaryImprovementModifier totalSalary(decimal totalSalary)
        {
            SalaryImprovement.TotalSalaryValue  = totalSalary;
            return this;
        }
        public SalaryImprovementModifier extraWork(decimal extraWork)
        {
            SalaryImprovement.ExtraWorkValue  = extraWork;
            return this;
        }
        public SalaryImprovementModifier absence(decimal absence)
        {
            SalaryImprovement.AbsenceValue = absence;
            return this;
        }
        public SalaryImprovementModifier extraWorkVacation(decimal extraWorkVacation)
        {
            SalaryImprovement.ExtraWorkVacationValue = extraWorkVacation;
            return this;
        }
        public SalaryImprovementModifier finalSalary(decimal finalSalary)
        {
            SalaryImprovement.FinalSalaryValue = finalSalary;
            return this;
        }
        public SalaryImprovementModifier rewardValue(decimal rewardValue)
        {
            SalaryImprovement.Reward  = rewardValue;
            return this;
        }
        public SalaryImprovementModifier alimonyValue(decimal alimonyValue)
        {
            SalaryImprovement.AlimonyValue = alimonyValue;
            return this;
        }
        public SalaryImprovementModifier IsImportExcel(bool isImportExcel)
        {
            SalaryImprovement.IsImportExcel = isImportExcel;
            return this;
        }

        public SalaryImprovementModifier IsRealSalary(bool isRealSalary)
        {
            SalaryImprovement.IsRealSalary = isRealSalary;
            return this;
        }
        public SalaryImprovementModifier ClampExtraValue(decimal  clampExtraValue)
        {
            SalaryImprovement.ClampExtraValue = clampExtraValue;
            return this;
        }
        public SalaryImprovementModifier PremiumBounList(string premiumBounList)
        {
            SalaryImprovement.PremiumBounList =premiumBounList;
            return this;
        }
        public SalaryImprovementModifier PremiumDiscountList(string premiumDiscountList)
        {
            SalaryImprovement.PremiumDiscountList = premiumDiscountList;
            return this;
        }
        public SalaryImprovement Confirm()
        {
            return SalaryImprovement;
        }
    }


}