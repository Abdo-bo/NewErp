using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class TransferHistoryExtensions
    {
        public static IEnumerable<TransferHistoryGridRow> ToGrid(this IEnumerable<TransferHistory> transferHistorys)
          => transferHistorys.Select(q => new TransferHistoryGridRow()
          {
              TransferHistoryId = q.TransferHistoryId,
              Date = q.Date.FormatToString(),
              EmployeeId = q.EmployeeId,
              EmployeeName = q.Employee?.GetFullName(),
              CenterId = q?.CenterId??0,
              CenterName=q?.Center?.Name ?? "",
              DepartmentId = q?.DepartmentId??0,
              DepartmentName = q?.Department.Name??"",
              DivisionId = q?.DivisionId??0,
              DivisionName = q.Division?.Name ?? "",
              PositionId = q?.PositionId??0,
              PositionName= q?.Position?.Name ?? "",
              UnitId = q?.UnitId??0,
              UnitName= q?.Unit?.Name ?? "",
          });
    }
}
