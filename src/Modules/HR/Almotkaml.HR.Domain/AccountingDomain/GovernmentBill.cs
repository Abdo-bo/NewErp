using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Domain.AccountingDomain
{
    public class GovernmentBill
    {

        public long GovernmentBillId { get;  set; }
        public string Receiver { get;  set; }
        public long Number { get;  set; }// رقم اذن الصرف
        public string BillNumberAsString { get; set; } //رقم اذن الصرف مثال 8-1 الشهر وترقيم تلقائي
        public string Statement { get;  set; }
        public DateTime Date { get;  set; }
        public long? BondNumber { get;  set; }// رقم الصك
        public DateTime? BondDate { get; set; }// تاريخ الصك
        public decimal? StampTax { get; set; }// ضريبة الدمغة 
        public int? StampTaxAccountId { get;  set; }
        public AccountingManual StampTaxAccount { get;  set; }
        public PaymentMethod PaymentMethod { get;  set; }
        public bool IsClosed { get;  set; }
        public long? EntryId { get;  set; }
        public int RecordNumber { get;  set; }
        public int FundBook { get;  set; }
        public string FundBookAsString { get;  set; } //رقم الخزانة مثال 8-1 الشهر وترقيم تلقائي
        public int? AuthorizationId { get;  set; }
        public int CostCenterId { get;  set; }
        public AccountingManual CreditAccount { get;  set; }
        public int CreditAccountId { get;  set; }
        public decimal Value { get;  set; }
        public int? ExtraDebtAccountId { get;  set; }
        public AccountingManual ExtraDebtAccount { get;  set; }
        public decimal? ExtraValue { get;  set; }
        public decimal? TotalExtraValue => (ExtraValue ??0) + (StampTax??0);
        public decimal TotalValue => Value - (TotalExtraValue ?? 0);
        public int DebtAccountId { get;  set; }
        public AccountingManual DebtAccount { get;  set; }
        public bool IsReconciled { get;  set; }
        public bool DebtAccountIsReconciled { get;  set; }
        public string DebtBondNumber { get;  set; }
        public ApprovementType AdminApproval { get; set; }         // اعتماد الادارة
        public ApprovementType ReferencesApproval { get; set; }    // اعتماد المراجع
        public ApprovementType TreasuryApproval { get; set; }      // اعتماد الخزينة
        public string RejectedReason { get; set; }                  // سبب الرفض
        //public decimal Exchangee_Rate { get; set; }
        public int _CreatedBy { get; set; }
        public int _ModifiedBy { get; set; }
        public DateTime? _DateCreated { get; set; }
        public DateTime? _DateModified { get; set; }
        public bool IsSalariesBill { get; set; }
        public ICollection<GovernmentBillDetail> GovernmentBillDetails { get; } = new HashSet<GovernmentBillDetail>();
        public void AddDetails(GovernmentBillDetail governmentBillDetail)
        {
            GovernmentBillDetails.Add(new GovernmentBillDetail()
            {
                GovernmentBillId = governmentBillDetail.GovernmentBillId,
                Value = governmentBillDetail.Value,
                DebtAccountId = governmentBillDetail.DebtAccountId,
                Statement = governmentBillDetail.Statement,//تفاصيل إذن الصرف
                ExtraDebtAccountId = governmentBillDetail?.ExtraDebtAccountId ?? 0,
            });
        }
    }
}
