using Almotkaml.Extensions;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Models
{
    public class BillBondReportModel
    {
        public IEnumerable<BillBondReportGridRow> BillBondReportGrid { get; set; } = new HashSet<BillBondReportGridRow>();
    }

    public class BillBondReportGridRow
    {
        public long BillBondId { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public string ToAccountingManualName { get; set; }
        public string ToAccountingManualNumber { get; set; }
        public IEnumerable<BillBondDetailGridRow> DetailGrid { get; set; } = new HashSet<BillBondDetailGridRow>();
    }

    public class BillBondDetailGridRow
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
        public decimal Deduction { get; set; }

    }
}
