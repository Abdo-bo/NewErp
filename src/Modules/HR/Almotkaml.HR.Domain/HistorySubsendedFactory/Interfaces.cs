using System;

namespace Almotkaml.HR.Domain.HistorySubsendedFactory
{
    public interface ICalculationcaseHolder
    {
        IemployeShareaHolder WithCalculationcase(Calculationcase Calculationcase);
    }
    public interface IemployeShareaHolder
    {
        IjihadHolder WithemployeSharea(decimal employeSharea);
    }
    public interface IjihadHolder
    {
        ITotalSalaryHolder Withjihad(decimal jihad);
    }
    public interface ITotalSalaryHolder
    {
        IFinalSalaryHolder WithTotalSalary(decimal totalSalary);
    }
    public interface IFinalSalaryHolder
    {
        IsubjectHolder WithFinalSalary(decimal FinalSalary);
    }
    public interface IsubjectHolder
    {
        ISolidarityFundBondHolder Withsubject(decimal subject);
    }
    public interface ISolidarityFundBondHolder
    {
        IIncomeTaxHolder WithSolidarityFundBond(decimal solidarityFundBond);
    }

    public interface IIncomeTaxHolder
    {
        IHistorySubsendedNoteHolder WithIncomeTax(decimal incomeTax);
    }
   
  
  
    public interface IHistorySubsendedNoteHolder
    {
        IiSCloseMessageHolder WithHistorySubsendedNote(string HistorySubsendedNote);
    }
    public interface IiSCloseMessageHolder
    {
        IJoubNumberIdHolder WithiSCloseMessage(string iSCloseMessage);
    }
   
    public interface IJoubNumberIdHolder
    {
        IISSubsendedHolder WithJoubNumber(string JoubNumber);
    }
  
    public interface IISSubsendedHolder
    {
        IIsCloseHolder WithISSubsended(bool ISSubsended);
    }
    public interface IIsCloseHolder
    {
        INetSalrayHolder WithIsClose(bool IsClose);
    }
    public interface INetSalrayHolder
    {
        IMonthDateHolder WithNetSalray(decimal NetSalray);
    }
    public interface IMonthDateHolder
    {
        IIsClipordHolder WithMonthDate(string MonthDate);
    }
    public interface IIsClipordHolder
    {
        IDateSubsendedHolder WithIsClipord(bool IsClipord);
    }
    public interface IDateSubsendedHolder
    {
        IEmployeeIdHolder WithDateSubsended(string DateSubsended);
    }
  public interface IEmployeeIdHolder
    {
        ISalaryIDHolder WithEmployeeId(int employeeId);
        ISalaryIDHolder WithEmployee(Employee employee);
       
    }


    public interface ISalaryIDHolder
    {
        IStampTaxHolder WithSalaryID(long SalaryId);
        IStampTaxHolder WithSalaryID(Salary Salary);
       
    }

    public interface IStampTaxHolder
    {
        IBondNumberHolder WithStampTax(decimal stampTax);
       

    }
    public interface IBondNumberHolder
    {
        IBuild WithBondNumber(string bondNumber);
       

    }




    public interface IBuild
    {
        HistorySubsended Biuld();
    }
}


// public interface IHistorySubsendedIDHolder
//    {
//        IHistorySubsendedNoteHolder WithHistorySubsendedID(int HistorySubsendedID);
//    }