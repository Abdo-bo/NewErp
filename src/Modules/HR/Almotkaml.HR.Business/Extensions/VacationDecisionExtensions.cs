using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class VacationDecisionExtensions
    {

        public static IEnumerable<VacationDecisionGridRow> ToGrid(this IEnumerable<VacationDecision> vacationDecisions)
           => vacationDecisions.Select(s => new VacationDecisionGridRow()
           {
               VacationDecisionId = s.VacationDecisionId,
               Days = s.CountDays ?? 0,
               DecisionNumber = s.DecisionNumber,
               DecisionDate = s.DecisionDate.FormatToString(),          
           });
    }
}
