using Almotkaml.Accounting.Domain.AccountingManualFactory;
using Almotkaml.Erp.Accounting.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class AccountingManual : IAccountingManual, IBankBondSequence
    {
        internal AccountingManual() { }

        public static INameHolder New()
        {
            return new AccountingManualBuilder();
        }

        public int AccountingManualId { get; private set; }
        public string Name { get; internal set; }
        public string Number { get; internal set; }
        public AccountingType DebtOrCredit { get; internal set; }
        public decimal Balance { get; internal set; }
      //  public string _DateModified { get; internal set; }
        public string OldNumber { get; internal set; }
        public int Year { get; internal set; }
        public int? ParentId { get; internal set; }
        public AccountingManual Parent { get; internal set; }
        public short AccountingLevelId { get; internal set; }
        string IAccountingManual.LevelName => Level?.Name;
        short IAccountingManual.Digits =>  Level?.Digits ?? 0;
        public AccountingLevel Level { get; internal set; }
        public ICollection<BillBond> BillBonds { get; } = new HashSet<BillBond>();
        public ICollection<BillCash> BillCashes { get; } = new HashSet<BillCash>();
        public ICollection<BillBondDetail> BillBondDetails { get; } = new HashSet<BillBondDetail>();
        public ICollection<BillCashDetail> BillCashDetails { get; } = new HashSet<BillCashDetail>();
        public ICollection<ReceiptBond> ReceiptBonds { get; } = new HashSet<ReceiptBond>();
        public ICollection<ReceiptCash> ReceiptCashes { get; } = new HashSet<ReceiptCash>();
        public ICollection<ReceiptBondDetail> ReceiptBondDetails { get; } = new HashSet<ReceiptBondDetail>();
        public ICollection<ReceiptCashDetail> ReceiptCashDetails { get; } = new HashSet<ReceiptCashDetail>();
        public ICollection<EntryDetail> EntryDetails { get; } = new HashSet<EntryDetail>();
        public ICollection<AccountingManual> AccountingManuals { get; } = new HashSet<AccountingManual>();
        public ICollection<Custody> Custodies { get; } = new HashSet<Custody>();
        public ICollection<CustodyDetail> CustodyDetails { get; } = new HashSet<CustodyDetail>();
        public ICollection<GovernmentBill> GovernmentBillCredits { get; } = new HashSet<GovernmentBill>();
        public ICollection<GovernmentBill> GovernmentBillExtraDebts { get; } = new HashSet<GovernmentBill>();
        public ICollection<GovernmentBillDetail> GovernmentDebtsBillExtra { get; } = new HashSet<GovernmentBillDetail>();
        public ICollection<GovernmentBill> GovernmentBillStampTax { get; } = new HashSet<GovernmentBill>();
        public ICollection<GovernmentBill> GovernmentBillDebts { get; } = new HashSet<GovernmentBill>();
        public ICollection<GovernmentBillDetail> GovernmentDebtsBill { get; } = new HashSet<GovernmentBillDetail>();
        public ICollection<GovernmentCustody> GovernmentCustodies { get; } = new HashSet<GovernmentCustody>();
        public ICollection<GovernmentCustody> GovernmentCreditCustodies { get; } = new HashSet<GovernmentCustody>();
        public ICollection<GovernmentCustodyDetail> GovernmentDebtCustodies { get; } = new HashSet<GovernmentCustodyDetail>();
        public ICollection<SaleInvoice> SaleInvoiceCredits { get; } = new HashSet<SaleInvoice>();
        public ICollection<SaleInvoice> SaleInvoiceDebts { get; } = new HashSet<SaleInvoice>();
        //   public string GetCostCenterName() => CostCenterId != null ? CostCenter?.Name : CostCenterName;


        private readonly List<AccountStatement> _accountStatements = new List<AccountStatement>();

        public bool ChildNumberIsValid(string number) => number?.StartsWith(Number) ?? false;

        public IList<AccountStatement> GetAccountStatements()
        {
            if (_accountStatements.Count > 0)
                return _accountStatements;

            _accountStatements.AddRange(BillBonds.Select(b => b.GetStatement()));
            _accountStatements.AddRange(BillBondDetails.Select(b => b.GetStatement()));
            _accountStatements.AddRange(BillCashes.Select(b => b.GetStatement()));
            _accountStatements.AddRange(BillCashDetails.Select(b => b.GetStatement()));
            _accountStatements.AddRange(ReceiptBonds.Select(b => b.GetStatement()));
            _accountStatements.AddRange(ReceiptBondDetails.Select(b => b.GetStatement()));
            _accountStatements.AddRange(ReceiptCashes.Select(b => b.GetStatement()));
            _accountStatements.AddRange(ReceiptCashDetails.Select(b => b.GetStatement()));
            _accountStatements.AddRange(Custodies.Select(b => b.GetStatement()));
            _accountStatements.AddRange(CustodyDetails.Select(b => b.GetStatement()));
            _accountStatements.AddRange(GovernmentBillCredits.Select(b => b.GetCreditStatement()));
            _accountStatements.AddRange(GovernmentBillExtraDebts.Select(b => b.GetExtraDebtStatement()));
            _accountStatements.AddRange(GovernmentBillDebts.Select(b => b.GetDebtStatement()));
            _accountStatements.AddRange(GovernmentDebtsBill.Select(b => b.GetDebtStatement()));
            _accountStatements.AddRange(GovernmentCustodies.Select(b => b.GetCustodyStatement()));
            _accountStatements.AddRange(GovernmentCreditCustodies.Select(b => b.GetCreditStatement()));
            _accountStatements.AddRange(GovernmentDebtCustodies.Select(b => b.GetStatement()));
            _accountStatements.AddRange(EntryDetails.Select(b => b.GetStatement()));
          //  _accountStatements.AddRange(SaleInvoiceDebts.Select(b => b.GetDebtStatement()));
         //   _accountStatements.AddRange(SaleInvoiceCredits.Select(b => b.GetDebtStatement()));

            return _accountStatements;
        }

        private bool _debtDeliveredToParent;

        private bool _creditDeliveredToParent;

        private decimal _totalDebt;
        private decimal _totalCredit;
        //
       
        public decimal GetTotalDebt( DateTime dateFrom, DateTime dateTo)
        {

            //var chiled = EntryDetails.Where(s => s.AccountingManual.ParentId == accountingManualId);

            var debt = EntryDetails
                
                .Where(d => d.Entry.IsDeported &&
                    d.Entry.Date.Date >= dateFrom.Date && 
                    d.Entry.Date.Date <= dateTo.Date)
                .Sum(d => d.Debt) + _totalDebt;

            if (_debtDeliveredToParent)
                return debt;

            if (Parent == null)
                return debt;

            Parent._totalDebt = Parent._totalDebt + debt;
            _debtDeliveredToParent = true;

            return debt;
        }

        public decimal GetTotalCredit(DateTime dateFrom, DateTime dateTo)
        {
            var credit = EntryDetails
                .Where(d => d.Entry.IsDeported && d.Entry.Date.Date >= dateFrom.Date && d.Entry.Date.Date <= dateTo.Date)
                .Sum(d => d.Credit) + _totalCredit;

            if (_creditDeliveredToParent)
                return credit;

            if (Parent == null)
                return credit;

            Parent._totalCredit = Parent._totalCredit + credit;
            _creditDeliveredToParent = true;

            return credit;
        }

        public decimal GetTotalDebt(int accountingManualId, DateTime dateFrom, DateTime dateTo)
        {

            //var chiled = EntryDetails.Where(s => s.AccountingManual.ParentId == accountingManualId);

            var debt = EntryDetails
                .Where(d => d.AccountingManualId == accountingManualId)
                .Where(d => d.Entry.IsDeported &&
                    d.Entry.Date.Date >= dateFrom.Date &&
                    d.Entry.Date.Date <= dateTo.Date)
                .Sum(d => d.Debt) + _totalDebt;

            if (_debtDeliveredToParent)
                return debt;

            if (Parent == null)
                return debt;

            Parent._totalDebt = Parent._totalDebt + debt;
            _debtDeliveredToParent = true;

            return debt;
        }

        public decimal GetTotalCredit(int accountingManualId, DateTime dateFrom, DateTime dateTo)
        {
            var credit = EntryDetails
                .Where(d => d.AccountingManualId == accountingManualId)
                .Where(d => d.Entry.IsDeported && d.Entry.Date.Date >= dateFrom.Date && d.Entry.Date.Date <= dateTo.Date)
                .Sum(d => d.Credit) + _totalCredit;

            if (_creditDeliveredToParent)
                return credit;

            if (Parent == null)
                return credit;

            Parent._totalCredit = Parent._totalCredit + credit;
            _creditDeliveredToParent = true;

            return credit;
        }

        private bool _firstDurationDebtDeliveredToParent;

        private bool _firstDurationCreditDeliveredToParent;

        private decimal _firstDurationTotalDebt;
        private decimal _firstDurationTotalCredit;
        public decimal GetFirstDurationTotalDebt(DateTime dateFrom, DateTime dateTo)
        {
            var beginOfYear = new DateTime(dateFrom.Year, 1, 1);
            var transfered = EntryDetails
                .Where(d => d.Entry.IsDeported && d.Entry.Date.Date >= beginOfYear.Date && d.Entry.Date.Date < dateFrom.Date)
                .Sum(d => d.Debt);

            var debtBalance = DebtOrCredit == AccountingType.Debt ? Balance : 0;
            debtBalance = (debtBalance < 0 ? Math.Abs(debtBalance) : debtBalance) + transfered;

            var debt = debtBalance + _firstDurationTotalDebt;

            if (_firstDurationDebtDeliveredToParent)
                return debt;

            if (Parent == null)
                return debt;

            Parent._firstDurationTotalDebt = Parent._firstDurationTotalDebt + debt;
            _firstDurationDebtDeliveredToParent = true;

            return debt;
        }

        public decimal GetFirstDurationTotalCredit(DateTime dateFrom, DateTime dateTo)
        {
            var beginOfYear = new DateTime(dateFrom.Year, 1, 1);
            var transfered = EntryDetails
                .Where(d => d.Entry.IsDeported && d.Entry.Date.Date >= beginOfYear.Date && d.Entry.Date.Date < dateFrom.Date)
                .Sum(d => d.Credit);

            var creditBalance = DebtOrCredit == AccountingType.Credit ? Balance : 0;
            creditBalance = (creditBalance < 0 ? Math.Abs(creditBalance) : creditBalance) + transfered;

            var credit = creditBalance + _firstDurationTotalCredit;

            if (_firstDurationCreditDeliveredToParent)
                return credit;

            if (Parent == null)
                return credit;

            Parent._firstDurationTotalCredit = Parent._firstDurationTotalCredit + credit;
            _firstDurationCreditDeliveredToParent = true;

            return credit;
        }

        public string GetNumberWithName() => Number + "--" + Name;

        public AccountingManualModifier Modify() => new AccountingManualModifier(this);

        public long BondBeginSequence { get; private set; }
        public long BondEndSequence { get; private set; }
        void IBankBondSequence.Set(long begin, long end)
        {
            Check.MoreThanZero(begin, nameof(begin));

            if (end <= begin)
                throw new Exception("end is less than begin");

            BondBeginSequence = begin;
            BondEndSequence = end;
        }

        public IBankBondSequence AsBank() => this;

        
        public AccountingManual GetSimilarChild(AccountingLevel accountingLevel)
        {
            if (accountingLevel.Digits <= Level.Digits)
                throw new ArgumentException("child level should be lower level");

            if (AccountingManuals.Any())
                throw new Exception("cannot add similar child if there is already child accounts");

            var digitsBetween = accountingLevel.Digits - Level.Digits;
            var newNumber = string.Empty;
            while (digitsBetween > 0)
            {
                newNumber += "0";
                digitsBetween--;
            }

            return new AccountingManual()
            {
                AccountingLevelId = accountingLevel.AccountingLevelId,
                Level = accountingLevel,
                DebtOrCredit = DebtOrCredit,
                Name = Name,
                Number = Number + newNumber,
                Parent = this,
                ParentId = AccountingManualId,
                Year = Year
            };
        }

     
    }
}