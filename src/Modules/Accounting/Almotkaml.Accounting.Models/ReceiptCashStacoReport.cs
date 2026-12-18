namespace Almotkaml.Accounting.Models
{
    public class ReceiptCashStacoReport
    {
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Value { get; set; }
        public string NameCostCenter { get; set; }
        public string FromAccountingManualName { get; set; }
        public string ToAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }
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