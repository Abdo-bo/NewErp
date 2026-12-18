using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Mvc.Library
{
    public static class MvcExtensions
    {
        public static IEnumerable<BankReconciliationReport> ToReport(
            this IEnumerable<BankReconciliationReportGridRow> grid, BankReconciliationFormModel model)
            => grid.Select(d => new BankReconciliationReport()
            {
                DateTo = model.DateTo,
                Date = d.Date,
                BondNumber = d.BondNumber,
                BankName = model.AccountingManualList.FirstOrDefault(a => a.AccountingManualId == model.BankAccountId)?.NameAndNumber,
                Credit = 0,
                Debt = d.Value,
                Receiver = d.Receiver,
                Statement = d.Statement
            });
    }
}