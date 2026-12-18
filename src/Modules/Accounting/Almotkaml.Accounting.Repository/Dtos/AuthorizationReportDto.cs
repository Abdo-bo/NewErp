using System;

namespace Almotkaml.Accounting.Repository.Dtos
{
    public class AuthorizationReportDto
    {
        public DateTime Date { get; set; }
        public string Statement { get; set; }
        public int? DocumentNumber { get; set; }
        public string AuthorizationNumber { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string OtherAuthorizationNumber { get; set; }
        public string OtherAccountName { get; set; }
        public string OtherAccountNumber { get; set; }
        public decimal Value { get; set; }
    }
}