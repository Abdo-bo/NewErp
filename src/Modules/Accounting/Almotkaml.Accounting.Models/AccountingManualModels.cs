using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace Almotkaml.Accounting.Models
{
    public class AccountingManualReportModel
    {
        public short AccountingLevelId { get; set; }
        public IEnumerable<AccountingLevelListItem> AccountingLevelList { get; set; } = new HashSet<AccountingLevelListItem>();
        public IEnumerable<AccountingManualReportGridRow> Grid { get; set; } = new HashSet<AccountingManualReportGridRow>();
    }

    public class AccountingManualReportGridRow
    {
        public int AccountingManualId { get; set; }
        public string Number { get; set; }
        public string ManualName { get; set; }
        public string LevelName { get; set; }
        public AccountingType DebtOrCredit { get; set; }
        public decimal Balance { get; set; }
        public string OldNumber { get; set; }
        public int Year { get; set; }
        public override string ToString() => ManualName + "--" + Number;
    }

    public class AccountingManualIndexModel
    {
        public int AccountingManualId { get; set; }
        public short AccountingLevelId { get; set; }
        public short ChildLevelId { get; set; }
       // public string _DateModified { get; set; }
        public IEnumerable<AccountingLevelListItem> AccountingLevelList { get; set; } = new HashSet<AccountingLevelListItem>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public IList<AccountingManualGridRow> AccountingManualGrid { get; set; } = new List<AccountingManualGridRow>();
    }

    public class AccountingManualFormModel : IValidatable
    {
        public bool Confirm { get; set; }

        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages)
            , ErrorMessageResourceName = nameof(ValidationMessages.InvalidParentId))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelectFromList))]
        public int? ParentManualId { get; set; }

        public IEnumerable<AccountingManualGridRow> AccountingManualGrid { get; set; }
            = new HashSet<AccountingManualGridRow>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.AccountingLevelName))]
        public string AccountingLevelName { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AccountingManualName))]
        public string Name { get; set; }

        [Range(1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AccountingManualNumber))]
        public string Number { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, 2, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AccountingManualType))]
        public AccountingType DebtOrCredit { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.FirstTimeBalance))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.TrueOrZero))]
        public decimal Balance { get; set; }
        public string BalanceLyd() => Balance.ToLyd();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.OldNumber))]
        public string OldNumber { get; set; }

        [Range(1990, 3000, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.TrueYear))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Year))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        public int Year { get; set; }
        public IEnumerable<int> YearsList { get; set; } = new HashSet<int>();
        public bool CanEditYear { get; set; }
        public bool CanDebtOrCredit { get; set; }

        public bool CanSubmit { get; set; }
        public bool HaveAParent() => ParentManualId > 0;

        public void Validate(ModelState modelState)
        {
            long num;
            if (!long.TryParse(Number, out num))
                modelState.AddError(m => this.Number, SharedMessages.InvalidNumber);
        }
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
    }
    public class AccountingManualListItem
    {
        public int AccountingManualId { get; set; }
        public string Name { get; set; }
        public string Number { get; set; }
        public string NameAndNumber => Name + "--" + Number;
        public override string ToString() => NameAndNumber;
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
    //public class AccountingManualDoubleListForm
    //{
    //    public int AccountingManualId { get; set; }

    //    public string Name => Grid?.FirstOrDefault(a => a.AccountingManualId == AccountingManualId)
    //        ?.ToString();
    //    public string AccountingManualNumber => Grid?.FirstOrDefault(a => a.AccountingManualId == AccountingManualId)
    //        ?.Number;
    //    public string AccountingManualName => Grid?.FirstOrDefault(a => a.AccountingManualId == AccountingManualId)
    //        ?.ManualName;

    //    public IList<AccountingManualGridRow> Grid { get; set; }
    //        = new List<AccountingManualGridRow>();


    //    private IList<AccountingManualListItem> _list = new List<AccountingManualListItem>();
    //    public IList<AccountingManualListItem> List
    //    {
    //        get
    //        {
    //            Update();
    //            return _list;
    //        }
    //    }


    //    private short _minDigits;

    //    private short _maxDigitis;


    //    private void Update()
    //    {
    //        if (_minDigits > 0)
    //            return;

    //        _minDigits = (short)Grid.Min(g => g.Number.Length);

    //        var grandAccounts = Grid.Where(g => g.Number.Length == _minDigits).ToList();

    //        foreach (var account in grandAccounts)
    //            Grid.Remove(account);

    //        _list = grandAccounts.Select(g => new AccountingManualListItem()
    //        {
    //            Number = g.Number,
    //            AccountingManualId = g.AccountingManualId,
    //            Name = g.ManualName
    //        }).ToList();


    //    }

    //    private short MaxDigits
    //    {
    //        get
    //        {
    //            if (_maxDigitis > 0)
    //                return _maxDigitis;

    //            _maxDigitis = (short)Grid.Max(g => g.Number.Length);

    //            return _maxDigitis;
    //        }
    //    }

    //    public bool IsAnalytical(string number) => number != null && !Grid.Any(a => a.Number.StartsWith(number) && a.Number != number); // number.Length == MaxDigits;
    //    public decimal Balance { get; set; }
    //    public string BalanceLyd() => Balance.ToLyd();
    //}
}