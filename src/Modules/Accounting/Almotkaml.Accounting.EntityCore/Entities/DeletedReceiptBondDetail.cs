namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedReceiptBondDetail : Deletable
    {
        public long DeletedReceiptBondDetailId { get; private set; }
        public long ReceiptBondDetailId { get; set; }
        public long ReceiptBondId { get; set; }
        public string AuthorizationNumber { get; set; }
        public int CostCenterId { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public int ToAccountingManualId { get; set; }
        public string Notes { get; set; }
        public decimal Value { get; set; }
    }
}