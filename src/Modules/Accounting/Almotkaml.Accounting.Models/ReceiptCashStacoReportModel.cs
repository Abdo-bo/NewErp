using Almotkaml.Extensions;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Models
{
    public class ReceiptCashStacoReportModel
    {
        public IEnumerable<ReceiptCashReportStacoGridRow> ReceiptCashReportStacoGridR { get; set; }
            = new HashSet<ReceiptCashReportStacoGridRow>();

    }
    public class ReceiptCashReportStacoGridRow
    {
        public long ReceiptCashId { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public string FromAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }

        public IEnumerable<ReceiptCashStacoDetailGridRow> DetailGrid { get; set; }
            = new HashSet<ReceiptCashStacoDetailGridRow>();
    }

    public class ReceiptCashStacoDetailGridRow
    {
        public decimal ExchangeRate { get; set; }
        public string ExchangeRateLyd() => ExchangeRate.ToLyd();
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLyd();
        public string CostCenterName { get; set; }
        public string ToAccountingManualName { get; set; }
        public string ToAccountingManualNumber { get; set; }
        public string BondNumberStaco { get; set; }
        public string BankNameStaco { get; set; }
        public string AccountNumberStaco { get; set; }
        public string BankSupplyNumberStaco { get; set; }
        public string AccountNumberListStaco { get; set; }
        public string OtherStaco { get; set; }
        public string ThatAboutStaco { get; set; }

    }

}