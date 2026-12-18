using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class ReceiptCashExtensions
    {
        public static IEnumerable<ClosedReceiptGridRow> ToClosedReceiptGrid(this IEnumerable<ReceiptCash> receiptCash)
            => receiptCash.Select(b => new ClosedReceiptGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                ReceiptId = b.ReceiptCashId,
                ToAccountingManualName = b.FromAccountingManual?.GetNumberWithName(),
                Type = PaymentMethod.Cash,
                IsDeported = b.Entry.IsDeported,
                Statement = b.Statement,
                TotalValue = b.ReceiptCashDetails.Sum(d => d.Net()),
                Receiver = b.Receiver
            });
        public static IEnumerable<ReceiptCashGridRow> ToGrid(this IEnumerable<ReceiptCash> receiptCashs)
            => receiptCashs.Select(b => new ReceiptCashGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                ReceiptId = b.ReceiptCashId,
                Receiver = b.Receiver,
                FromAccountingManualName = b.FromAccountingManual?.GetNumberWithName(),
                Statement = b.Statement,
                TotalValue = b.ReceiptCashDetails.Sum(d => d.Net()),
            });
        public static IEnumerable<ReceiptReportGridRow> ToReportGrid(this IEnumerable<ReceiptCash> receiptCashs)
            => receiptCashs.Select(b => new ReceiptReportGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                ReceiptId = b.ReceiptCashId,
                Receiver = b.Receiver,
                FromAccountingManualName = b.FromAccountingManual?.GetNumberWithName(),
            });

        public static IEnumerable<ReceiptDetailsGridRow> ToGrid(this IEnumerable<ReceiptCashDetail> details)
            => details.Select(d => new ReceiptDetailsGridRow()
            {
                AuthorizationNumber = d.AuthorizationNumber,
                CostCenterName = d.CostCenter?.Name,
                DocumentNumber = d.DocumentNumber,
                ExchangeRate = d.ExchangeRate,
                ToAccountingManualName = d.ToAccountingManual?.Name,
                Notes = d.Notes,
                Value = d.Value,
                ReceiptDetailId = d.ReceiptCashDetailId,
                ToAccountingManualNumber = d.ToAccountingManual?.Number,
                BondNumberStaco = d.BondNumberStaco,
                OtherStaco = d.OtherStaco,
                BankSupplyNumberStaco = d.BankSupplyNumberStaco,
                BankNameStaco = d.BankNameStaco,
                ThatAboutStaco = d.ThatAboutStaco,
                AccountNumberStaco = d.AccountNumberStaco,
                AccountNumberListStaco = d.AccountNumberListStaco
            });
    }
}