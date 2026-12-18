using System;

namespace Almotkaml.HR.Domain.HistorySubsendedFactory
{
    public class HistorySubsendedBuilder : ICalculationcaseHolder, IemployeShareaHolder, IjihadHolder, ITotalSalaryHolder
        , IFinalSalaryHolder, IsubjectHolder, ISolidarityFundBondHolder, IIncomeTaxHolder, 
     IHistorySubsendedNoteHolder, IiSCloseMessageHolder,
        IJoubNumberIdHolder , IISSubsendedHolder,INetSalrayHolder, IIsCloseHolder, IMonthDateHolder,
        IIsClipordHolder, IDateSubsendedHolder, IEmployeeIdHolder,ISalaryIDHolder,IStampTaxHolder,IBondNumberHolder, IBuild
    {
        
        internal HistorySubsendedBuilder() { }
        private HistorySubsended HistorySubsended { get; } = new HistorySubsended();


        public IemployeShareaHolder WithCalculationcase(Calculationcase Calculationcase)
        {
            HistorySubsended.Calculationcase = Calculationcase;
            return this;
        }


        public IjihadHolder WithemployeSharea(decimal employeSharea)
        {
            HistorySubsended.EmployeSharea = employeSharea;
            return this;
        }

        public ITotalSalaryHolder Withjihad(decimal jihad)
        {
            HistorySubsended.jihad = jihad;
            return this;
        }


   

        public IsubjectHolder WithFinalSalary(decimal FinalSalary)
        {
            HistorySubsended.FinalSalary = FinalSalary;
            return this;
        }
        public ISolidarityFundBondHolder Withsubject(decimal subject)
        {
            HistorySubsended.subject = subject;
            return this;
        }
        public IIncomeTaxHolder WithSolidarityFundBond(decimal solidarityFundBond)
        {
            HistorySubsended.SolidarityFundBond = solidarityFundBond;
            return this;
        }
      



        public IHistorySubsendedNoteHolder WithIncomeTaxHolder(decimal incomeTax)
        {
            HistorySubsended.IncomTax = incomeTax;
            return this;
        }


        public IiSCloseMessageHolder WithHistorySubsendedNote(string HistorySubsendedNote)
        {
            HistorySubsended.HistorySubsendedNote = HistorySubsendedNote;
            return this;
        }
        public IJoubNumberIdHolder WithiSCloseMessage(string iSCloseMessage)
        {
            HistorySubsended.iSCloseMessage = iSCloseMessage;
            return this;
        }
        public IISSubsendedHolder WithJoubNumber(string JoubNumber)
        {
            HistorySubsended.JoubNumber = JoubNumber;
            return this;
        }
        public IIsCloseHolder WithISSubsended(bool ISSubsended)
        {
            HistorySubsended.ISSubsended = ISSubsended;
            return this;
        }
        public INetSalrayHolder WithIsClose(bool IsClose)
        {
            HistorySubsended.IsClose = IsClose;
            return this;
        }
        public IMonthDateHolder WithNetSalray(decimal NetSalray)
        {
            HistorySubsended.NetSalray = NetSalray;
            return this;
        }

        public IIsClipordHolder WithMonthDate(string MonthDate)
        {
            HistorySubsended.MonthDate = MonthDate;
            return this;
        }


        public IDateSubsendedHolder WithIsClipord(bool IsClipord)
        {
            HistorySubsended.IsClipord = IsClipord;
            return this;
        }
        public IEmployeeIdHolder WithDateSubsended(string DateSubsended)
        {
            HistorySubsended.DateSubsended = DateSubsended;
            return this;
        }


        public ISalaryIDHolder WithEmployeeId(int EmployeeId)
        {
            Check.NotNull(EmployeeId, nameof(EmployeeId));
            HistorySubsended.EmployeeId = EmployeeId;

            return this;
        }

        public ISalaryIDHolder WithEmployee(Employee employee)
        {
            Check.NotNull(employee, nameof(employee));

            HistorySubsended.Employee = employee;
            return this;
        }

        public IStampTaxHolder WithSalaryID(long SalaryId)
        {
            Check.NotNull(SalaryId, nameof(SalaryId));
           HistorySubsended.SalaryId = int.Parse(SalaryId.ToString());

            return this;
        }

        public IStampTaxHolder WithSalaryID(Salary Salary)
        {
            Check.NotNull(Salary, nameof(Salary));

            return this;
        }

        public IBondNumberHolder WithStampTax(decimal stampTax)
        {
            // Check.NotNull(Salary, nameof(Salary));
            HistorySubsended.StampTax = stampTax;
            return this;
        }
        public IBuild WithBondNumber(string bondNumber)
        {
            // Check.NotNull(Salary, nameof(Salary));
            HistorySubsended.BondNumber = bondNumber;
            return this;
        }
        public HistorySubsended Biuld()
        {
            return HistorySubsended;
        }

        public IFinalSalaryHolder WithTotalSalary(decimal totalSalary)
        {
            HistorySubsended.TotalSalray = totalSalary;
            return this;
        }

        public IHistorySubsendedNoteHolder WithIncomeTax(decimal incomeTax)
        {
            HistorySubsended.IncomTax = incomeTax;
            return this;
        }
       
    }

}