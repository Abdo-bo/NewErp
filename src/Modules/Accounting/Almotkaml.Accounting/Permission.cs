using Almotkaml.Accounting.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public class Permission : Notify
    {
        public bool Authorization { get; set; }

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.BackUp))]
        public bool BackUp { get; set; }
        // add by ali alherbade 20-05-2019
        public bool CanceledBonds { get; set; }
        public bool Bond { get; set; }
        public bool CanceledBondsTemp { get; set; }
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Restore))]
        public bool Restore { get; set; }
        public bool Ledger { get; set; }
        public bool AccountingLevel { get; set; }
        public bool CompanyInfo { get; set; }

        public bool TrialBalance { get; set; }
        public bool CostCentersAccountStatement { get; set; }
        public bool EntriesAccountStatement { get; set; }
        public bool BankAndTreasuryAccountStatement { get; set; }
        public bool AuthorizationsAccountStatement { get; set; }
        public bool GovernmentAuthorizationsAccountStatement { get; set; }
        public bool GovernmentAuthorizationsBalance { get; set; }
        public bool FinalAccountStatement { get; set; }
        public bool IncomeStatement { get; set; }
        public bool Cashflowstatement { get; set; }
        public bool BalanceSheet { get; set; }
        public bool Setting { get; set; }
        public bool ClosingEntry { get; set; }
        public bool AccountingManual { get; set; }
        public bool BillBond { get; set; }
        public bool GovernmentSalariesBill { get; set; }
        public bool GovernmentBill { get; set; }
        public bool GovernmentCustody { get; set; }
        public bool Custody { get; set; }
        public bool ReceiptBond { get; set; }
        public bool BillCash { get; set; }
        public bool ReceiptCash { get; set; }
        public bool User { get; set; }
        public bool UserGroup { get; set; }
        public bool DeportedEntry { get; set; }
        public bool EntryReport { get; set; }
        public bool CostCenter { get; set; }
        public bool BankReconciliation { get; set; }
        public bool BankReconciliationReport { get; set; }
        public bool ClosedCustody { get; set; }
        public bool ClosedSaleInvoice { get; set; }
        public bool ClosedBill { get; set; }
        public bool ClosedReceipt { get; set; }
        public bool ExternalEntry { get; set; }
        public bool ManualEntry { get; set; }
        public bool ReceiptReport { get; set; }
        public bool BillReport { get; set; }
        public bool EstimatedBudget { get; set; }
        public bool AssetGroup { get; set; }
        public bool Asset { get; set; }
        public bool AssetReport { get; set; }
        public bool UserActivity { get; set; }
        public bool FiscalYear { get; set; }
        public bool AuthorizationTransfer { get; set; }
        public bool PastSuspendedBond { get; set; }
        public bool Revenues { get; set; }
        public bool EarnsAndLosses { get; set; }
        public bool CustodiesAccountStatement { get; set; }
        public bool Archive { get; set; }
        public bool SaleInvoice { get; set; }
        public IList<int> Years { get; set; } = new List<int>();
    }
}
