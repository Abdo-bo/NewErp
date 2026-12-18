using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class FiscalYearExtensions
    {
        public static IEnumerable<FiscalYearGridRow> ToGrid(this IEnumerable<FiscalYear> fiscalYears)
            => fiscalYears.Select(f => new FiscalYearGridRow()
            {
                Year = f.Year,
                IsClosed = f.IsClosed,
                FiscalYearId = f.FiscalYearId
            });

        public static IEnumerable<int> ToYearList(this IEnumerable<FiscalYear> fiscalYears)
            => fiscalYears.Select(f => f.Year);
    }
}