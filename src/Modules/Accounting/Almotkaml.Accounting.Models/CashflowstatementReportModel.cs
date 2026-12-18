using System.Collections.Generic;

namespace Almotkaml.Accounting.Models
{
    public class CashflowstatementReportModel
    {
        public IEnumerable<CashflowstatementReportGridRow> Grid { get; set; } = new HashSet<CashflowstatementReportGridRow>();
        public int CashflowstatementId { get; set; }
        public string Title { get; set; }
    }

    public class CashflowstatementReportGridRow
    {
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Date { get; set; }
     
    }
}