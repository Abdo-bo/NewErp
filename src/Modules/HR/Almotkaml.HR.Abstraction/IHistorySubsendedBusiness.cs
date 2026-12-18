using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IHistorySubsendedBusiness
    {
        HistorySubsendedModel Index();
        HistorySubsendedModel Index(HistorySubsendedModel model);
        void Refresh(HistorySubsendedModel model);
       // void Refresh(HistorySubsendedModel model);
        HistorySubsendedModel Find(int id);
       
        bool Save(int id, HistorySubsendedModel model);
        HistorySubsendedModel EndedSalary();
        bool CloseMonth(HistorySubsendedModel model, long suspendedTrueSalaryId, string suspendedNote);
        bool Close(HistorySubsendedModel model);
    }
}