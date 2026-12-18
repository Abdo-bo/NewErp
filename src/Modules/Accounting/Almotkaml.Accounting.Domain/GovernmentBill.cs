using Almotkaml.Accounting.Domain.GovernmentBillFactory;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class GovernmentBill : ICloseable, IReconcilable
    {
        internal GovernmentBill() { }
        public static IPaymentTypeHolder New() => new GovernmentBillBuilder();
        public GovernmentBillModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new GovernmentBillModifier(this);
        }

        public long GovernmentBillId { get; private set; }
        public string Receiver { get; internal set; }
        public long Number { get; internal set; }// رقم اذن الصرف
        // add by ali alherbade 15-2019
        public string BillNumberAsString { get; set; } //رقم اذن الصرف مثال 8-1 الشهر وترقيم تلقائي
        public string Statement { get; internal set; }
        public DateTime Date { get; internal set; }
        public long? BondNumber { get; internal set; }// رقم الصك
        public DateTime? BondDate { get; set; }// تاريخ الصك
        // add by ali alherbade 09-07-2019
        public decimal? StampTax { get; set; }// ضريبة الدمغة 
        public int? StampTaxAccountId { get; internal set; }
        public AccountingManual StampTaxAccount { get; internal set; }
        //
        public PaymentMethod PaymentMethod { get; internal set; }
        public bool IsClosed { get; private set; }
        public long? EntryId { get; private set; }
        public Entry Entry { get; internal set; }
        public int RecordNumber { get; internal set; }
        public int FundBook { get; internal set; }
        // add by ali alherbade 15-07-2019
        public string FundBookAsString { get; internal set; } //رقم الخزانة مثال 8-1 الشهر وترقيم تلقائي
        //
        public int? AuthorizationId { get; internal set; }
        public Authorization Authorization { get; internal set; }
        public int CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }

        public AccountingManual CreditAccount { get; internal set; }
        public int CreditAccountId { get; internal set; }
        public decimal Value { get; internal set; }
        decimal IReconcilable.VirtualValue => TotalValue;
        public int? ExtraDebtAccountId { get; internal set; }
        //public int? ExtraDebtAccountId2 { get; internal set; }
        public AccountingManual ExtraDebtAccount { get; internal set; }
        public decimal? ExtraValue { get; internal set; }
        //
        public decimal Exchangee_Rate { get; internal set; }
        public decimal? TotalExtraValue => (ExtraValue ?? 0) + (StampTax ?? 0); // add by ali alherbade 14-07-2019
        public decimal TotalValue => Value - (TotalExtraValue ?? 0);// edit by ali alherbade convert + to -
        //
        public int DebtAccountId { get; internal set; }
        public AccountingManual DebtAccount { get; internal set; }
        public ICollection<GovernmentBillImage> GovernmentBillImages { get; } = new HashSet<GovernmentBillImage>();
        public ICollection<GovernmentBillDetail> GovernmentBillDetails { get; } = new HashSet<GovernmentBillDetail>();

        public bool IsReconciled { get; internal set; }
        public bool DebtAccountIsReconciled { get; internal set; }
        /// <summary>
        /// add by ali alherbade 3-7-2019
        /// </summary>
        /// 
        public ApprovementType AdminApproval { get; set; }         // اعتماد الادارة
        public ApprovementType ReferencesApproval { get; set; }    // اعتماد المراجع
        public ApprovementType TreasuryApproval { get; set; }      // اعتماد الخزينة
        public string RejectedReason { get; set; }                  // سبب الرفض
        public bool IsSalariesBill { get; private set; } // اذن صرف مرتبات غير معتمد
        //add by ali alherbade 27-07-2019
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        ///
        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;
        public void UpdateBondNumber(string bondNumber)
        {
            throw new Exception($"updating bondNumber of type {nameof(GovernmentBill)} is not allowed");
        }

        public IReconcilable DebtPart => new GovernmentBillDebtReconcilable(this);
        internal string EntryStatement => Statement + " - " + Receiver;

        string IReconcilable.BondNumber => BondNumber?.ToString();
        public string DebtBondNumber { get; internal set; }
        public void UpdateDebtBondNumber(string bondNumber) => DebtBondNumber = bondNumber;
        long IReconcilable.Id => GovernmentBillId;
        BondType IReconcilable.Type => BondType.GovernmentBill;

        public void Reopen(out long? entryToRemove)
        {
            entryToRemove = null;

            if (!IsClosed)
                return;

            IsClosed = false;

            if (EntryId == null)
                throw new Exception("Entry is not existed !");

            entryToRemove = EntryId;
        }

        public void Close(int entryNumber)
        {
            Check.MoreThanZero(entryNumber, nameof(entryNumber));

            if (IsClosed)
                throw new Exception("Bill is already in closed ...");

            if (EntryId != null)
                throw new Exception("there is already an entry for this GovernmentBill");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Type = PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
                Statement = EntryStatement,
                EntryDetails =
                {
                    new EntryDetail()
                    {
                        AccountingManual = CreditAccount,
                        AccountingManualId = CreditAccountId,
                        CostCenter = CostCenter,
                        CostCenterId = CostCenterId,
                        DocumentNumber = RecordNumber.ToString(),
                        Credit = TotalValue
                    },
                    new EntryDetail()
                    {
                        AccountingManual = DebtAccount,
                        AccountingManualId = DebtAccountId,
                        CostCenter = CostCenter,
                        CostCenterId = CostCenterId,
                        DocumentNumber = RecordNumber.ToString(),
                        Debt = Value
                    },
                }
            };

            if (ExtraDebtAccountId != null && ExtraDebtAccountId > 0 && ExtraValue != null)
                Entry.EntryDetails.Add(new EntryDetail()
                {
                    AccountingManual = ExtraDebtAccount,
                    AccountingManualId = ExtraDebtAccountId.Value,
                    CostCenter = CostCenter,
                    CostCenterId = CostCenterId,
                    DocumentNumber = RecordNumber.ToString(),
                    Credit = ExtraValue > 0 ? ExtraValue.Value : 0,
                    Debt = ExtraValue > 0 ? 0 : Math.Abs(ExtraValue.Value),

                });
            // add by ali alherbade 
            if (StampTaxAccountId != null && StampTaxAccountId > 0 && StampTax != null)
                Entry.EntryDetails.Add(new EntryDetail()
                {
                    AccountingManual = StampTaxAccount,
                    AccountingManualId = StampTaxAccountId.Value,
                    CostCenter = CostCenter,
                    CostCenterId = CostCenterId,
                    DocumentNumber = RecordNumber.ToString(),
                    Credit = StampTax > 0 ? StampTax.Value : 0,
                    Debt = StampTax > 0 ? 0 : Math.Abs(StampTax.Value),

                });
            //
            IsClosed = true;
        }

        public AccountStatement GetCreditStatement()
        {
            return new AccountStatement()
            {
                Number = Number,
                Date = Date,
                AccountingManualName = CreditAccount?.Name,
                AccountingManualNumber = CreditAccount?.Number,
                BondNumber = BondNumber.ToString(),
                Description = EntryStatement,
                DocumentNumber = Number.ToString(),
                Notes = "",
                AuthorizationNumber = Authorization?.Number,
                CostCenterName = CostCenter?.Name,
                ExchangeRate = 1,
                Value = TotalValue,
                TotalCredit = TotalValue
            };
        }
        public AccountStatement GetExtraDebtStatement()
        {
            decimal extraValue = 0;

            if (ExtraDebtAccount != null && ExtraValue != null)
                extraValue = ExtraValue.Value;

            return new AccountStatement()
            {
                Number = Number,
                Date = Date,
                AccountingManualName = ExtraDebtAccount?.Name,
                AccountingManualNumber = ExtraDebtAccount?.Number,
                BondNumber = BondNumber.ToString(),
                Description = EntryStatement,
                DocumentNumber = Number.ToString(),
                Notes = "",
                AuthorizationNumber = Authorization?.Number,
                CostCenterName = CostCenter?.Name,
                ExchangeRate = 1,
                Value = extraValue,
                TotalCredit = extraValue > 0 ? 0 : Math.Abs(extraValue),
                TotalDebt = extraValue > 0 ? extraValue : 0
            };
        }
        public AccountStatement GetDebtStatement()
        {
            return new AccountStatement()
            {
                Number = Number,
                Date = Date,
                AccountingManualName = DebtAccount?.Name,
                AccountingManualNumber = DebtAccount?.Number,
                BondNumber = BondNumber.ToString(),
                Description = EntryStatement,
                DocumentNumber = Number.ToString(),
                Notes = "",
                AuthorizationNumber = Authorization?.Number,
                CostCenterName = CostCenter?.Name,
                ExchangeRate = 1,
                Value = Value,
                TotalDebt = Value,
            };
        }

        /// add by ali alherbade 4-7-2019
        /// دالة اعتماد المدير لإذن صرف 
        public void SalariesBillApproval(long GovernmentBillId)
        {
            Check.MoreThanZero(GovernmentBillId, nameof(GovernmentBillId));
            IsSalariesBill = false;
        }

        /// add by ali alherbade 4-7-2019
        /// دالة اعتماد المدير لإذن صرف 
        public void adminApproval(long GovernmentBillId)
        {
            // التحقق من ان القيمة اكبر من صفر
            Check.MoreThanZero(GovernmentBillId, nameof(GovernmentBillId));
            // في حالة انه تم اعتمادها من المدير يتم الغاها
            //if (AdminApproval)
            //    AdminApproval = false;
            //else
            // في حالة انه تم لم اعتمادها من المدير يتم اعتمادها
            AdminApproval = ApprovementType.Approval;
        }

        /// add by ali alherbade 4-7-2019
        /// دالة اعتماد المراجع لإذن صرف 
        public void referencesApproval(long GovernmentBillId)
        {
            // التحقق من ان القيمة اكبر من صفر
            Check.MoreThanZero(GovernmentBillId, nameof(GovernmentBillId));
            // في حالة انه تم اعتمادها من المراجع يتم الغاها
            //if (ReferencesApproval)
            //    ReferencesApproval = false;
            //else
            // في حالة انه تم لم اعتمادها من المراجع يتم اعتمادها
            ReferencesApproval = ApprovementType.Approval;
        }

        /// add by ali alherbade 4-7-2019
        /// دالة اعتماد الخزينة لإذن صرف 
        public void treasuryApproval(long GovernmentBillId)
        {
            // التحقق من ان القيمة اكبر من صفر
            Check.MoreThanZero(GovernmentBillId, nameof(GovernmentBillId));
            // في حالة انه تم اعتمادها من الخزينة يتم الغاها
            //if (TreasuryApproval)
            //    TreasuryApproval = false;
            //else
            // في حالة انه تم لم اعتمادها من الخزينة يتم اعتمادها
            TreasuryApproval = ApprovementType.Approval;
        }
        /// <summary>
        /// الغاء اعتماد اذن الصرف
        /// </summary>
        /// <param name="type"></param>
        public void rejected(ApprovementType type, string Note)
        {
            if (type == ApprovementType.adminApproval)
                AdminApproval = ApprovementType.rejected;


            if (type == ApprovementType.referencesApproval)
                ReferencesApproval = ApprovementType.rejected;

            if (type == ApprovementType.treasuryApproval)
                TreasuryApproval = ApprovementType.rejected;

            RejectedReason = Note;

        }
    }
}
