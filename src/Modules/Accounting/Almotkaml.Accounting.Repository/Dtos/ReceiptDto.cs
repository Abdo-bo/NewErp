using System;
using Almotkaml.Accounting.Domain;

namespace Almotkaml.Accounting.Repository.Dtos
{
    public class ReceiptDto
    {
        public long ReceiptId { get; set; }
        public string BondNumber { get; set; }
        public DocumentType Type { get; set; }
        public DateTime Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public object Receipt { private get; set; }
        public ReceiptCash AsCash() => Receipt as ReceiptCash;
        public ReceiptBond AsBond() => Receipt as ReceiptBond;
    }
}