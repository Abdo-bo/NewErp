using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class ExtraWorkExtensions
    {
        public static IEnumerable<ExtraWorkGridRow> ToGrid(this IEnumerable<Extrawork> extraworks)
          => extraworks.Select(a => new ExtraWorkGridRow()
          {
              ExtraworkId = a.ExtraworkId,
              EmployeeName = a.Employee?.GetFullName(),
              HoursCount = a.HoursCount,
              DecisionNumber = a.DecisionNumber,
              Date = a.Date.ToString ("yyyy/MM/dd"),
              DateFrom = a.DateFrom.ToString("yyyy/MM/dd"),
              DateTo = a.DateTo.ToString("yyyy/MM/dd")
          });
    }
}
