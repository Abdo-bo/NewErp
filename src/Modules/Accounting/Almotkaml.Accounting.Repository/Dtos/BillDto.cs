using Almotkaml.Accounting.Domain;
using System;

namespace Almotkaml.Accounting.Repository.Dtos
{
    public class BillDto
    {
        public long BillId { get; set; }
        public string BondNumber { get; set; }
        public DocumentType Type { get; set; }
        public DateTime Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public object Bill { private get; set; }
        public BillCash AsCash() => Bill as BillCash;
        public BillBond AsBond() => Bill as BillBond;
    }
}