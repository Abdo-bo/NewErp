namespace Almotkaml.Accounting.Reports
{
    public class CanceledBondsTempReport
    {
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public string CancelDate { get; set; }
        public string Receiver { get; set; }
       
        public string Notes { get; set; }
        public decimal Value { get; set; }
      

    }
}