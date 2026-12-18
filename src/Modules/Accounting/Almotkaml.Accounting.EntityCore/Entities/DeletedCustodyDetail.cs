namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedCustodyDetail : Deletable
    {
        public long DeletedCustodyDetailId { get; private set; }
        public int CostCenterId { get; set; }
        public long CustodyDetailId { get; set; }
        public long CustodyId { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public int FromAccountingManualId { get; set; }
        public string Notes { get; set; }
        public decimal Value { get; set; }
    }
}