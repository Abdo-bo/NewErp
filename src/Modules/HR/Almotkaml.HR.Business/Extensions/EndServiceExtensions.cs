using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class EndServiceExtensions
    {
        public static IList<EndServicesGridRow> ToGrid(this IEnumerable<EndServices> endServiceses)
          => endServiceses.Select(d => new EndServicesGridRow()
          {

              EndServicesId = d.EndServicesId,
              EmployeeName = d.Employee?.GetFullName(),
              CauseOfEndService = d.CauseOfEndService,
              DecisionDate = d.DecisionDate.ToString("yyyy/MM/dd"),
              Cause = d?.Cause??"",
              DecisionNumber = d.DecisionNumber,
              Center =d?.Employee?.JobInfo?.Center?.Name ?? "",
              Name =d?.Employee?.GetFullName() ?? "",
              NationalNumber =d?.Employee?.NationalNumber ?? "",
              Unit =d?.Employee?.JobInfo?.Unit?.Name ?? "",
              Division =d?.Employee?.JobInfo?.Division?.Name ?? "",
              Department =d?.Employee?.JobInfo?.Department?.Name ?? "",
              JobNumber =d?.Employee?.JobInfo?. JobNumber.ToString()??"" ,
              TransferredTo=d?.TransferredTo??"",
              Qualification =d?.Employee?.Qualifications?.LastOrDefault()?.QualificationType?.Name ?? "",
              JobTiTle =d?.Employee?.JobInfo?.Job?.Name ?? "",
              JobClass =d?.Employee?.JobInfo?.Job?.Name ?? "",

          }).ToList();
    }
}
