namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedBillBondDetail : Deletable
    {
        public long DeletedBillBondDetailId { get; private set; }
        public long BillBondDetailId { get; set; }
        public long BillBondId { get; set; }
        public string AuthorizationNumber { get; set; }
        public int CostCenterId { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public int FromAccountingManualId { get; set; }
        public string Notes { get; set; }
        public decimal Value { get; set; }
    }
}