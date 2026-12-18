namespace Almotkaml.Accounting.Domain
{
    public class CashflowstatementDetail
    {
        public int CashflowstatementDetailId { get; private set; }
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Field5 { get; set; }
        public string Field6 { get; set; }
        public string Field7 { get; set; }
        public string Field8 { get; set; }
        public string Field9 { get; set; }
        public string Field10 { get; set; }
        public bool Rule1 { get; set; }
        public bool Rule2 { get; set; }
        public bool Rule3 { get; set; }
        public bool Rule4 { get; set; }
        public bool Rule5 { get; set; }
        public bool Rule6 { get; set; }
        public bool Rule7 { get; set; }
        public bool Rule8 { get; set; }
        public bool Rule9 { get; set; }
        public bool Rule10 { get; set; }
        public int? CostCenterId1 { get; set; }
        //public CostCenter CostCenter1 { get; set; }
        //public int? CostCenterId2 { get; set; }
        //public CostCenter CostCenter2 { get; set; }
        //public int? CostCenterId3 { get; set; }
        //public CostCenter CostCenter3 { get; set; }
        //public int? CostCenterId4 { get; set; }
        //public CostCenter CostCenter4 { get; set; }
        //public int? CostCenterId5 { get; set; }
        //public CostCenter CostCenter5 { get; set; }
        //public int? CostCenterId6 { get; set; }
        //public CostCenter CostCenter6 { get; set; }
        //public int? CostCenterId7 { get; set; }
        //public CostCenter CostCenter7 { get; set; }
        //public int? CostCenterId8 { get; set; }
        //public CostCenter CostCenter8 { get; set; }
        //public int? CostCenterId9 { get; set; }
        //public CostCenter CostCenter9 { get; set; }
        //public int? CostCenterId10 { get; set; }
        //public CostCenter CostCenter10 { get; set; }
        public int CashflowstatementId { get; internal set; }
        public Cashflowstatement Cashflowstatement { get; internal set; }
    }
}