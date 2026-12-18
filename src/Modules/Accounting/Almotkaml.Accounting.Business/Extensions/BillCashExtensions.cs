using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class BillCashExtensions
    {
        public static IEnumerable<ClosedBillGridRow> ToClosedBillGrid(this IEnumerable<BillCash> billCash)
            => billCash.Select(b => new ClosedBillGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.BillCashId,
                ToAccountingManualName = b.ToAccountingManual?.GetNumberWithName(),
                Type = PaymentMethod.Cash,
                IsDeported = b.Entry.IsDeported,
                Statement = b.Statement,
                TotalValue = b.BillCashDetails.Sum(d => d.Net()),
                Receiver = b.Receiver
            });
        public static IEnumerable<BillCashGridRow> ToGrid(this IEnumerable<BillCash> billCashs)
            => billCashs.Select(b => new BillCashGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.BillCashId,
                Receiver = b.Receiver,
                ToAccountingManualName = b.ToAccountingManual?.GetNumberWithName(),
                Statement = b.Statement,
                TotalValue = b.BillCashDetails.Sum(d => d.Net()),
            });
        public static IEnumerable<BillReportGridRow> ToReportGrid(this IEnumerable<BillCash> billCashs)
            => billCashs.Select(b => new BillReportGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.BillCashId,
                Receiver = b.Receiver,
                ToAccountingManualName = b.ToAccountingManual?.Name,
                ToAccountingManualNumber = b.ToAccountingManual?.Number,
            });

        public static IEnumerable<BillDetailsGridRow> ToGrid(this IEnumerable<BillCashDetail> details)
            => details.Select(d => new BillDetailsGridRow()
            {
                AuthorizationNumber = d.AuthorizationNumber,
                CostCenterName = d.CostCenter?.Name,
                DocumentNumber = d.DocumentNumber,
                ExchangeRate = d.ExchangeRate,
                FromAccountingManualName = d.FromAccountingManual?.Name,
                FromAccountingManualNumber = d.FromAccountingManual?.Number,
                Notes = d.Notes,
                Value = d.Value,
                BillDetailId = d.BillCashDetailId,
                Deduction = d.Deduction
            });
    }
}