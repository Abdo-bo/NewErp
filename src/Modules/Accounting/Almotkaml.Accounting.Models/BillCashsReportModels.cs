using System.Collections.Generic;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Models
{
    public class BillCashReportModel
    {
        public IEnumerable<BillCashReportGridRow> BillCashReportGrid { get; set; } = new HashSet<BillCashReportGridRow>();

    }

    public class BillCashReportGridRow
    {
        public long BillCashId { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public string ToAccountingManualName { get; set; }
        public string ToAccountingManualNumber { get; set; }
        public IEnumerable<BillCashDetailGridRow> DetailGrid { get; set; } = new HashSet<BillCashDetailGridRow>();
    }

    public class BillCashDetailGridRow
    {
        public string AuthorizationNumber { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public string ExchangeRateLyd() => ExchangeRate.ToLyd();
        public string Notes { get; set; }
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLyd();
        public string CostCenterName { get; set; }
        public string FromAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }
    }
}
