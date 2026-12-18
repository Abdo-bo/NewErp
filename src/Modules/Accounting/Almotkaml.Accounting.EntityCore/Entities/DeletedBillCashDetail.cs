namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedBillCashDetail : Deletable
    {
        public long DeletedBillCashDetailId { get; private set; }
        public long BillCashDetailId { get; set; }
        public long BillCashId { get; set; }
        public string AuthorizationNumber { get; set; }
        public int CostCenterId { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public int FromAccountingManualId { get; set; }
        public string Notes { get; set; }
        public decimal Value { get; set; }
    }
}