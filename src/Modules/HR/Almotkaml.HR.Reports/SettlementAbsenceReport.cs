namespace Almotkaml.HR.Reports
{
    public class SettlementAbsenceReport
    {
        public string JobNumber { get; set; }
        public string Name { get; set; }
        public string Center { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string Unit { get; set; }
        public string NationalNumber { get; set; }
        public int DaysCount { get; set; }
        public decimal AbsenceValue { get; set; }
        public decimal SanctionValue { get; set; }
        public decimal SickVacationValue { get; set; }
        public decimal Value1 { get; set; }
        public decimal Value2 { get; set; }
        public decimal Value3 { get; set; }
    }
}