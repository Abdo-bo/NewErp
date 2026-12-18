namespace Almotkaml.Accounting.Reports
{
    public class CanceledBondsReport
    {
        public int CanceledID { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public string CancelDate { get; set; }
        public int BankAccountId { get; set; }
        public string BankAccountName { get; set; }
        public string UserName { get; set; }
        public string Receiver { get; set; } // اسم الجهة 
        public decimal Value { get; set; }  // القيمة
        public string Note { get; set; }
        //

    }
}