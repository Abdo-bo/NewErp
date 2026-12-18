using Almotkaml.Business;
using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IWorkTimePaperBusiness : ISimpleBusiness<WorkTimePaperModel, int> 
    {
    int GetWorkTimePaperDays(int year, int month, WorkTimePaperModel daysweek);
    }

}