using System;

namespace Almotkaml.HR.Domain.PromotionFactory
{
    public interface IDegreeHolder
    {
        IPromotionStatusHolder WithDegree(int? degree);
    }
    public interface IPromotionStatusHolder
    {
        IDecisionNumberHolder WithPromotionStatus(PromotionStatus promotionStatus);
    }
    public interface IDecisionNumberHolder
    {
        IDecisionDateHolder WithDecisionNumber(string decisionNumber);
    }
    public interface IDecisionDateHolder
    {
        INoteHolder WithDecisionDate(DateTime decisionDate);
    }
    public interface INoteHolder
    {
        IBounsHolder WithNote(string note);
    }
    public interface IBounsHolder
    {
        IJobIdHolder WithBouns(int? bouns);
    }
    public interface IJobIdHolder
    {
        IEmployeeIdHolder WithJobId(int? jobId);
        IEmployeeIdHolder WithJob(Job Job);
    }
    public interface IEmployeeIdHolder
    {
        IPromotionSetteingIdIdHolder WithEmployeeId(int employeeId);
        IPromotionSetteingIdIdHolder WithEmployee(Employee employee);
    }
    public interface IPromotionSetteingIdIdHolder
    {
        IsDefaultHolder WithPromotionSetteingId(int promotionSetteingIdId);
        IsDefaultHolder WithPromotionSetteing(PromotionSetting promotionSetting);
    }
    public interface IsDefaultHolder
    {
        IBuild WithIsDefault(bool isDefault);
     
    }
    
    public interface IBuild
    {
        Promotion Biuld();
    }
}