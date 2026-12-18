using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class CostCenterExtensions
    {
        public static IList<CostCenterListItem> ToList(this IEnumerable<CostCenter> costCenters)
            => costCenters.Select(c => new CostCenterListItem()
            {
                Name = c.Name,
                Code = c.Code,
                CostCenterId = c.CostCenterId
            }).ToList();
        public static IEnumerable<CostCenterGridRow> ToGrid(this IEnumerable<CostCenter> costCenters)
            => costCenters.Select(c => new CostCenterGridRow()
            {
                Name = c.Name,
                Code = c.Code,
                CostCenterId = c.CostCenterId
            });

    }
}