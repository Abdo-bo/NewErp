using System.Collections.Generic;

namespace Almotkaml.Accounting.Models
{
    public class EstimatedBudgetReportModel
    {
        public IEnumerable<EstimatedBudgetReportGridRow> Grid { get; set; } = new HashSet<EstimatedBudgetReportGridRow>();
        public int EstimatedBudgetId { get; set; }
        public string Title { get; set; }
    }

    public class EstimatedBudgetReportGridRow
    {
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Field5 { get; set; }
        public string Field6 { get; set; }
        public string Field7 { get; set; }
        public string Field8 { get; set; }
        public string Field9 { get; set; }
        public string Field10 { get; set; }
    }
}