using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class CustodyExtensions
    {
        public static IEnumerable<ClosedCustodyGridRow> ToClosedCustodyGrid(this IEnumerable<Custody> custody)
            => custody.Select(b => new ClosedCustodyGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                CustodyId = b.CustodyId,
                ToAccountingManualName = b.ToAccountingManual?.GetNumberWithName(),
                IsDeported = b.Entry.IsDeported,
                Statement = b.Statement,
                TotalValue = b.CustodyDetails.Sum(d => d.Net()),
            });

        public static IList<CustodyHistoryGridRow> ToHistoryGrid(this IEnumerable<Custody> custodies)
            => custodies.Select(c => new CustodyHistoryGridRow()
            {
                Number = c.Number,
                Date = c.Date.FormatToString(),
                CustodyId = c.CustodyId
            }).ToList();
        public static IEnumerable<CustodyGridRow> ToGrid(this IEnumerable<Custody> custodies)
            => custodies.Select(b => new CustodyGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                CustodyId = b.CustodyId,
                ToAccountingManualName = b.ToAccountingManual?.GetNumberWithName(),
                Statement = b.Statement,
                TotalValue = b.CustodyDetails.Sum(d => d.Net()),
            });
        public static IEnumerable<CustodyReportGridRow> ToReportGrid(this IEnumerable<Custody> custodies)
            => custodies.Select(b => new CustodyReportGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                CustodyId = b.CustodyId,
                ToAccountingManualName = b.ToAccountingManual?.Name,
                ToAccountingManualNumber = b.ToAccountingManual?.Number
            });

        public static IEnumerable<CustodyDetailGridRow> ToGrid(this IEnumerable<CustodyDetail> details)
            => details.Select(d => new CustodyDetailGridRow()
            {
                CostCenterName = d.CostCenter?.Name,
                DocumentNumber = d.DocumentNumber,
                ExchangeRate = d.ExchangeRate,
                FromAccountingManualName = d.FromAccountingManual?.Name,
                FromAccountingManualNumber = d.FromAccountingManual?.Number,
                Notes = d.Notes,
                Value = d.Value,
                CustodyDetailId = d.CustodyDetailId
            });


        public static IEnumerable<ArchiveGridRow> ToArchiveGrid(this IEnumerable<Custody> custody)
            => custody.Select(b => new ArchiveGridRow()
            {
                DocID = b.CustodyId,
                Date = b.Date.FormatToString(),
                CreditAccountingManualName = b.ToAccountingManual?.Name,
                //DebtAccountingManualName = b.DebtAccount?.Name,
                EntryNumber = b.Number.ToString().Ellipsis(),
                Note = b.Statement,
                DocType = DocumentsType.Custodies,
            });
    }
}