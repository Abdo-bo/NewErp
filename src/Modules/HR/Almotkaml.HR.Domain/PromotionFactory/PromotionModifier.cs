using System;

namespace Almotkaml.HR.Domain.PromotionFactory
{
    public class PromotionModifier
    {
        internal PromotionModifier(Promotion promotion)
        {
            Promotion = promotion;
        }
        private Promotion Promotion { get; }

        public PromotionModifier Degree(int? degree)
        {
            Promotion.Degree = degree;
            return this;
        }

        public PromotionModifier PromotionStatus(PromotionStatus promotionStatus)
        {
            Promotion.PromotionStatus = promotionStatus;
            return this;
        }

        public PromotionModifier DecisionNumber(string decisionNumber)
        {
            Promotion.DecisionNumber = decisionNumber;
            return this;
        }

        public PromotionModifier DecisionDate(DateTime decisionDate)
        {
            Promotion.DecisionDate = decisionDate;
            return this;
        }

        public PromotionModifier Note(string note)
        {
            Promotion.Note = note;
            return this;
        }
        public PromotionModifier JobId(int? jobId)
        {
            Promotion.JobId = jobId;
            return this;
        }
        public PromotionModifier Bouns(int? bouns)
        {
            Promotion.Bouns = bouns;
            return this;
        }
        public PromotionModifier EmployeeId(int employeeId)
        {
            Promotion.EmployeeId = employeeId;
            return this;
        }

        public Promotion Confirm()
        {
            return Promotion;
        }
    }


}