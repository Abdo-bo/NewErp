namespace Almotkaml.Accounting.Models
{
    public class AccountStatementReport
    {
        public string DocumentNumber { get; set; }
        public decimal Debt { get; set; }
        public decimal Credit { get; set; }
        public string Date { get; set; }
        public string AccountingManualName { get; set; }
        public string AccountingManualNumber { get; set; }
        public string CostCenterName { get; set; }
        public decimal Value { get; set; }
        public decimal ExchangeRate { get; set; }
        public string AuthorizationNumber { get; set; }
        public string Notes { get; set; }
        public string Description { get; set; }
        public long Number { get; set; }
        public string BondNumber { get; set; }
        public decimal Balance { get; set; }
        public string ToAccountingManualName { get; set; }
        public string ToAccountingManualNumber { get; set; }

        public decimal BalanceTransfer { get; set; }
    }
}