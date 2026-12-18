using System.Collections.Generic;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Models
{
    public class ReceiptBondReportModel
    {
        public IEnumerable<ReceiptBondReportGridRow> ReceiptBondReportGrid { get; set; } = new HashSet<ReceiptBondReportGridRow>();

    }
    public class ReceiptBondReportGridRow
    {
        public long ReceiptBondId { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public string FromAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }

        public IEnumerable<ReceiptBondDetailGridRow> DetailGrid { get; set; } = new HashSet<ReceiptBondDetailGridRow>();
    }

    public class ReceiptBondDetailGridRow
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
