namespace Almotkaml.Accounting.EntityCore.Entities
{
    public class DeletedEntryDetail : Deletable
    {
        public long DeletedEntryDetailId { get; private set; }
        public long EntryDetailId { get; set; }
        public long EntryId { get; set; }
        public int AccountingManualId { get; set; }
        public int? CostCenterId { get; set; }
        public string CostCenterName { get; set; }
        public decimal Credit { get; set; }
        public decimal Debt { get; set; }
        public string DocumentNumber { get; set; }
        public string Notes { get; set; }
    }
}