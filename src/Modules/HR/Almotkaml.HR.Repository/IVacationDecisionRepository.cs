using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface IVacationDecisionRepository : IRepository<VacationDecision>
    {
        IEnumerable<VacationDecision> GetVacationDecisionWithEmployee(int EmployeeId);
        IEnumerable<VacationDecision> GetVacationDecisionWithEmployee();
        bool VacationDecisionExisted(int EmployeeId);
        VacationDecision FindEmployee(int id);
    }
}