using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class ReceiptBondExtensions
    {
        public static IEnumerable<ClosedReceiptGridRow> ToClosedReceiptGrid(this IEnumerable<ReceiptBond> receiptBonds)
            => receiptBonds.Select(b => new ClosedReceiptGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                ReceiptId = b.ReceiptBondId,
                ToAccountingManualName = b.FromAccountingManual?.GetNumberWithName(),
                Type = PaymentMethod.Bond,
                IsDeported = b.Entry.IsDeported,
                Statement = b.Statement,
                TotalValue = b.ReceiptBondDetails.Sum(d => d.Net()),
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver
            });
        public static IEnumerable<ReceiptBondGridRow> ToGrid(this IEnumerable<ReceiptBond> receiptBonds)
            => receiptBonds.Select(b => new ReceiptBondGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                ReceiptId = b.ReceiptBondId,
                BondNumber = b.BondNumber,
                Receiver = b.Receiver,
                FromAccountingManualName = b.FromAccountingManual?.GetNumberWithName(),
                Statement = b.Statement,
                TotalValue = b.ReceiptBondDetails.Sum(d => d.Net()),
            });
        public static IEnumerable<ReceiptReportGridRow> ToReportGrid(this IEnumerable<ReceiptBond> receiptBonds)
            => receiptBonds.Select(b => new ReceiptReportGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                ReceiptId = b.ReceiptBondId,
                BondNumber = b.BondNumber,
                Receiver = b.Receiver,
                FromAccountingManualName = b.FromAccountingManual?.Name,
                FromAccountingManualNumber = b.FromAccountingManual?.Number
            });

        public static IEnumerable<ReceiptDetailsGridRow> ToGrid(this IEnumerable<ReceiptBondDetail> details)
            => details.Select(d => new ReceiptDetailsGridRow()
            {
                AuthorizationNumber = d.AuthorizationNumber,
                CostCenterName = d.CostCenter?.Name,
                DocumentNumber = d.DocumentNumber,
                ExchangeRate = d.ExchangeRate,
                ToAccountingManualName = d.ToAccountingManual?.Name,
                Notes = d.Notes,
                Value = d.Value,
                ReceiptDetailId = d.ReceiptBondDetailId,
                ToAccountingManualNumber = d.ToAccountingManual?.Number
            });
    }
}