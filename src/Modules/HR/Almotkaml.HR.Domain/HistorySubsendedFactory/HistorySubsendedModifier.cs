using System;

namespace Almotkaml.HR.Domain.HistorySubsendedFactory
{
    public class HistorySubsendedModifier
    {
        internal HistorySubsendedModifier(HistorySubsended historySubsended)
        {
            HistorySubsended = historySubsended;
        }
        private HistorySubsended HistorySubsended { get; }
        public HistorySubsendedModifier Calculationcase(Calculationcase calculationcase)
        {
            HistorySubsended.Calculationcase = calculationcase;
            return this;
        }

        public HistorySubsendedModifier EmployeSharea(decimal employeSharea)
        {
            HistorySubsended.EmployeSharea = employeSharea;
            return this;
        }

        public HistorySubsendedModifier Jihad(decimal jihad)
        {
            HistorySubsended.jihad = jihad;
            return this;
        }

        public HistorySubsendedModifier Total(decimal total)
        {
            HistorySubsended.TotalSalray = total;
            return this;
        }

        public HistorySubsendedModifier FinalSalary(decimal finalSalary)
        {
            HistorySubsended.FinalSalary = finalSalary;
            return this;
        }
        public HistorySubsendedModifier subject(decimal Subject)
        {
            HistorySubsended.subject = Subject;
            return this;
        }

        public HistorySubsendedModifier SolidarityFundBondNumber(decimal solidarityFundBondNumber)
        {
            HistorySubsended.SolidarityFundBond = solidarityFundBondNumber;
            return this;
        }


        public HistorySubsendedModifier IncomTax(decimal incomTax)
        {
            HistorySubsended.IncomTax = incomTax;
            return this;
        }
        public HistorySubsendedModifier StampTax(decimal stampTax)
        {
            HistorySubsended.StampTax = stampTax;
            return this;
        }
        public HistorySubsendedModifier BondNumber(string bondNumber)
        {
            HistorySubsended.BondNumber = bondNumber;
            return this;
        }
        public HistorySubsendedModifier HistorySubsendedID(int historySubsendedID)
        {
            HistorySubsended.HistorySubsendedId = historySubsendedID;
            return this;
        }

        public HistorySubsendedModifier HistorySubsendedNote(string historySubsendedNote)
        {
            HistorySubsended.HistorySubsendedNote = historySubsendedNote;
            return this;
        }

        public HistorySubsendedModifier iSCloseMessage(string ISCloseMessage)
        {
            HistorySubsended.iSCloseMessage = ISCloseMessage;
            return this;
        }
        public HistorySubsendedModifier JoubNumber(string joubNumber)
        {
            HistorySubsended.JoubNumber = joubNumber;
            return this;
        }


        public HistorySubsendedModifier ISSubsended(bool iSSubsended)
        {
            HistorySubsended.ISSubsended = iSSubsended;
            return this;
        }


        public HistorySubsendedModifier IsClose(bool isClose)
        {
            HistorySubsended.IsClose = isClose;
            return this;
        }

        public HistorySubsendedModifier NetSalray(decimal netSalray)
        {
            HistorySubsended.NetSalray = netSalray;
            return this;
        }

        public HistorySubsendedModifier MonthDate(string monthDate)
        {
            HistorySubsended.MonthDate = monthDate;
            return this;
        }

        public HistorySubsendedModifier IsClipord(bool isClipord)
        {
            HistorySubsended.IsClipord = isClipord;
            return this;
        }

        public HistorySubsendedModifier DateSubsended(string dateSubsended)
        {
            HistorySubsended.DateSubsended = dateSubsended;
            return this;
        }

        public HistorySubsendedModifier SalaryID(long salaryId)
        {
          //  HistorySubsended.SalaryId = salaryId;
            return this;
        }

        public HistorySubsendedModifier Salary(Salary salary)
        {
         //   HistorySubsended.Salary = salary;
            return this;
        }

        public HistorySubsendedModifier EmployeeId(int employeeId)
        {
            HistorySubsended.EmployeeId = employeeId;
            return this;
        }
        public HistorySubsendedModifier Employee(Employee employee)
        {
            HistorySubsended.Employee = employee;
            return this;
        }
        public HistorySubsended Confirm()
        {
            return HistorySubsended;
        }
    }


}