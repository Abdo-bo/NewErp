namespace Almotkaml.Accounting.Models
{
    public class HomeModel
    {
        public int BillCashes { get; set; }
        public int BillBonds { get; set; }
        public int ReceiptCashes { get; set; }
        public int ReceiptBonds { get; set; }
        public int Custodies { get; set; }
        public int ManualEntries { get; set; }
        public int AutoEntries { get; set; }
        public int UnReconciliated { get; set; }
        // add by ali alhrebade
        public int adminApproval { get; set; }
        public int referencesApproval { get; set; }
        public int treasuryApproval { get; set; }
        /// add by ali alhbade 20-10-2019

        public bool GovernmentBill_AdminApproval { get; set; }         // اعتماد الادارة صلاحية 
        public bool GovernmentBill_ReferencesApproval { get; set; }    // صلاحية اعتماد المراجع
        public bool GovernmentBill_TreasuryApproval { get; set; }      // اعتماد الخزينة صلاحية
        ///
    }
}