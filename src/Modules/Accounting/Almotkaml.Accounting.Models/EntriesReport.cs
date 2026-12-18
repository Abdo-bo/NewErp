namespace Almotkaml.Accounting.Models
{
    public class EntriesReport
    {
        public string Date { get; set; }
        public long Number { get; set; }
        public string Statement { get; set; }
        public string Type { get; set; }
        public decimal Credit { get; set; }
        public decimal Debt { get; set; }
        public string BondNumber { get; set; }
        public string Receiver { get; set; }
        public string AuthorizationNumber { get; set; }
        public string DocumentNumber { get; set; }
        public string Notes { get; set; }
        public string CostCenterName { get; set; }
        public string AccountingManualNameSon { get; set; }
        public long AccountingManualNumberSon { get; set; }
        public string AccountingManualNameFather { get; set; }
        public long AccountingManualNumberFather { get; set; }
        public string AccountingManualNameGrandfather { get; set; }
        public long AccountingManualNumberGrandfather { get; set; }

    }
}
