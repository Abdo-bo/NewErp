namespace Almotkaml.Accounting.Models
{
    public class BankReconciliationReport
    {
        public string BankName { get; set; }
        public string DateTo { get; set; }
        public string BondNumber { get; set; }
        public decimal Debt { get; set; }
        public decimal Credit { get; set; }
        public string Date { get; set; }
        public string Statement { get; set; }
        public string Receiver { get; set; }
        public decimal Value => Debt + Credit; // one of them should be zero
    }
}
