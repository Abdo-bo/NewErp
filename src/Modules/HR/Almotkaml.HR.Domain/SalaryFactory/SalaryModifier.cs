using Almotkaml.HR.Domain;
using System;

namespace Almotkaml.HR.Domain.SalaryFactory
{
    public class SalaryModifier
    {
        private HistorySubsended historySubsended;

        internal SalaryModifier(Salary Salar)
        {
            Salary = Salar;
        }

        public SalaryModifier(HistorySubsended historySubsended)
        {
            this.historySubsended = historySubsended;
        }

        private Salary Salary { get; }

        public SalaryModifier IsClose(bool isclose)
        {
            Salary.IsClose = isclose;
            return this;
        }
        public SalaryModifier IsClose(Salary Salar, bool isclose)
        {
            Salar.IsClose = isclose;
            return this;
        }
        //Edit 18-2-2021
        public SalaryModifier SuspendedNote(string  suspendedNote)
        {
            Salary.SuspendedNote = suspendedNote;
            return this;
        }
        public SalaryModifier BasicSalary(decimal  basicSalary)
        {
            Salary.BasicSalary = basicSalary;
            return this;
        }
        public SalaryModifier Sanction(decimal sanction)
        {
            Salary.Sanction = sanction;
            return this;
        }
        public SalaryModifier AccumulatedValue(decimal accumulatedValue)
        {
            Salary.AccumulatedValue  = accumulatedValue;
            return this;
        }
        public SalaryModifier RewindValue(decimal rewindValue)
        {
            Salary.RewindValue  = rewindValue;
            return this;
        }
        public SalaryModifier tadawel(decimal tadawel)
        {
            Salary.tadawel = tadawel;
            return this;
        }
        public SalaryModifier sickVacation(decimal sickVacation)
        {
            Salary.SickVacationValue = sickVacation;
            return this;
        }
        public SalaryModifier sickLeave(decimal sickLeave)
        {
            Salary.SickLeaveValue = sickLeave;
            return this;
        }
        public SalaryModifier solidarityFund(decimal solidarityFund)
        {
            Salary.SolidarityFundValue = solidarityFund;
            return this;
        }
        public SalaryModifier subsistence(decimal subsistence)
        {
            Salary.SubsistenceValue = subsistence;
            return this;
        }
        public SalaryModifier companyShare(decimal companyShare)
        {
            Salary.CompanyShareValue = companyShare;
            return this;
        }
        public SalaryModifier employeeShare(decimal employeeShare)
        {
            Salary.EmployeeShareValue = employeeShare;
            return this;
        }
        public SalaryModifier safeShare(decimal safeShare)
        {
            Salary.SafeShareValue = safeShare;
            return this;
        }
        public SalaryModifier subjectSalary(decimal subjectSalary)
        {
            Salary.SubjectSalaryValue = subjectSalary;
            return this;
        }
        public SalaryModifier stampTax(decimal stampTax)
        {
            Salary.StampTaxValue = stampTax;
            return this;
        }
        public SalaryModifier jihadTax(decimal jihadTax)
        {
            Salary.JihadTaxValue  = jihadTax;
            return this;
        }
        public SalaryModifier totalDiscount(decimal totalDiscount)
        {
            Salary.TotalDiscountValue = totalDiscount;
            return this;
        }
        public SalaryModifier incomeTax(decimal incomeTax)
        {
            Salary.IncomeTaxValue = incomeTax;
            return this;
        }
        public SalaryModifier exemptionTax(decimal exemptionTax)
        {
            Salary.ExemptionTaxValue = exemptionTax;
            return this;
        }
        public SalaryModifier netSalary(decimal netSalary)
        {
            Salary.NetSalaryValue  = netSalary;
            return this;
        }
        public SalaryModifier totalSalary(decimal totalSalary)
        {
            Salary.TotalSalaryValue  = totalSalary;
            return this;
        }
        public SalaryModifier extraWork(decimal extraWork)
        {
            Salary.ExtraWorkValue  = extraWork;
            return this;
        }
        public SalaryModifier absence(decimal absence)
        {
            Salary.AbsenceValue = absence;
            return this;
        }
        public SalaryModifier extraWorkVacation(decimal extraWorkVacation)
        {
            Salary.ExtraWorkVacationValue = extraWorkVacation;
            return this;
        }
        public SalaryModifier finalSalary(decimal finalSalary)
        {
            Salary.FinalSalaryValue = finalSalary;
            return this;
        }
        public SalaryModifier rewardValue(decimal rewardValue)
        {
            Salary.Reward  = rewardValue;
            return this;
        }
        public SalaryModifier alimonyValue(decimal alimonyValue)
        {
            Salary.AlimonyValue = alimonyValue;
            return this;
        }
        public SalaryModifier IsImportExcel(bool isImportExcel)
        {
            Salary.IsImportExcel = isImportExcel;
            return this;
        }

        public SalaryModifier IsRealSalary(bool isRealSalary)
        {
            Salary.IsRealSalary = isRealSalary;
            return this;
        }
        public SalaryModifier ClampExtraValue(decimal  clampExtraValue)
        {
            Salary.ClampExtraValue = clampExtraValue;
            return this;
        }

        public Salary Confirm()
        {
            return Salary;
        }
    }


}