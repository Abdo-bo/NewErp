namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedGovernmentCustodyDetail : Deletable
    {
        public long DeletedGovernmentCustodyDetailId { get; private set; }
        public long GovernmentCustodyDetailId { get; set; }
        public long GovernmentCustodyId { get; set; }
        public int? AuthorizationId { get; set; }
        public int DebtAccountId { get; set; }
        public bool IsReconciled { get; set; }
        public string Note { get; set; }
        public decimal Value { get; set; }
    }
}