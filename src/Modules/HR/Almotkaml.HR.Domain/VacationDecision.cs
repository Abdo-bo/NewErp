

using System;

namespace Almotkaml.HR.Domain
{
    public class VacationDecision
    {
     
        internal VacationDecision()
        {

        }
        public int VacationDecisionId { get; private set; }
        public int EmployeeId { get; internal set; }
        public Employee Employee { get; internal set; }
        public string Note { get; internal set; }
        public int? CountDays { get; internal set; }
        public string DecisionNumber { get; internal set; }
        public DateTime? DecisionDate { get; internal set; }

        public static VacationDecision New(string decisionNumber, DateTime decisionDate
            , int employeeId, int countDays, string note
           )
        {
            Check.MoreThanZero(employeeId, nameof(employeeId));
            var vacationDecision = new VacationDecision()
            {
                EmployeeId= employeeId,
                DecisionDate = decisionDate,
                DecisionNumber = decisionNumber,
                Note = note,
                CountDays = countDays,
            };
            return vacationDecision;
        }
        public void Modify(string decisionNumber, DateTime decisionDate,int countDays, string note)
        {         
            DecisionDate = decisionDate;
            DecisionNumber = decisionNumber;       
            Note = note;
            CountDays = countDays;
        }
        public void Modify(string decisionNumber, DateTime decisionDate, int countDays, string note,int employeeId,Employee employee)
        {
            DecisionDate = decisionDate;
            DecisionNumber = decisionNumber;
            Note = note;
            CountDays = countDays;
            EmployeeId = employeeId;
            Employee = employee;
        }
    }
}