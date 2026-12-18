using System;

namespace Almotkaml.HR.Reports
{
    public class JobHistory
    {
        public string Note { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string BirthDate { get; set; }
        public string DecisionDate { get; set; }
        public string DecisionNumber { get; set; }
        public int? JobId { get; set; }
        public string JobName { get; set; }
        public PromotionStatus PromotionStatus { get; set; }
        public string Degree { get; set; }
        public string DegreeNow { get; set; }
        public int? Bouns { get; set; }
        public int LeaveRemaining { get; set; } // المتبقي من رصيد الاجازة
        public decimal BasicSalary { get; set; }
        public decimal ExtraWork { get; set; }
        public decimal Reward { get; set; }
        public decimal TotalSalary { get; set; }
        public DateTime MonthDate { get; set; }
        public string CenterName { get; set; }
        public string SecurityNumber { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string FinancialNumber { get; set; }//الرقم المالي
        public string BondNumber { get; set; }
        public string Tafkeet { get; set; }
        public string BankName { get; set; }
        public string BankBranchName { get; set; }
        public string EndServicesDate { get; set; }
        public string NextExtraDate { get; set; }
        public string causeOfEndService { get; set; }
        public string DesignationResolutionDate { get; set; }
    }
   
}
