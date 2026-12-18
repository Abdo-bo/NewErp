using System;

namespace Almotkaml.Accounting.Repository.Dtos
{
    public class CanceledBondSearchDto
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string BondNumber { get; set; }
        public int? BankAccountId { get; set; }
    }
}