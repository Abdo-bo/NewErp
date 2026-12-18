using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Erp.Accounting.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class AccountingManualRepository : Repository<AccountingManual>, IAccountingManualRepository, Erp.Accounting.Repository.IAccountingManualRepository
    {
        private AccountingDbContext Context { get; }
        private UnitOfWork UnitOfWork { get; }

        internal AccountingManualRepository(AccountingDbContext context, UnitOfWork unitOfWork)
            : base(context)
        {
            Context = context;
            UnitOfWork = unitOfWork;
        }

        public IEnumerable<AccountingManual> GetManualsWithLevels(short accountingLevelId)
            => accountingLevelId > 0
                ? Context.AccountingManuals
                    .Include(a => a.Level)
                    .Where(a => a.AccountingLevelId == accountingLevelId)
                    .OrderBy(a => a.Number)
                : GetManualsWithLevels();

        public IEnumerable<AccountingManual> GetManualsWithLevels(AccountingLevel accountingLevel)
            => GetManualsWithLevels(accountingLevel.AccountingLevelId);
        /// <summary>
        /// Return Childern Accuont 
        /// تقوم بارجاع كل الحسابات الابناء للحساب المرسل 
        /// </summary>
        /// <param name="accountingManualId"></param>
        /// <returns></returns>
        public IEnumerable<AccountingManual> GetChildrenFromManual(int accountingManualId)
            => GetChildrenFromManual(accountingManualId, false);

        public IEnumerable<AccountingManual> GetChildrenFromManual(int accountingManualId, bool oneLevelOnly )
        {
            var accountingManual = Context.AccountingManuals.Find(accountingManualId);

            if (accountingManual == null)
                return new HashSet<AccountingManual>();

            if (!oneLevelOnly)
                return Context.AccountingManuals
                    .Include(a => a.Level)
                    .Where(
                        a =>
                            a.Number.StartsWith(accountingManual.Number) &&
                            a.AccountingManualId != accountingManualId)
                    .OrderBy(a => a.Number);

            var childLevel = UnitOfWork.AccountingLevel.GetChildLevelFromManual(accountingManualId);

            if (childLevel == null)
                return new HashSet<AccountingManual>();

            return Context.AccountingManuals
                .Include(a => a.Level)
                .Where(
                    a =>
                        a.Number.StartsWith(accountingManual.Number) &&
                        a.AccountingManualId != accountingManualId &&
                        a.AccountingLevelId == childLevel.AccountingLevelId)
                .OrderBy(a => a.Number);
        }


        public IEnumerable<AccountingManual> GetManualsWithLevels()
            => Context.AccountingManuals
                .Include(l => l.Level)
                .OrderBy(a => a.Number);

        public AccountingManual GetManualWithLevel(int accountingManualId) => Context.AccountingManuals
            .Include(l => l.Level)
            .FirstOrDefault(a => a.AccountingManualId == accountingManualId);

        public string GetNumber(int accountingManualId)
        {
            var level = Context.AccountingManuals
                .Include(a => a.Level)
                .FirstOrDefault(a => a.AccountingManualId == accountingManualId)?.Level;

            var manual = Context.AccountingManuals
                .FirstOrDefault(a => a.AccountingManualId == accountingManualId);

            if (level == null)
            {
                var account = 01;

                while (Context.AccountingManuals.Any(a => a.Number == account.ToString()))
                    account++;

                return account.ToString();
            }

            var childLevel = Context.AccountingLevels.OrderBy(l => l.Digits)
                .FirstOrDefault(l => l.Digits > level.Digits);

            if (childLevel == null)
                return string.Empty;

            if (manual == null)
                throw new ArgumentNullException(nameof(manual));

            var number = long.Parse(manual.Number) * 10;

            var length = number.ToString().Length;

            while (length < childLevel.Digits)
            {
                number *= 10;
                length = number.ToString().Length;
            }

            while (Context.AccountingManuals.Any(a => a.Number == number.ToString()))
                number++;

            return number.ToString();
        }

        public AccountingManual GetManualStatements(int manualId)
            => Context.AccountingManuals
            .Include(a => a.AccountingManuals)
            .ThenInclude(a => a.AccountingManuals)
            .Include(a => a.Parent)
            .ThenInclude(p => p.Parent)
            .Include(a => a.BillBonds)
            .ThenInclude(b => b.BillBondDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.BillBondDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.BillBondDetails)
            .ThenInclude(b => b.BillBond)
            .Include(a => a.BillCashes)
            .ThenInclude(b => b.BillCashDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.BillCashDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.BillCashDetails)
            .ThenInclude(b => b.BillCash)
            .Include(a => a.ReceiptBonds)
            .ThenInclude(b => b.ReceiptBondDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.ReceiptBondDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.ReceiptBondDetails)
            .ThenInclude(b => b.ReceiptBond)
            .Include(a => a.ReceiptCashes)
            .ThenInclude(b => b.ReceiptCashDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.ReceiptCashDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.ReceiptCashDetails)
            .ThenInclude(b => b.ReceiptCash)
            .Include(a => a.Custodies)
            .ThenInclude(a => a.CustodyDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.CustodyDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.CustodyDetails)
            .ThenInclude(a => a.Custody)
            .Include(a => a.GovernmentBillCredits)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.GovernmentBillDebts)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.GovernmentBillExtraDebts)
            .ThenInclude(b => b.CostCenter)
            .Include(a => a.GovernmentBillCredits)
            .ThenInclude(b => b.Authorization)
            .Include(a => a.GovernmentBillDebts)
            .ThenInclude(b => b.Authorization)
            .Include(a => a.GovernmentBillExtraDebts)
            .ThenInclude(b => b.Authorization)
            .Include(a => a.EntryDetails)
            .ThenInclude(b => b.Entry)
            .FirstOrDefault(a => a.AccountingManualId == manualId);

        public AccountingManual GetManualEntries(int manualId)
            => Context.AccountingManuals
                .Include(a => a.AccountingManuals)
                .ThenInclude(a => a.AccountingManuals)
                .Include(a => a.Parent)
                .ThenInclude(p => p.Parent)
                .Include(a => a.EntryDetails)
                .ThenInclude(e => e.Entry)
                .FirstOrDefault(a => a.AccountingManualId == manualId);

        public IEnumerable<AccountingManual> GetManualAuthorization()
            => Context.AccountingManuals
                .Include(a => a.AccountingManuals)
                .ThenInclude(a => a.AccountingManuals)
                .Include(a => a.Parent)
                .ThenInclude(p => p.Parent)
                .Include(a => a.BillBonds)
                .ThenInclude(b => b.BillBondDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.BillBondDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.BillBondDetails)
                .ThenInclude(b => b.BillBond)
                .Include(a => a.BillCashes)
                .ThenInclude(b => b.BillCashDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.BillCashDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.BillCashDetails)
                .ThenInclude(b => b.BillCash)
                .Include(a => a.ReceiptBonds)
                .ThenInclude(b => b.ReceiptBondDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.ReceiptBondDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.ReceiptBondDetails)
                .ThenInclude(b => b.ReceiptBond)
                .Include(a => a.ReceiptCashes)
                .ThenInclude(b => b.ReceiptCashDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.ReceiptCashDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.ReceiptCashDetails)
                .ThenInclude(b => b.ReceiptCash)
                .Include(a => a.Custodies)
                .ThenInclude(a => a.CustodyDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.CustodyDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.CustodyDetails)
                .ThenInclude(a => a.Custody)
                .Include(a => a.GovernmentBillCredits)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.GovernmentBillDebts)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.GovernmentBillExtraDebts)
                .ThenInclude(b => b.CostCenter)
                .Include(a => a.GovernmentBillCredits)
                .ThenInclude(b => b.Authorization)
                .Include(a => a.GovernmentBillDebts)
                .ThenInclude(b => b.Authorization)
                .Include(a => a.GovernmentBillExtraDebts)
                .ThenInclude(b => b.Authorization)
                .OrderBy(a => a.Number);

        public IEnumerable<AccountingManual> GetManualsWithParents() => Context.AccountingManuals
            .Include(a => a.Parent)
            .ThenInclude(p => p.Parent)
            .OrderBy(a => a.Number);

        public bool ManualIsUsed(AccountingManual accountingManual)
            => Context.ManualIsUsed(accountingManual);

        public IEnumerable<AccountingManual> GetManualWithChilds(int accountingManualId)
        {
            var accountingManual = Context.AccountingManuals.Find(accountingManualId);

            if (accountingManual == null)
                return new HashSet<AccountingManual>();

            return Context.AccountingManuals
                .Include(a => a.Level)
                .Where(a => a.Number.StartsWith(accountingManual.Number))
                .OrderBy(a => a.Number);
        }

        public IEnumerable<AccountingManual> GetWithChildsAndEntries(int accountingManualId)
            => GetWithChildsAndEntries(accountingManualId, false);

        public IEnumerable<AccountingManual> GetWithChildsAndEntries(int accountingManualId, bool analyticalAccountsOnly)
        {
            var accountingManual = Context.AccountingManuals.Find(accountingManualId);

            if (accountingManual == null)
                return new HashSet<AccountingManual>();
            
            if (!analyticalAccountsOnly)
                return Context.AccountingManuals
                    .Include(a => a.EntryDetails)
                    .ThenInclude(d => d.Entry)
                    .Where(a => a.Number.StartsWith(accountingManual.Number))
                    .OrderBy(a => a.Number);

            var maxDigits = Context.AccountingLevels.OrderByDescending(l => l.Digits).First().Digits;

            return Context.AccountingManuals
                .Include(a => a.EntryDetails)
                .ThenInclude(d => d.Entry)
                .Where(a => a.Number.StartsWith(accountingManual.Number) && a.Number.Length >= maxDigits)
                .OrderBy(a => a.Number);
        }
        
        public IEnumerable<AccountingManual> GetAllWithEntries()
            => Context.AccountingManuals
                .Include(a => a.Level)
                .Include(a => a.EntryDetails)
                .ThenInclude(d => d.Entry)
                .OrderByDescending(a => a.Level.Digits);

        public bool NameIsExisted(string name)
            => Context.AccountingManuals.Any(a => a.Name == name);

        public bool NameIsExisted(string name, int idToExcept)
            => Context.AccountingManuals.Any(a => a.Name == name && a.AccountingManualId != idToExcept);

        public bool NumberIsExisted(string number)
            => Context.AccountingManuals.Any(a => a.Number == number);

        public bool NumberIsExisted(string number, int idToExcept)
            => Context.AccountingManuals.Any(a => a.Number == number && a.AccountingManualId != idToExcept);

        public bool IsAnalyticalAccount(int accountingManualId, bool singleAnalyticalLevel)
        {
            if (!singleAnalyticalLevel)
                return !Context.AccountingManuals.Any(a => a.ParentId == accountingManualId);

            var level = Context.AccountingLevels.OrderByDescending(l => l.Digits).First();

            var manual = Context.AccountingManuals.Find(accountingManualId);

            return manual?.AccountingLevelId == level.AccountingLevelId;
        }

        public bool IsAnalyticalAccount(AccountingManual accountingManual, bool singleAnalyticalLevel)
            => IsAnalyticalAccount(accountingManual.AccountingManualId, singleAnalyticalLevel);

        public decimal GetTotalBalance(int accountingManualId, bool singleAnalyticalLevel)
        {
            var accountingManual = Context.AccountingManuals.Find(accountingManualId);

            if (accountingManual == null)
                return 0;

            var maxDigits = Context.AccountingLevels.OrderByDescending(l => l.Digits).First().Digits;

            var manuals = singleAnalyticalLevel
                ? Context.AccountingManuals
                    .Where(a => a.Number.StartsWith(accountingManual.Number) && a.Number.Length >= maxDigits)
                    .ToList()
                : Context.AccountingManuals
                    .Where(a => a.Number.StartsWith(accountingManual.Number) && !a.AccountingManuals.Any())
                    .ToList();

            return GetTotalBalance(manuals);
        }

        private decimal GetTotalBalance(string number, int? costCenterId, bool singleAnalyticalLevel)
        {
            var maxDigits = Context.AccountingLevels.OrderByDescending(l => l.Digits).First().Digits;

            var manuals = singleAnalyticalLevel
                ? Context.AccountingManuals
                    .Where(a => a.Number.StartsWith(number) && a.Number.Length == maxDigits)
                    .ToList()
                : Context.AccountingManuals
                    .Where(a => a.Number.StartsWith(number) && !a.AccountingManuals.Any())
                    .ToList();

            return GetTotalBalance(manuals, costCenterId);
        }

        private decimal GetTotalBalance(IEnumerable<AccountingManual> accountingManuals, int? costCenterId = null)
            => accountingManuals.Select(
                a =>
                    new
                    {
                        accountingManual = a,
                        entryDetails =
                            costCenterId == null
                                ? Context.EntryDetails.Where(
                                    d =>
                                        d.AccountingManualId == a.AccountingManualId &&
                                        d.Entry.IsDeported).AsNoTracking().ToList()
                                : Context.EntryDetails.Where(
                                    e =>
                                        e.AccountingManualId == a.AccountingManualId &&
                                        e.Entry.IsDeported && e.CostCenterId == costCenterId).AsNoTracking().ToList()
                    })
                .Where(t => t.entryDetails.Any())
                .Select(
                    t =>
                        new
                        {
                            t,
                            totalDebt =
                                t.entryDetails.Sum(d => d.Debt) +
                                (t.accountingManual.DebtOrCredit == AccountingType.Debt
                                    ? t.accountingManual.Balance
                                    : 0)
                        })
                .Select(
                    t =>
                        new
                        {
                            t,
                            totalCredit =
                                t.t.entryDetails.Sum(d => d.Credit) +
                                (t.t.accountingManual.DebtOrCredit == AccountingType.Credit
                                    ? t.t.accountingManual.Balance
                                    : 0)
                        })
                .Select(
                    t =>
                        t.t.t.accountingManual.DebtOrCredit == AccountingType.Credit
                            ? t.totalCredit - t.t.totalDebt
                            : t.t.totalDebt - t.totalCredit).Sum();

        public decimal GetTotalBalance(AccountingManual accountingManual, bool singleAnalyticalLevel)
            => GetTotalBalance(accountingManual.AccountingManualId, singleAnalyticalLevel);

        public AccountingManual GetParentByNumber(string number)
        {
            var trimmedNumber = number.Trim();

            var parentLevel = Context.AccountingLevels
                .OrderByDescending(l => l.Digits)
                .FirstOrDefault(l => l.Digits < trimmedNumber.Length);

            if (parentLevel == null)
                return null;

            var parentNumber = trimmedNumber.Trim().Remove(parentLevel.Digits);

            return Context.AccountingManuals.FirstOrDefault(a => a.Number == parentNumber);
        }

        public decimal GetTotalEarnsAndLosses(int accountingManualId, int year, DateTime dateTo)
        {
            var manual = Context.AccountingManuals.FirstOrDefault(d => d.AccountingManualId == accountingManualId);

            if (manual == null)
                return 0;

            var lastLevel = Context.AccountingLevels.OrderByDescending(l => l.Digits).FirstOrDefault();

            var length = manual.Number.Length;

            decimal totalCredit = 0;
            decimal totalDebt = 0;

            var dateFrom = new DateTime(year, 1, 1);

            var accountingManual =
                Context.AccountingManuals.Where(
                    a => GetFirstChars(a.Number, length) == manual.Number && a.AccountingLevelId == lastLevel.AccountingLevelId)
                    .ToList();

            foreach (var account in accountingManual)
            {
                var detail =
                    Context.EntryDetails.FirstOrDefault(
                        d =>
                            d.AccountingManualId == account.AccountingManualId && d.Entry.Date >= dateFrom &&
                            d.Entry.Date <= dateTo);

                if (detail == null)
                    break;

                totalCredit += detail.Credit;
                totalDebt += detail.Debt;
            }
            return manual.DebtOrCredit == AccountingType.Credit
                ? totalCredit - totalDebt
                : totalDebt - totalCredit;
        }

        public decimal Calculate(string rule, int? costCenterId, bool singleAnalyticalLevel)
        {
            var dt = new DataTable();
            var numbers = "";
            var endValue = "";

            foreach (var val in rule)
            {
                long number;
                if (long.TryParse(val.ToString(), out number))
                {
                    // add to numbers holder
                    numbers += number;
                }
                else
                {
                    // add all holded value to endvalue after fetch
                    if (!string.IsNullOrWhiteSpace(numbers))
                        endValue += GetTotalBalance(numbers, costCenterId, singleAnalyticalLevel);

                    // empty numbers holder
                    numbers = "";

                    // next charechter will go to end value
                    endValue += val;
                }
            }

            // add all holded value to endvalue after fetch
            if (!string.IsNullOrWhiteSpace(numbers))
                endValue += GetTotalBalance(numbers, costCenterId, singleAnalyticalLevel);

            return Convert.ToDecimal(dt.Compute(endValue, ""));
        }

        public AccountingManual GetGrandManualByChildId(int accountingManualId)
        {
            var accountingManual = Context.AccountingManuals.Find(accountingManualId);

            if (accountingManual == null)
                return null;

            var grandLevelDigit = Context.AccountingLevels.OrderBy(l => l.Digits).First().Digits;

            var grandManualNumber = accountingManual.Number.Substring(0, grandLevelDigit);

            return Context.AccountingManuals.FirstOrDefault(a => a.Number == grandManualNumber);
        }

        public TreasuryAndBankBalanceDto GetTreasuryAndBankBalance(int accountingManualId)
        {
            var debtBalance = Context.BillBondDetails
                .Where(b => b.FromAccountingManualId == accountingManualId)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.Value,
                    Net = b.Net()
                }).ToList();

            debtBalance.AddRange(Context.GovernmentBills
                .Where(b => b.DebtAccountId == accountingManualId)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.Value + (b.ExtraValue ?? 0),
                    Net = b.Value + (b.ExtraValue ?? 0)
                }).ToList());


            debtBalance.AddRange(Context.BillCashDetails
                .Where(b => b.FromAccountingManualId == accountingManualId)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.Value,
                    Net = b.Net()
                }).ToList());


            debtBalance.AddRange(Context.CustodyDetails
                .Where(b => b.FromAccountingManualId == accountingManualId)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.Value,
                    Net = b.Net()
                }).ToList());


            debtBalance.AddRange(Context.ReceiptBonds
                .Where(b => b.FromAccountingManualId == accountingManualId)
                .Include(b => b.ReceiptBondDetails)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.ReceiptBondDetails.Sum(d => d.Value),
                    Net = b.ReceiptBondDetails.Sum(d => d.Net())
                }).ToList());


            debtBalance.AddRange(Context.ReceiptCashes
                .Where(b => b.FromAccountingManualId == accountingManualId)
                .Include(b => b.ReceiptCashDetails)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.ReceiptCashDetails.Sum(d => d.Value),
                    Net = b.ReceiptCashDetails.Sum(d => d.Net())
                }).ToList());


            var creditBalance = Context.ReceiptBondDetails
                .Where(b => b.ToAccountingManualId == accountingManualId)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.Value,
                    Net = b.Net()
                }).ToList();

            creditBalance.AddRange(Context.ReceiptCashDetails
                .Where(b => b.ToAccountingManualId == accountingManualId)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.Value,
                    Net = b.Net()
                }).ToList());

            creditBalance.AddRange(Context.BillBonds
                .Where(b => b.ToAccountingManualId == accountingManualId)
                .Include(b => b.BillBondDetails)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.BillBondDetails.Sum(d => d.Value),
                    Net = b.BillBondDetails.Sum(d => d.Net())
                }).ToList());


            creditBalance.AddRange(Context.GovernmentBills
                .Where(b => b.CreditAccountId == accountingManualId)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.TotalValue,
                    Net = b.TotalValue
                }).ToList());


            creditBalance.AddRange(Context.BillCashes
                .Where(b => b.ToAccountingManualId == accountingManualId)
                .Include(b => b.BillCashDetails)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.BillCashDetails.Sum(d => d.Value),
                    Net = b.BillCashDetails.Sum(d => d.Net())
                }).ToList());


            creditBalance.AddRange(Context.Custodies
                .Where(b => b.ToAccountingManualId == accountingManualId)
                .Include(b => b.CustodyDetails)
                .Select(b => new TreasuryAndBankBalanceDto()
                {
                    Value = b.CustodyDetails.Sum(d => d.Value),
                    Net = b.CustodyDetails.Sum(d => d.Net())
                }).ToList());

            debtBalance.AddRange(Context.EntryDetails
                .Where(
                    e =>
                        e.Entry.IsDeported &&
                        e.AccountingManualId == accountingManualId &&
                        e.Entry.Type == EntryType.Manual &&
                        e.Debt > 0)
                .Select(e => new TreasuryAndBankBalanceDto()
                {
                    Value = e.Debt,
                    Net = e.Debt
                }).ToList());

            creditBalance.AddRange(Context.EntryDetails
                .Where(
                    e =>
                        e.Entry.IsDeported &&
                        e.AccountingManualId == accountingManualId &&
                        e.Entry.Type == EntryType.Manual &&
                        e.Credit > 0)
                .Select(e => new TreasuryAndBankBalanceDto()
                {
                    Value = e.Credit,
                    Net = e.Credit
                }).ToList());

            creditBalance.AddRange(Context.GovernmentCustodies
                .Include(g => g.GovernmentCustodyDetails)
                .Where(g => g.Type == CustodyType.Recover && g.CreditAccountId == accountingManualId)
                .Select(g => new TreasuryAndBankBalanceDto()
                {
                    Value = g.GovernmentCustodyDetails.Sum(d => d.Value),
                    Net = g.GovernmentCustodyDetails.Sum(d => d.Value)
                }));

            creditBalance.AddRange(Context.GovernmentCustodies
                .Include(g => g.GovernmentCustodyDetails)
                .Where(g => g.Type == CustodyType.Close && g.CustodyAccountId == accountingManualId)
                .Select(g => new TreasuryAndBankBalanceDto()
                {
                    Value = g.GovernmentCustodyDetails.Sum(d => d.Value),
                    Net = g.GovernmentCustodyDetails.Sum(d => d.Value)
                }));

            debtBalance.AddRange(Context.GovernmentCustodyDetails
                .Where(d => d.DebtAccountId == accountingManualId)
                .Select(d => new TreasuryAndBankBalanceDto()
                {
                    Value = d.Value,
                    Net = d.Value,
                }));

            return new TreasuryAndBankBalanceDto()
            {
                Value = debtBalance.Sum(b => b.Value) - creditBalance.Sum(r => r.Value),
                Net = debtBalance.Sum(b => b.Net) - creditBalance.Sum(r => r.Net)
            };
        }

        public TreasuryAndBankBalanceDto GetTreasuryBalance(int accountingManualId, DateTime dateTo)
        {
            //var debtBalance = Context.BillBondDetails
            //    .Where(b => b.FromAccountingManualId == accountingManualId && b.BillBond.Date <= dateTo)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.Value,
            //        Net = b.Net()
            //    }).ToList();

            //debtBalance.AddRange(Context.GovernmentBills
            //    .Where(b => b.DebtAccountId == accountingManualId && b.Date<=dateTo)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.Value + (b.ExtraValue ?? 0),
            //        Net = b.Value + (b.ExtraValue ?? 0)
            //    }).ToList());


            //debtBalance.AddRange(Context.BillCashDetails
            //    .Where(b => b.FromAccountingManualId == accountingManualId && b.BillCash.Date <= dateTo)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.Value,
            //        Net = b.Net()
            //    }).ToList());


            //debtBalance.AddRange(Context.CustodyDetails
            //    .Where(b => b.FromAccountingManualId == accountingManualId && b.Custody.Date <= dateTo)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.Value,
            //        Net = b.Net()
            //    }).ToList());


            //debtBalance.AddRange(Context.ReceiptBonds
            //    .Where(b => b.FromAccountingManualId == accountingManualId && b.Date <= dateTo)
            //    .Include(b => b.ReceiptBondDetails)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.ReceiptBondDetails.Sum(d => d.Value),
            //        Net = b.ReceiptBondDetails.Sum(d => d.Net())
            //    }).ToList());


            //debtBalance.AddRange(Context.ReceiptCashes
            //    .Where(b => b.FromAccountingManualId == accountingManualId && b.Date <= dateTo)
            //    .Include(b => b.ReceiptCashDetails)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.ReceiptCashDetails.Sum(d => d.Value),
            //        Net = b.ReceiptCashDetails.Sum(d => d.Net())
            //    }).ToList());


            //var creditBalance = Context.ReceiptBondDetails
            //    .Where(b => b.ToAccountingManualId == accountingManualId && b.ReceiptBond.Date <= dateTo)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.Value,
            //        Net = b.Net()
            //    }).ToList();

            //creditBalance.AddRange(Context.ReceiptCashDetails
            //    .Where(b => b.ToAccountingManualId == accountingManualId && b.ReceiptCash.Date <= dateTo)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.Value,
            //        Net = b.Net()
            //    }).ToList());

            //creditBalance.AddRange(Context.BillBonds
            //    .Where(b => b.ToAccountingManualId == accountingManualId && b.Date <= dateTo)
            //    .Include(b => b.BillBondDetails)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.BillBondDetails.Sum(d => d.Value),
            //        Net = b.BillBondDetails.Sum(d => d.Net())
            //    }).ToList());

            //var ReconicelBond = Context.BankReconciliationDetails
            //   .Include(b => b.BankReconciliation)
            //   .Where(d => d.BankReconciliation.DateTo <= dateTo
            //   && d.BankReconciliation.BankAccountId == accountingManualId);
            //var sssss = ReconicelBond.Sum(r => r.Value);

            //var gaaa = Context.GovernmentBills
            //    .Where(b => b.CreditAccountId == accountingManualId && b.Date <= dateTo);

            var debtBalance = Context.CanceledBondesTemp.Where(d => d.CancelDate <= dateTo
               && d.BankAccountId == accountingManualId && d.Aprovel)//.Where(x => !gaaa.Any(e => e.BondNumber.Equals(x.BondNumber)))
               .Select(b => new TreasuryAndBankBalanceDto()
               {
                   Value = b.Value,
                   Net = b.Value,
               }).ToList(); 
            
            //creditBalance.AddRange(Context.GovernmentBills
            //    .Where(b => b.CreditAccountId == accountingManualId && b.Date <= dateTo)//.Where(x => !ReconicelBond.Any(e => e.BondNumber.Equals(x.BondNumber)))
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.TotalValue,
            //        Net = b.TotalValue
            //    }).ToList());
            var aaa1 = debtBalance.Sum(h => h.Value);
            //var fffS = creditBalance.Sum(l => l.Value);

            //creditBalance.AddRange(Context.BillCashes
            //    .Where(b => b.ToAccountingManualId == accountingManualId && b.Date <= dateTo)
            //    .Include(b => b.BillCashDetails)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.BillCashDetails.Sum(d => d.Value),
            //        Net = b.BillCashDetails.Sum(d => d.Net())
            //    }).ToList());


            //creditBalance.AddRange(Context.Custodies
            //    .Where(b => b.ToAccountingManualId == accountingManualId && b.Date <= dateTo)
            //    .Include(b => b.CustodyDetails)
            //    .Select(b => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = b.CustodyDetails.Sum(d => d.Value),
            //        Net = b.CustodyDetails.Sum(d => d.Net())
            //    }).ToList());

            debtBalance.AddRange(Context.EntryDetails
                .Where(
                    e =>
                        e.Entry.IsDeported &&
                        e.AccountingManualId == accountingManualId &&
                        //e.Entry.Type == EntryType.Manual &&
                        e.Debt > 0 &&
                        e.Entry.Date <= dateTo)
                .Select(e => new TreasuryAndBankBalanceDto()
                {
                    Value = e.Debt,
                    Net = e.Debt
                }).ToList());

            var creditBalance = Context.EntryDetails
                .Where(
                    e =>
                        e.Entry.IsDeported &&
                        e.AccountingManualId == accountingManualId &&
                       // e.Entry.Type == EntryType.Manual &&
                        e.Credit > 0 &&
                        e.Entry.Date <= dateTo)
                .Select(e => new TreasuryAndBankBalanceDto()
                {
                    Value = e.Credit,
                    Net = e.Credit
                }).ToList();

            //creditBalance.AddRange(Context.GovernmentCustodies
            //    .Include(g => g.GovernmentCustodyDetails)
            //    .Where(g => g.Type == CustodyType.Recover && g.CreditAccountId == accountingManualId && g.Date <= dateTo)
            //    .Select(g => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = g.GovernmentCustodyDetails.Sum(d => d.Value),
            //        Net = g.GovernmentCustodyDetails.Sum(d => d.Value)
            //    }));

            //creditBalance.AddRange(Context.GovernmentCustodies
            //    .Include(g => g.GovernmentCustodyDetails)
            //    .Where(g => g.Type == CustodyType.Close && g.CustodyAccountId == accountingManualId && g.Date <= dateTo)
            //    .Select(g => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = g.GovernmentCustodyDetails.Sum(d => d.Value),
            //        Net = g.GovernmentCustodyDetails.Sum(d => d.Value)
            //    }));

            //debtBalance.AddRange(Context.GovernmentCustodyDetails
            //    .Where(d => d.DebtAccountId == accountingManualId && d.GovernmentCustody.Date <= dateTo)
            //    .Select(d => new TreasuryAndBankBalanceDto()
            //    {
            //        Value = d.Value,
            //        Net = d.Value,
            //    }));
            var sss = debtBalance.Sum(b => b.Net);
            var dd = creditBalance.Sum(r => r.Net);
            return new TreasuryAndBankBalanceDto()
            {
                Value = debtBalance.Sum(b => b.Value) - creditBalance.Sum(r => r.Value),
                Net = debtBalance.Sum(b => b.Net) - creditBalance.Sum(r => r.Net)// -sssss
            };
        }
        public bool AnyAccountWithLongerDigits(short digits) => Context.AccountingManuals
            .Any(a => a.Number.Length >= digits);

        public bool Any() => Context.AccountingManuals.Any();
        public bool Any(AccountingLevel accountingLevel) => Any(accountingLevel.AccountingLevelId);

        public bool Any(short accountingLevelId) => Context.AccountingManuals
            .Any(a => a.AccountingLevelId == accountingLevelId);

        public int UnReconciliatedCount(int banksAkccountId)
        {
            var accountingManuals = GetChildrenFromManual(banksAkccountId).ToList();

            return accountingManuals.Aggregate(0, (current, manual)
                => current + Context.BillBonds
                    .Count(d => d.IsReconciled == false && d.ToAccountingManualId == manual.AccountingManualId)
                    + Context.BillBondDetails
                    .Count(d => d.IsReconciled == false && d.FromAccountingManualId == manual.AccountingManualId)
                    + Context.BillCashDetails
                    .Count(d => d.IsReconciled == false && d.FromAccountingManualId == manual.AccountingManualId)
                    + Context.ReceiptBonds
                    .Count(d => d.IsReconciled == false && d.FromAccountingManualId == manual.AccountingManualId)
                    + Context.ReceiptBondDetails
                    .Count(d => d.IsReconciled == false && d.ToAccountingManualId == manual.AccountingManualId)
                    + Context.ReceiptCashDetails
                    .Count(d => d.IsReconciled == false && d.ToAccountingManualId == manual.AccountingManualId)
                    + Context.GovernmentBills
                    .Count(d => d.IsReconciled == false && d.CreditAccountId == manual.AccountingManualId));
        }


        private static string GetFirstChars(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;

            maxLength = Math.Abs(maxLength);

            return value.Length <= maxLength
                ? value
                : value.Substring(0, maxLength);
        }

        public IEnumerable<AccountingManual> GetWithChildsAndEntries(int accountingManualId, DateTime dateFrom, DateTime dateTo)
          => GetWithChildsAndEntries(accountingManualId,dateFrom ,dateTo, false);
        public IEnumerable<AccountingManual> GetWithChildsAndEntries(int accountingManualId, DateTime dateFrom, DateTime dateTo, bool analyticalAccountsOnly)
        {
            var accountingManual = Context.AccountingManuals.Find(accountingManualId);

            if (accountingManual == null)
                return new HashSet<AccountingManual>();

            var entrys = Context.Entries
               .Include(d => d.EntryDetails)
               .ThenInclude(d => d.CostCenter)
               .Include(d => d.EntryDetails)
               .ThenInclude(e => e.AccountingManual)
               .Where(e => e.EntryDetails.Any(d => d.AccountingManualId == accountingManualId))
               .Where(e => e.EntryDetails.Any(d => d.Credit > 0 && d.AccountingManual.Number.StartsWith("02"))
                 || e.EntryDetails.Any(d => d.Debt > 0))
               .Where(
                   d => d.IsDeported
                       && d.Date.Date >= dateFrom.Date
                       && d.Date.Date <= dateTo.Date
               );
            
            var maxDigits = Context.AccountingLevels.OrderByDescending(l => l.Digits).First().Digits;
           // var minDigits = Context.AccountingLevels.OrderBy(l => l.Digits).First().Digits;

            if (!analyticalAccountsOnly)
                return Context.AccountingManuals
                    .Include(a => a.EntryDetails)
                    .ThenInclude(d => d.Entry)
                    .Where(a => a.EntryDetails.Any(m => entrys.Any(e=> e.EntryId== m.EntryId)))
                    .Where(a => !a.EntryDetails.Any(x => x.AccountingManualId == accountingManualId))
                    .OrderBy(a => a.Number);


            return Context.AccountingManuals
                .Include(a => a.EntryDetails)
                .ThenInclude(d => d.Entry)
                .Where(a => a.Number.StartsWith(accountingManual.Number) && a.Number.Length >= maxDigits)
                .OrderBy(a => a.Number);
        }


        IEnumerable<IAccountingManual> Erp.Accounting.Repository.IAccountingManualRepository.GetBanks()
        {
            var banks = UnitOfWork.Settings.Load().Banks;
            return GetChildrenFromManual(banks);
        }
    }
}