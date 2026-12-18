using Almotkaml.Extensions;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Models
{
    public class ReceiptCashReportModel
    {
        public IEnumerable<ReceiptCashReportGridRow> ReceiptCashReportGrid { get; set; } = new HashSet<ReceiptCashReportGridRow>();

    }
    public class ReceiptCashReportGridRow
    {
        public long ReceiptCashId { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public string FromAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }

        public IEnumerable<ReceiptCashDetailGridRow> DetailGrid { get; set; } = new HashSet<ReceiptCashDetailGridRow>();
    }

    public class ReceiptCashDetailGridRow
    {
        public string AuthorizationNumber { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public string ExchangeRateLyd() => ExchangeRate.ToLyd();
        public string Notes { get; set; }
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLyd();
        public string CostCenterName { get; set; }
        public string ToAccountingManualName { get; set; }
        public string ToAccountingManualNumber { get; set; }

    }
}
