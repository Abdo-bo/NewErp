using System;

namespace Almotkaml.Accounting.Domain
{
    public class AccountStatement
    {
        public string DocumentNumber { get; set; }
        public decimal TotalDebt { get; set; }
        public decimal TotalCredit { get; set; }
        public DateTime Date { get; set; }
        public string AccountingManualName { get; set; }
        public string AccountingManualNumber { get; set; }
        public string RelatedAccountName { get; set; }
        public string RelatedAccountNumber { get; set; }
        public string CostCenterName { get; set; }
        public decimal Value { get; set; }
        public decimal ExchangeRate { get; set; }
        public string AuthorizationNumber { get; set; }
        public string Notes { get; set; }
        public string Description { get; set; }
        public long Number { get; set; }
        public string BondNumber { get; set; }
    }
}