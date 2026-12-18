using Almotkaml.Resources;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;
using System.Collections.Generic;
using Almotkaml.HR.Domain;
using System.Linq;
using Almotkaml.Extensions;

namespace Almotkaml.HR.Models
{
    public class AccountingModel
    {
        private Dictionary<int, string> _accountingManual;
        private Dictionary<int, string> AccountingManual
        {
            get
            {
                if (_accountingManual?.Any() ?? false)
                    return _accountingManual;

                _accountingManual = AccountingManualGrid
                    .ToDictionary(a => a.AccountingManualId, a => a.ToString());

                return _accountingManual;
            }
        }
        public IList<AccountingManualListItem> AccountingManualList { get; set; } = new List<AccountingManualListItem>();
        public IEnumerable<AccountingManualGridRow> AccountingManualGrid { get; set; } = new HashSet<AccountingManualGridRow>();
        public IList<AccountsListItem> AccountsList { get; set; } = new List<AccountsListItem>();
        public IEnumerable<PremiumAccountsGridRow> PremiumAccountsGrid { get; set; } = new HashSet<PremiumAccountsGridRow>();
        public IList<AccountingManualListItem> NewAccountingManualList { get; set; } = new List<AccountingManualListItem>();

    }

    public class AccountingManualGridRow
    {
        public int AccountingManualId { get; set; }
        public int? ParentManualId { get; set; }
        public int AccountingLevelId { get; set; }
        public string Number { get; set; }
        public string ManualName { get; set; }
        public string LevelName { get; set; }
        public override string ToString() => ManualName + "--" + Number;
        public bool IsSelected { get; set; }
    }
    public class AccountingManualListItem
    {
        public int AccountingManualId { get; set; }
        public string ManualName { get; set; }
    }
    public class AccountsListItem
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int? AccountingManualId { get; set; }
        public string AccountName { get; set; }
        public SalariesItems SalaryBill { get; set; }
    }
    public class AccountsSettingsListItem
    {
        public int ID { get; set; }
        public int PremiumId { get; set; }
        public string Name { get; set; }
        public int? AccountingManualId { get; set; }
        public string AccountName { get; set; }
        public SalariesItems SalaryBill { get; set; }
    }
    public class PremiumAccountsGridRow
    {
        public int PremiumId { get; set; }
        public string Name { get; set; }
        public DiscountOrBoun DiscountOrBoun { get; set; }
        public ISAdvancePremmium ISAdvancePremmium { get; set; }
        public IsTemporary IsTemporary { get; set; }
        public IsSubject IsSubject { get; set; }
        public IsFrozen IsFrozen { get; set; }
        public int ISValueInpect { get; set; }
        public int AccountingManualId { get; set; }
        public string ManualName { get; set; }
    }
    public class AccountingManualForm
    {
        public int AccountingManualId { get; set; }

        public string Name => Grid?.FirstOrDefault(a => a.AccountingManualId == AccountingManualId)
            ?.ToString();
        public string AccountingManualNumber => Grid?.FirstOrDefault(a => a.AccountingManualId == AccountingManualId)
            ?.Number;
        public string AccountingManualName => Grid?.FirstOrDefault(a => a.AccountingManualId == AccountingManualId)
            ?.ManualName;

        public IList<AccountingManualGridRow> Grid { get; set; }
            = new List<AccountingManualGridRow>();

        private short _maxDigitis;
        private short MaxDigits
        {
            get
            {
                if (_maxDigitis > 0)
                    return _maxDigitis;

                if (!Grid.Any())
                    return 0;

                _maxDigitis = (short)Grid.Max(g => g.Number.Length);

                return _maxDigitis;
            }
        }

        public bool SingleAnalyticalLevel { get; set; }
        public bool IsAnalytical(string number)
        {
            if (SingleAnalyticalLevel)
                return number != null && number.Length == MaxDigits;

            return !Grid.Any(r => r.Number.StartsWith(number) && r.Number != number);
        }

        public decimal Balance { get; set; }
        public string BalanceLyd() => Balance.ToLyd();
        public decimal Net { get; set; }
        public string NetLyd() => Net.ToLyd();
    }

}