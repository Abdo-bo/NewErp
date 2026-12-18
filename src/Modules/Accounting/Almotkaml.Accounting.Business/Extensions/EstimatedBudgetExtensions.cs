using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class EstimatedBudgetExtensions
    {
        public static IEnumerable<EstimatedBudgetGridRow> ToGrid(this IEnumerable<EstimatedBudget> estimatedBudgets)
            => estimatedBudgets.Select(b => new EstimatedBudgetGridRow()
            {
                Date = b.Date.FormatToString(),
                EstimatedBudgetId = b.EstimatedBudgetId,
                Title = b.Title
            });
    }
}