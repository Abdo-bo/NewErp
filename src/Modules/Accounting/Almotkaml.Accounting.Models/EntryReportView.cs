namespace Almotkaml.Accounting.Models
{
    public class EntryReportView
    {
        public long AccountingManualId { get; set; }
        public long EntryDetailId { get; set; }
        public long SonAccountingLevelId { get; set; }
        public string SonName { get; set; }
        public string SonNumber { get; set; }
        public long FatherAccountingLevelId { get; set; }
        public string FatherName { get; set; }
        public string FatherNumber { get; set; }
        public long GrandFatherAccountingLevelId { get; set; }
        public string GrandFatherName { get; set; }
        public string GrandFatherNumber { get; set; }
        public decimal Credit { get; set; }
        public string CreditDirham { get; set; }
        public string CreditValue { get; set; }
        public decimal Debt { get; set; }
        public string DebtDirham { get; set; }
        public string DebtValue { get; set; }
        public string DocumentNumber { get; set; }
        public string Date { get; set; }
        public string Number { get; set; }
        public string Type { get; set; }
        public string Statement { get; set; }
        public string Name { get; set; }
        public long EntryId { get; set; }
        public int FatherType { get; set; }
        public int GrandFatherType { get; set; }
        public string Ledger { get; set; }
        public bool IsDeported { get; set; }
        public string Tafkeet { get; set; }
        public string AuthorizationNumber { get; set; }
        public string TotalAuthorizedAmount { get; set; }
        public string TotalAuthorizedAmountDirham { get; set; }
        public string TotalAuthorizationsToDate { get; set; }
        public string TotalAuthorizationsToDateDirham { get; set; }
        public string BalanceAfter { get; set; }
        public string BalanceAfterDirham { get; set; }
    }
}
