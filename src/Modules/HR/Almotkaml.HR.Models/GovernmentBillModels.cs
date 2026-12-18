
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class GovernmentBillIndexModel
    {
        public IEnumerable<GovernmentBillSalaryGridRow> BillGrid { get; set; } = new HashSet<GovernmentBillSalaryGridRow>();
        public ApprovementType approvementType { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }

        public ApprovementType AdminApproval { get; set; }         // اعتماد الادارة
        public ApprovementType ReferencesApproval { get; set; }    // اعتماد المراجع
        public ApprovementType TreasuryApproval { get; set; }      // اعتماد الخزينة
        public bool DeportStatus { get; set; }
        public bool CanDeport { get; set; }
        
    }

    public class GovernmentBillSalaryModel
    {
        public IEnumerable<GovernmentBillSalaryGridRow> BillGrid { get; set; } = new HashSet<GovernmentBillSalaryGridRow>();
        public IEnumerable<EntryDetailGridRow> EntryGrid { get; set; } = new HashSet<EntryDetailGridRow>();

        public long BillId { get; set; }
        public int BillDetailId { get; set; }
        public bool Confirm { get; set; }
        public bool CanDeport { get; set; }
        public bool CanSubmit { get; set; }
        public bool CanEdit { get; set; }
        public bool CanCreate { get; set; }
        public bool CanDelete { get; set; }
        public long newBondNumber { get; set; }
        public string BillTitle { get; set; }
        public string RejectedReason { get; set; }                      // سبب الرفض
        public bool GovernmentBill_AdminApproval { get; set; }         // اعتماد الادارة صلاحية 
        public bool GovernmentBill_ReferencesApproval { get; set; }    // صلاحية اعتماد المراجع
        public bool GovernmentBill_TreasuryApproval { get; set; }      // اعتماد الخزينة صلاحية
        public string Note { get; set; }
        public string BillNumberAsString { get; set; }
        public string FundBookAsString { get; set; }
        public int RecordNumber { get; set; }
        
        public int FundBook { get; set; }
        public string GetNumber() => Date.ToDateTime().Month + "-" + FundBook;
        public string FundBooks { get; set; }

        public bool CanChange { get; set; }
        public long? BondBeginSequence { get; set; }
        public long? BondEndSequence { get; set; }
        
        public long Number { get; set; }

        [Date]
        public string Date { get; set; }        
        [Date]
        public string BondDate { get; set; }
        public bool IncludeTax { get; set; }
        public bool IncludeStampTax { get; set; }
        public int DebtAccountingManualId => DebtManualForm.AccountingManualId;
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int CreditAccountingManualId => CreditManualForm.AccountingManualId;
        public long? BondNumber { get; set; }
        public string Receiver { get; set; }
        public string Division { get; set; }
        public string Branch { get; set; }
        public decimal TotalAuthorizedAmount { get; set; }
        public decimal TotalAuthorizationsToDate { get; set; }
        public decimal BalanceAfter => TotalAuthorizedAmount - TotalAuthorizationsToDate;
        public decimal? TotalExtraValue => (ExtraValue ?? 0) + (TaxStamp ?? 0);
        public decimal TotalValue => Value - (TotalExtraValue ?? 0); 
        public decimal AuthorizationsRecordPaper { get; set; }
        public string Statement { get; set; }
        public decimal Value { get; set; }
        public decimal? ExtraValue { get; set; }
        public string TaxAccount { get; set; }

        public decimal? TaxStamp { get; set; }
        public string TaxStampAccount { get; set; }
        public AccountingManualForm DebtManualForm { get; set; } = new AccountingManualForm();
        public AccountingManualForm CreditManualForm { get; set; } = new AccountingManualForm();
        public IList<AccountingManualListItem> AccountingManualList { get; set; } = new List<AccountingManualListItem>();
        public IList<AccountingSalaryFormListItem> AccountingSalaryFormList { get; set; } = new List<AccountingSalaryFormListItem>();
        public IList<SalaryBillItems> SalaryBillItemsList { get; set; } = new List<SalaryBillItems>();
        
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Month))]
        public int? Month { get; set; }
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1950, 2250, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Year))]
        public int? Year { get; set; }
        //public IEnumerable<SummaryReportGridRow> SalaryGrid { get; set; } = new HashSet<SummaryReportGridRow>();
        public IEnumerable<SalariesFormReportGridRow> SalaryGrid { get; set; } = new HashSet<SalariesFormReportGridRow>();
        public bool DeportStatus { get; set; }
        public ICollection<long> ImageIds { get; set; } = new HashSet<long>();
        public IList<byte[]> SavedImages { get; set; } = new List<byte[]>();
        public IEnumerable<GovernmentBillDetailFormGridRow> AccountingSalaryFormGrid { get; set; } = new HashSet<GovernmentBillDetailFormGridRow>();

    }
    public class GovernmentBillSalaryGridRow
    {
        public long BillId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string CreditAccountingManualName { get; set; }
        public string BillTitle { get; set; }
        public string DebtAccountingManualName { get; set; }
        public string BondNumber { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string Receiver { get; set; }
        public string BillNumberAsString { get; set; }
        public ApprovementType AdminApproval { get; set; }         // اعتماد الادارة
        public ApprovementType ReferencesApproval { get; set; }    // اعتماد المراجع
        public ApprovementType TreasuryApproval { get; set; }      // اعتماد الخزينة
        public string ApprovalString { get; set; }
        public string RejectedReason { get; set; }                      // سبب الرفض
        public bool Deport { get; set; }
        public bool IsItDeleted { get; set; } //
    }  
    public class AccountingSalaryFormListItem
    {
        public bool IsSelected { get; set; }
        public int ID { get; set; }
        public string Name { get; set; }
        public int? AccountingManualId { get; set; }
        public string ManualName { get; set; }
        public SalariesItems SalaryForm { get; set; }
        public decimal? Value { get; set; }
        public int PremiumId { get; set; }
        public AccountingSalaryFormListItem()
        { }
    }
    public class SalariesGridRow
    {
        public decimal EmployeeShare { get; set; }
        public decimal BasicSalaries { get; set; }                  //ÇáãÑÊÈ ÇáÇÓÇÓí
        public decimal SickVacation { get; set; }
        public decimal SocialSecurityFund { get; set; }            //  ÕäÏæÞ ÇáÖÇãä ÇáÇÌÊãÇÚí
        public decimal CompanyShareSocialSecurity { get; set; }     //ÍÕÉ ÇáÔÑßÉ ãä ÇáÖãÇä
        public decimal SafeShareSocialSecurity { get; set; }        //ÍÕÉ ÇáÎÒÇäÉ ãä ÇáÖãÇä ÇáÇÌÊãÇÚí
        public decimal AccumulatedValue { get; set; }
        public decimal RewindValue { get; set; }
        public decimal SolidarityFund { get; set; }                 // ÍÕÉ ÇáãæÖÝ ãä ÇáÖãÇä
        public decimal JihadTax { get; set; }                       //ÇáÌåÇÏ
        public decimal MawadaFund { get; set; }                     //ÇáãæÏÉ
        public decimal SalariesTotal { get; set; }                  //ÇÌãÇáí ÇáãÑÊÈ
        public decimal SalariesNet { get; set; }                    //ÕÇÝí ÇáãÑÊÈ
        public decimal DeducationTotal { get; set; }                //ãÌãæÚ ÇáÎÕã
        public int SalariesNumber { get; set; }                     //ÚÏÏ ÇáãÑÊÈÇÈ
        public decimal ContributionInSecurity { get; set; }         //ÇáãÓÇåãÉ Ýí ÇáÖãÇä
        public decimal StampTax { get; set; }                       //ÖÑíÈÉ ÇáÏãÛÉ
        public decimal Absence { get; set; }                        //ÎÕã ÇáÛíÇÈ
        public decimal Sanction { get; set; }                       // ÎÕã ÇáÌÒÇÁ
        public decimal OtherDiscount { get; set; }                  //ÎÕãíÇÊ ÇÎÑí
        public decimal IncomeTax { get; set; }                 // ضريبة الدخل
        public decimal GroupLife { get; set; }                       //الحياة الجماعي
        public decimal AdvancePayment { get; set; }               // السلف
        public decimal Clamp { get; set; }                        //åíÆÇÊ ÞÖÇÆíÉ
        public decimal Subsistence { get; set; }                       // ÇÚÇÔÉ
        public decimal Premium { get; set; }                  //ãßÇÝÆÇÊ
        public decimal TotalOtherDiscounts { get; set; }
        public decimal TotalOtherAdvance { get; set; }
        public decimal TotalOtherBonuses { get; set; }
        public decimal BonusesIsNotSubject { get; set; }
        public decimal DiscountsIsNotSubject { get; set; }
        public decimal Alimony { get; set; }                         // نفقة شرعية
        public decimal CompanyShare { get; set; }                    //خصم الجهة من الضمان
        public decimal SafeShare { get; set; }                      //خصم الخزانة من الضمان
        public decimal Mwada { get; set; }                        //دعم صندوق المودة
        public decimal MwadaPaymentValue { get; set; }            //مجموع اقساط سلف صندوق المودة المسترجعة
        public decimal LibyanArmyPaymentValue { get; set; }       //مجموع اقساط سلف صندوق الجيش الليبي المسترجعة
        public decimal ExtraWork { get; set; }        //العمل الإضافي
        public decimal ExtraGeneralValue { get; set; }     //الزيادة العامة 
        public decimal RewardValue { get; set; } //المكافآة
        public decimal ExtraValue { get; set; }
        public decimal PremiumActive { get; set; }
    }
    public class GovernmentBillDetailFormGridRow
    {
        public int GovernmentBillDetailId { get; set; }
        public int DebtAccountId { get; set; }
        public string DebtAccountName { get; set; }
        public string DebtAccountNumber { get; set; }
        public decimal Value { get; set; }
        public string Statement { get; set; }
        public string Name { get; set; }
        public SalariesItems SalaryForm { get; set; }
    }
    public class SummaryList
    {
        public decimal BasicSalaries { get; set; }
        public decimal CompanyShare { get; set; }
        public decimal EmployeeShare { get; set; }
        public decimal SafeShare { get; set; }
        public decimal ContributionInSecurity { get; set; }
        public decimal JihadTax { get; set; }
        public decimal Alimony { get; set; }
        public decimal SocialSolidarityFund { get; set; }
        public decimal MawadaFund { get; set; }
        public decimal LibyanArmyAdvancePayment { get; set; }
        public decimal MawadaAdvancePayment { get; set; }        
    }
    public class EntryReportView
    {
        public long AccountingManualId { get; set; }
        public long EntryDetailId { get; set; }
        public long SonAccountingLevelId { get; set; }
        public string SonName { get; set; }
        public string SonNumber { get; set; }
        public long FatherAccountingLevelId { get; set; }
        public string FatherName { get; set; }
        public string FatherNumber { get; set; }
        public long GrandFatherAccountingLevelId { get; set; }
        public string GrandFatherName { get; set; }
        public string GrandFatherNumber { get; set; }
        public decimal Credit { get; set; }
        public string CreditDirham { get; set; }
        public string CreditValue { get; set; }
        public decimal Debt { get; set; }
        public string DebtDirham { get; set; }
        public string DebtValue { get; set; }
        public string DocumentNumber { get; set; }
        public string Date { get; set; }
        public string Number { get; set; }
        public string Type { get; set; }
        public string Statement { get; set; }
        public string Name { get; set; }
        public long EntryId { get; set; }
        public int FatherType { get; set; }
        public int GrandFatherType { get; set; }
        public string Ledger { get; set; }
        public bool IsDeported { get; set; }
        public string Tafkeet { get; set; }
        public string AuthorizationNumber { get; set; }
        public string TotalAuthorizedAmount { get; set; }
        public string TotalAuthorizedAmountDirham { get; set; }
        public string TotalAuthorizationsToDate { get; set; }
        public string TotalAuthorizationsToDateDirham { get; set; }
        public string BalanceAfter { get; set; }
        public string BalanceAfterDirham { get; set; }
    }
    public class EntryDetailGridRow
    {
        public long EntryDetailId { get; set; }
        public decimal Debt { get; set; }
        public string DebtLyd() => Debt.ToLyd();
        public decimal Credit { get; set; }
        public string CreditLyd() => Credit.ToLyd();
        public string DocumentNumber { get; set; }
        public string AccountingManualName { get; set; }
        public string CostCenterName { get; set; }
        public string Notes { get; set; }
        public InfoReport InfoReport { get; set; }
        public bool IsDeported { get; set; }
        public string AuthorizationNumber { get; set; }
        public decimal TotalAuthorizedAmount { get; set; }
        public decimal TotalAuthorizationsToDate { get; set; }
        public decimal BalanceAfter => TotalAuthorizedAmount - TotalAuthorizationsToDate;
    }
    public class InfoReport
    {
        public long AccountingManualId { get; set; }
        public long SonAccountingLevelId { get; set; }
        public string SonName { get; set; }
        public string SonNumber { get; set; }
        public long FatherAccountingLevelId { get; set; }
        public int FatherId { get; set; }
        public string FatherName { get; set; }
        public string FatherNumber { get; set; }
        public long GrandFatherAccountingLevelId { get; set; }
        public string GrandFatherName { get; set; }
        public string GrandFatherNumber { get; set; }
        public EntryType Type { get; set; }
        public AccountingType FatherType { get; set; }
        public AccountingType GrandFatherType { get; set; }
    }
}