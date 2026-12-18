using Almotkaml.HR.Domain.AccountigDomain.GovernmentBillDetailSalaryFactory;
using Almotkaml.HR.Domain.AccountingDomain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class GovernmentBillSalary
    {
        public static GovernmentBillSalary New(string billTitle, int? authorizationId, int creditAccountId, int  debtAccountId,int  number, PaymentMethod paymentMethod,
                      string  billNumberAsString , DateTime bondDate,int bondNumber,int costCenterId , DateTime Date, bool debtAccountIsReconciled, int? entryId ,
           decimal?  extraValue , decimal Value,   int extraDebtAccountId ,int fundBook, string fundBookAsString, bool isClosed, bool isReconciled,
           string receiver,int recordNumber , int  stampTax ,int? stampTaxAccountId ,string  statement , string debtBondNumber,ApprovementType adminApproval,
           ApprovementType referencesApproval,ApprovementType treasuryApproval ,string rejectedReason, decimal exchangee_Rate,
           bool deport, DateTime monthDate)
        {
           
            var governmentBillSalary = new GovernmentBillSalary()
            {
                AuthorizationId = authorizationId ?? 0,
                CreditAccountId= creditAccountId,
                DebtAccountId= debtAccountId,
                Number= number,
                PaymentMethod= paymentMethod,
                BillNumberAsString= billNumberAsString,
                BondDate= bondDate,
                BondNumber= bondNumber,
                CostCenterId= costCenterId,
                Date=Date,
                DebtAccountIsReconciled= debtAccountIsReconciled,
                EntryId= entryId,
                ExtraValue = extraValue,
                Value= Value,
                ExtraDebtAccountId= extraDebtAccountId,
                FundBook= fundBook,
                FundBookAsString= fundBookAsString,
                IsClosed= isClosed,
                IsReconciled= isReconciled,
                Receiver= receiver,
                RecordNumber= recordNumber,
                StampTax= stampTax,
                StampTaxAccountId= stampTaxAccountId,
                Statement= statement,
                DebtBondNumber= debtBondNumber,
                AdminApproval= adminApproval,
                ReferencesApproval= referencesApproval,
                TreasuryApproval= treasuryApproval,
                RejectedReason= rejectedReason,
                Exchangee_Rate= exchangee_Rate,
                Deport= deport,
                BillTitle= billTitle,
                MonthDate= monthDate
            };
            return governmentBillSalary;
        }
        public static GovernmentBillSalary New(string billTitle, int creditAccountId, int debtAccountId, int number, DateTime Date,
            decimal Value, int fundBook, string fundBookAsString
           , string receiver, bool deport, DateTime monthDate)
        {

            var governmentBillSalary = new GovernmentBillSalary()
            {
                CreditAccountId = creditAccountId,
                DebtAccountId = debtAccountId,
                Number = number,
                Date = Date,
                Value = Value,
                FundBook = fundBook,
                FundBookAsString = fundBookAsString,
                Receiver = receiver,
                Deport = deport,
                BillTitle = billTitle,
                MonthDate = monthDate
            };
            return governmentBillSalary;
        }
        private GovernmentBillSalary() { }
        public GovernmentBillSalaryModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new GovernmentBillSalaryModifier(this);
        }
        public long GovernmentBillSalaryId { get;  set; }
        public string BillTitle { get; set; }
        public string Receiver { get; set; }
        public long Number { get; set; }// رقم اذن الصرف
        public string BillNumberAsString { get; set; } //رقم اذن الصرف مثال 8-1 الشهر وترقيم تلقائي
        public string Statement { get; set; }
        public DateTime Date { get; set; }
        public long? BondNumber { get; set; }// رقم الصك
        public DateTime? BondDate { get; set; }// تاريخ الصك
        [Column(TypeName = "decimal(18,3)")]
        public decimal? StampTax { get; set; }// ضريبة الدمغة 
        public int? StampTaxAccountId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public bool IsClosed { get; set; }
        public long? EntryId { get; set; }
        public int RecordNumber { get; set; }
        public int FundBook { get; set; }
        public string FundBookAsString { get; set; } //رقم الخزانة مثال 8-1 الشهر وترقيم تلقائي
        public int? AuthorizationId { get; set; }
        public int CostCenterId { get; set; }
        public int CreditAccountId { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Value { get; set; }
        public int? ExtraDebtAccountId { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ExtraValue { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotalExtraValue => (ExtraValue ?? 0) + (StampTax ?? 0);
        [Column(TypeName = "decimal(18,3)")]
        public decimal TotalValue => Value - (TotalExtraValue ?? 0);
        public int DebtAccountId { get; set; }
        public bool IsReconciled { get; set; }
        public bool DebtAccountIsReconciled { get; set; }
        public string DebtBondNumber { get; set; }
        public ApprovementType AdminApproval { get; set; }         // اعتماد الادارة
        public ApprovementType ReferencesApproval { get; set; }    // اعتماد المراجع
        public ApprovementType TreasuryApproval { get; set; }      // اعتماد الخزينة
        public string RejectedReason { get; set; }
        [Column(TypeName = "decimal(18,3)")]// سبب الرفض
        public decimal Exchangee_Rate { get; set; }
        public bool Deport { get; set; }
        public DateTime MonthDate { get; set; }
        public long? GovernmentBillId { get; set; }
        public ICollection<GovernmentBillDetailSalary> GovernmentBillDetailSalaries { get; } = new HashSet<GovernmentBillDetailSalary>();
        public void GovernmentBillDeport(bool deport)
        {
            Deport = deport;
        }
        public void UpdateGovernmentBillId(long? id)
        {
            GovernmentBillId = id;
        }
    }
}
