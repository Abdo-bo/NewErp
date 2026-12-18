// ReSharper disable InconsistentNaming

using Almotkaml.Accounting.Resources;
using Almotkaml.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public class Notify
    {
        [Phrase(typeof(Notifications), nameof(Authorization_Create))]
        public bool Authorization_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(Authorization_Edit))]
        public bool Authorization_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(Authorization_Delete))]
        public bool Authorization_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(AccountingLevel_Create))]
        public bool AccountingLevel_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(AccountingLevel_Edit))]
        public bool AccountingLevel_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(AccountingLevel_Delete))]
        public bool AccountingLevel_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(CompanyInfo_Update))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Edit))]
        public bool CompanyInfo_Update { get; set; }


        [Phrase(typeof(Notifications), nameof(Setting_Update))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Edit))]
        public bool Setting_Update { get; set; }


        [Phrase(typeof(Notifications), nameof(ClosingEntry_Save))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Save))]
        public bool ClosingEntry_Save { get; set; }

        [Phrase(typeof(Notifications), nameof(AccountingManual_Create))]
        public bool AccountingManual_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(AccountingManual_Edit))]
        public bool AccountingManual_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(AccountingManual_EditYear))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditYear))]
        public bool AccountingManual_EditYear { get; set; }

        [Phrase(typeof(Notifications), nameof(AccountingManual_Delete))]
        public bool AccountingManual_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(BillBond_Create))]
        public bool BillBond_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(BillBond_Edit))]
        public bool BillBond_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(BillBond_Delete))]
        public bool BillBond_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(BillBond_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool BillBond_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(BillBond_EditDate))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditDate))]
        public bool BillBond_EditDate { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentSalariesBill_Delete))]
        public bool GovernmentSalariesBill_Delete { get; set; }


        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Approve))]
        [Phrase(typeof(Notifications), nameof(GovernmentSalariesBill_Approve))]
        public bool GovernmentSalariesBill_Approve { get; set; }

        // ali alherbade 6-5-2019 الغاء الترحيل
        [Phrase(typeof(Notifications), nameof(DeportedEntry_CanReDeport))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.CanReDeport))]
        public bool DeportedEntry_CanReDeport { get; set; }

        [Phrase(typeof(Notifications), nameof(BillBond_ChangeSequence))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.ChangeSequence))]
        public bool BillBond_ChangeSequence { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentBill_Create))]
        public bool GovernmentBill_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentBill_Edit))]
        public bool GovernmentBill_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentBill_Delete))]
        public bool GovernmentBill_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentBill_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool GovernmentBill_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentBill_EditDate))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditDate))]
        public bool GovernmentBill_EditDate { get; set; }

        // add by hitem

        [Phrase(typeof(Notifications), nameof(CanceledBond_Create))]
        public bool CanceledBond_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(CanceledBond_Edit))]
        public bool CanceledBond_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(CanceledBond_Delete))]
        public bool CanceledBond_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(CanceledBondsTemp_Create))]
        public bool CanceledBondsTemp_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(CanceledBondsTemp_Edit))]
        public bool CanceledBondsTemp_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(CanceledBondsTemp_Delete))]
        public bool CanceledBondsTemp_Delete { get; set; }
        [Phrase(typeof(Notifications), nameof(Bond_Create))]
        public bool Bond_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(Bond_Edit))]
        public bool Bond_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(Bond_Delete))]
        public bool Bond_Delete { get; set; }

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Approve))]
        [Phrase(typeof(Notifications), nameof(CanceledBondsTemp_Approve))]
        public bool CanceledBondsTemp_Approve { get; set; }

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        [Phrase(typeof(Notifications), nameof(CanceledBondsTemp_Close))]
        public bool CanceledBondsTemp_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentBill_ChangeSequence))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.ChangeSequence))]
        public bool GovernmentBill_ChangeSequence { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentCustody_Create))]
        public bool GovernmentCustody_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentCustody_Edit))]
        public bool GovernmentCustody_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentCustody_Delete))]
        public bool GovernmentCustody_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentCustody_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool GovernmentCustody_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(GovernmentCustody_EditDate))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditDate))]
        public bool GovernmentCustody_EditDate { get; set; }


        [Phrase(typeof(Notifications), nameof(GovernmentCustody_ChangeSequence))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.ChangeSequence))]
        public bool GovernmentCustody_ChangeSequence { get; set; }

        [Phrase(typeof(Notifications), nameof(Custody_Create))]
        public bool Custody_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(Custody_Edit))]
        public bool Custody_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(Custody_Delete))]
        public bool Custody_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(Custody_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool Custody_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(Custody_EditDate))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditDate))]
        public bool Custody_EditDate { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptBond_Create))]
        public bool ReceiptBond_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptBond_Edit))]
        public bool ReceiptBond_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptBond_Delete))]
        public bool ReceiptBond_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptBond_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool ReceiptBond_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptBond_EditDate))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditDate))]
        public bool ReceiptBond_EditDate { get; set; }

        [Phrase(typeof(Notifications), nameof(BillCash_Create))]
        public bool BillCash_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(BillCash_Edit))]
        public bool BillCash_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(BillCash_Delete))]
        public bool BillCash_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(BillCash_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool BillCash_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(SaleInvoice_Create))]
        public bool SaleInvoice_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(SaleInvoice_Edit))]
        public bool SaleInvoice_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(SaleInvoice_Delete))]
        public bool SaleInvoice_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(SaleInvoice_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool SaleInvoice_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(SaleInvoice_EditDate))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditDate))]
        public bool SaleInvoice_EditDate { get; set; }

        [Phrase(typeof(Notifications), nameof(BillCash_EditDate))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditDate))]
        public bool BillCash_EditDate { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptCash_Create))]
        public bool ReceiptCash_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptCash_Edit))]
        public bool ReceiptCash_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptCash_Delete))]
        public bool ReceiptCash_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptCash_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool ReceiptCash_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(ReceiptCash_EditDate))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.EditDate))]
        public bool ReceiptCash_EditDate { get; set; }

        [Phrase(typeof(Notifications), nameof(User_Create))]
        public bool User_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(User_Edit))]
        public bool User_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(User_Delete))]
        public bool User_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(UserGroup_Create))]
        public bool UserGroup_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(UserGroup_Edit))]
        public bool UserGroup_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(UserGroup_Delete))]
        public bool UserGroup_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(CostCenter_Create))]
        public bool CostCenter_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(CostCenter_Edit))]
        public bool CostCenter_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(CostCenter_Delete))]
        public bool CostCenter_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(BankReconciliation_Create))]
        public bool BankReconciliation_Create { get; set; }
        [Phrase(typeof(Notifications), nameof(BankReconciliation_Edit))]
        public bool BankReconciliation_Edit { get; set; }
        [Phrase(typeof(Notifications), nameof(BankReconciliation_Delete))]
        public bool BankReconciliation_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(BankReconciliation_Edit))]
        public bool BankReconciliationReport_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(ClosedCustody_Reopen))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Reopen))]
        public bool ClosedCustody_Reopen { get; set; }

        [Phrase(typeof(Notifications), nameof(ClosedCustody_Deport))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Deport))]
        public bool ClosedCustody_Deport { get; set; }

        [Phrase(typeof(Notifications), nameof(ClosedBill_Reopen))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Reopen))]
        public bool ClosedBill_Reopen { get; set; }

        [Phrase(typeof(Notifications), nameof(ClosedBill_Deport))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Deport))]
        public bool ClosedBill_Deport { get; set; }

        [Phrase(typeof(Notifications), nameof(ClosedReceipt_Reopen))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Reopen))]
        public bool ClosedReceipt_Reopen { get; set; }

        [Phrase(typeof(Notifications), nameof(ClosedReceipt_Deport))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Deport))]
        public bool ClosedReceipt_Deport { get; set; }

        [Phrase(typeof(Notifications), nameof(ExternalEntry_Deport))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Deport))]
        public bool ExternalEntry_Deport { get; set; }

        [Phrase(typeof(Notifications), nameof(ExternalEntry_Reopen))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Reopen))]
        public bool ExternalEntry_Reopen { get; set; }

        [Phrase(typeof(Notifications), nameof(ManualEntry_Create))]
        public bool ManualEntry_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(ManualEntry_Edit))]
        public bool ManualEntry_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(ManualEntry_Delete))]
        public bool ManualEntry_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(ManualEntry_Deport))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Deport))]
        public bool ManualEntry_Deport { get; set; }

        [Phrase(typeof(Notifications), nameof(ManualEntry_InsertNumber))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.InsertNumber))]
        public bool ManualEntry_InsertNumber { get; set; }

        [Phrase(typeof(Notifications), nameof(ManualEntry_ChangeSequence))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.ChangeSequence))]
        public bool ManualEntry_ChangeSequence { get; set; }

        [Phrase(typeof(Notifications), nameof(EstimatedBudget_Create))]
        public bool EstimatedBudget_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(EstimatedBudget_Edit))]
        public bool EstimatedBudget_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(EstimatedBudget_Delete))]
        public bool EstimatedBudget_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(Cashflowstatement_Create))]
        public bool Cashflowstatement_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(Cashflowstatement_Edit))]
        public bool Cashflowstatement_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(Cashflowstatement_Delete))]
        public bool Cashflowstatement_Delete { get; set; }


        [Phrase(typeof(Notifications), nameof(AssetGroup_Create))]
        public bool AssetGroup_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(AssetGroup_Edit))]
        public bool AssetGroup_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(AssetGroup_Delete))]
        public bool AssetGroup_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(Asset_Create))]
        public bool Asset_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(Asset_Edit))]
        public bool Asset_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(Asset_Delete))]
        public bool Asset_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(AssetReport_CreateEntry))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.CreateDepreciationEntry))]
        public bool AssetReport_CreateEntry { get; set; }

        [Phrase(typeof(Notifications), nameof(FiscalYear_Create))]
        public bool FiscalYear_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(FiscalYear_Delete))]
        public bool FiscalYear_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(FiscalYear_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.CloseYear))]
        public bool FiscalYear_Close { get; set; }

        [Phrase(typeof(Notifications), nameof(FiscalYear_Reopen))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.ReopenYear))]
        public bool FiscalYear_Reopen { get; set; }

        [Phrase(typeof(Notifications), nameof(AuthorizationTransfer_Create))]
        public bool AuthorizationTransfer_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(AuthorizationTransfer_Edit))]
        public bool AuthorizationTransfer_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(AuthorizationTransfer_Delete))]
        public bool AuthorizationTransfer_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(Revenues_Create))]
        public bool Revenues_Create { get; set; }

        [Phrase(typeof(Notifications), nameof(Revenues_Edit))]
        public bool Revenues_Edit { get; set; }

        [Phrase(typeof(Notifications), nameof(Revenues_Delete))]
        public bool Revenues_Delete { get; set; }

        [Phrase(typeof(Notifications), nameof(Revenues_Close))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Close))]
        public bool Revenues_Close { get; set; }
        /// <summary>
        /// add by ali alherbade 3-7-2019
        /// </summary>
        /// 
        [Phrase(typeof(Notifications), nameof(Notifications.BillBondApproval))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.GovernmentBill_AdminApproval))]
        public bool GovernmentBill_AdminApproval { get; set; }         // اعتماد الادارة صلاحية
        [Phrase(typeof(Notifications), nameof(Notifications.BillBondApproval))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.GovernmentBill_ReferencesApproval))]
        public bool GovernmentBill_ReferencesApproval { get; set; }    // صلاحية اعتماد المراجع
        [Phrase(typeof(Notifications), nameof(Notifications.BillBondApproval))]
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.GovernmentBill_TreasuryApproval))]
        public bool GovernmentBill_TreasuryApproval { get; set; }      // اعتماد الخزينة صلاحية

        ///

        public bool PastSuspendedBond_Create { get; set; }
        public bool PastSuspendedBond_Edit { get; set; }
        public bool PastSuspendedBond_Delete { get; set; }

    }
}