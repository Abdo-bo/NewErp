namespace Almotkaml.Accounting.Reports
{
    public class CustodySettlementReport
    {
        public string CustodyName { get; set; }
        public string Affiliate { get; set; }// التابع
        public int CustodySettlementNumber { get; set; }
        public int NumberDocuments { get; set; }
        public long CustodyNumber { get; set; }
        public string Description { get; set; }
        public decimal From { get; set; }
        public decimal To { get; set; }
        public decimal Balanc { get; set; }
        public string Date { get; set; }
        public string Tafqeet { get; set; }
        //add by ali alherbade 28-09-2019
        public string BondNumber { get; set; } // رقم الصك
        public long Number { get; set; }
        public string DateEntery { get; set; }
        public string AccountingManualName { get; set; }
        public string AccountingManualNumber { get; set; }
    }
}