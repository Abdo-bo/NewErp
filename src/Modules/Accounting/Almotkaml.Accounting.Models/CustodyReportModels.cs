using System.Collections.Generic;

namespace Almotkaml.Accounting.Models
{
    public class CustodyReportModel
    {
        public IEnumerable<CustodyReportGridRow> CustodyReportGrid { get; set; } = new HashSet<CustodyReportGridRow>();

    }

    public class CustodyReportGridRow
    {
        public long CustodyId { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string ToAccountingManualName { get; set; }
        public string ToAccountingManualNumber { get; set; }
        public IEnumerable<CustodyDetailGridRow> DetailGrid { get; set; } = new HashSet<CustodyDetailGridRow>();
    }
}
