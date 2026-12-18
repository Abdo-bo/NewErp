using Almotkaml.HR.Domain;
using System;

namespace Almotkaml.HR.Domain.PromotionFactory
{
    public class PromotionBuilder : IDegreeHolder, IPromotionStatusHolder, IDecisionNumberHolder, IDecisionDateHolder
        , INoteHolder, IBounsHolder, IJobIdHolder, IEmployeeIdHolder,IPromotionSetteingIdIdHolder, IsDefaultHolder, IBuild
    {

        internal PromotionBuilder() { }
        private Promotion Promotion { get; } = new Promotion();


        public IPromotionStatusHolder WithDegree(int? degree)
        {
            Promotion.Degree = degree;
            return this;
        }
        public IDecisionNumberHolder WithPromotionStatus(PromotionStatus promotionStatus)
        {
            Promotion.PromotionStatus = promotionStatus;
            return this;
        }

        public IDecisionDateHolder WithDecisionNumber(string decisionNumber)
        {
            Promotion.DecisionNumber = decisionNumber;
            return this;
        }

        public INoteHolder WithDecisionDate(DateTime decisionDate)
        {
            Promotion.DecisionDate = decisionDate;
            return this;
        }

        public IBounsHolder WithNote(string note)
        {
            Promotion.Note = note;
            return this;
        }
        public IJobIdHolder WithBouns(int? bouns)
        {
            Promotion.Bouns = bouns;
            return this;
        }
        public IEmployeeIdHolder WithJobId(int? jobId)
        {
            //Check.MoreThanZero(jobId, nameof(jobId));
            Promotion.JobId = jobId;
            return this;
        }
        public IEmployeeIdHolder WithJob(Job job)
        {
            Check.NotNull(job, nameof(job));
            Promotion.JobId = job.JobId;
            Promotion.Job = job;
            return this;
        }

    
        public IPromotionSetteingIdIdHolder WithEmployeeId(int employeeId)
        {
            Check.MoreThanZero(employeeId, nameof(employeeId));
            Promotion.EmployeeId = employeeId;
            return this;
        }

     
        public IPromotionSetteingIdIdHolder WithEmployee(Employee employee)
        {
            Check.NotNull(employee, nameof(employee));
            Promotion.EmployeeId = employee.EmployeeId;
            Promotion.Employee = employee;
            return this;
        }
        public IsDefaultHolder WithPromotionSetteing(PromotionSetting promotionSetting)

        {
            Check.NotNull(promotionSetting, nameof(promotionSetting));
            Promotion.PromotionSettingID = promotionSetting.PromotionSettingId;
            Promotion.PromotionSetting = promotionSetting;
            return this;
        }
        public IsDefaultHolder WithPromotionSetteingId(int PromotionSettingId)
        {
            Check.MoreThanZero(PromotionSettingId, nameof(PromotionSettingId));
            Promotion.PromotionSettingID = PromotionSettingId;
            return this;
        }
        public IBuild WithIsDefault(bool isDefault)
        {          
            Promotion.IsDefault = isDefault;
            return this;
        }
        public Promotion Biuld()
        {
            return Promotion;
        }

  
    }

}