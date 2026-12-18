namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedReceiptCashDetail : Deletable
    {
        public long DeletedReceiptCashDetailId { get; private set; }
        public long ReceiptCashDetailId { get; set; }
        public long ReceiptCashId { get; set; }
        public string AuthorizationNumber { get; set; }
        public int CostCenterId { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public int ToAccountingManualId { get; set; }
        public string Notes { get; set; }
        public decimal Value { get; set; }
    }
}