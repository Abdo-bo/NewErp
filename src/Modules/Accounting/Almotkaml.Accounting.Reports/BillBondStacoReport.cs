namespace Almotkaml.Accounting.Reports
{
    public class BillBondStacoReport
    {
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
        public string FromAccountingManualName { get; set; }
        public string ToAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }
        public string ToAccountingManualNumber { get; set; }
        public decimal Deduction { get; set; }

    }
}