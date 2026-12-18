using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class SaleInvoiceExtensions
    {
        public static IEnumerable<ClosedSaleInvoiceBillGridRow> ToClosedSaleGrid(this IEnumerable<SaleInvoice> SaleInvoice)
            => SaleInvoice.Select(b => new ClosedSaleInvoiceBillGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                SaleInvoiceId = b.saleinvoiceId,
                ToAccountingManualName = b.CreditAccount?.GetNumberWithName(),
                FromAccountingManualName = b.DebtAccount?.GetNumberWithName(),
                IsDeported = b.Entry.IsDeported,
                Note = b.Note,
                Value = b.Value,
                Exchangee_Rate = b.Exchangee_Rate
            });
        public static IEnumerable<SaleInvoiceGridRow> ToGrid(this IEnumerable<SaleInvoice> SaleInvoices)
            => SaleInvoices.Select(b => new SaleInvoiceGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                saleinvoiceId = b.saleinvoiceId,
                Note = b.Note,
                ToAccountingManualName = b.CreditAccount?.GetNumberWithName(),
                FromAccountingManualName = b.DebtAccount?.GetNumberWithName(),
                Exchangee_Rate = b.Exchangee_Rate,
                Value = b.Value,
            });
             public static IEnumerable<SaleDetailsGridRow> ToGrid2(this IEnumerable<SaleInvoice> SaleInvoices)
            => SaleInvoices.Select(b => new SaleDetailsGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                Note = b.Note,
                ToAccountingManualName = b.CreditAccount?.GetNumberWithName(),
                FromAccountingManualName = b.DebtAccount?.GetNumberWithName(),
                ExchangeRate = b.Exchangee_Rate??1,
                Value = b.Value,
            });
        //public static IEnumerable<BillReportGridRow> ToReportGrid(this IEnumerable<SaleInvoice> SaleInvoices)
        //    => SaleInvoices.Select(b => new BillReportGridRow()
        //    {
        //        Number = b.Number,
        //        Date = b.Date.FormatToString(),
        //        BillId = b.SaleInvoiceId,
        //        Receiver = b.Receiver,
        //        ToAccountingManualName = b.ToAccountingManual?.Name,
        //        ToAccountingManualNumber = b.ToAccountingManual?.Number,
        //    });

    }
}