
namespace Almotkaml.HR.Reports
{
    public class CertificateOfLastPayment
    {

      public int EmployeeId { get; set; } // رصيد الاجازات
      public string EmployeeName { get; set; }
      public int LeaveRemaining { get; set; } // المتبقي من رصيد الاجازة
      public decimal BasicSalary { get; set; }
      public decimal ExtraWork { get; set; }
      public decimal Reward { get; set; }
      public decimal TotalSalary { get; set; }
      public string MonthDate { get; set; }
      public string CenterName { get; set; }
      public string SecurityNumber { get; set; }
      public string FinancialNumber { get; set; }//الرقم المالي
      public string BondNumber { get; set; }
      public string Degree { get; set; }
      public string Bouns { get; set; }
      public string Tafkeet { get; set; }
      public string BankName { get; set; }
      public string BankBranchName { get; set; }
      public string EndServicesDate { get; set; }
      public string NextExtraDate { get; set; }
    }
   
}
