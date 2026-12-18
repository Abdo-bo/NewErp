namespace Almotkaml.Accounting.Models
{
    public class BanksAccountStatementReport
    {
        public decimal Credit { get; set; }
        public decimal Debt { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public string AuthorizationNumber { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Notes { get; set; }
        public decimal Value { get; set; }
        public string NameCostCenter { get; set; }
        public string AccountingManualName { get; set; }
        public string ToAccountingManualName { get; set; }
        public long AccountingManualNumber { get; set; }
        public long ToAccountingManualNumber { get; set; }
        public decimal Balance { get; set; }
    }
}
