using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Accounting.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class ManualEntryFormModel : IValidatable
    {
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Statement))]
        public string Statement { get; set; }
        public long EntryId { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }

        public string Number { get; set; }

        public ICollection<long> ImageIds { get; set; } = new HashSet<long>();
        public IList<byte[]> SavedImages { get; set; } = new List<byte[]>();

        public bool CanSubmit { get; set; }
        public bool CanDeport { get; set; }
        public bool CanChangeNumber { get; set; }
        public long? BondNumber { get; set; }
        public bool CanChangeBondSequence { get; set; }
        public bool CanReopen { get; set; }
        public bool ReadyForDeport => Differential() == 0;
        public IList<ManualEntryDetailGridRow> Grid { get; set; } = new List<ManualEntryDetailGridRow>();
        public IList<AccountingManualGridRow> AccountingManualGrid { get; set; } = new List<AccountingManualGridRow>();
        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();

        public string DifferentialLyd() => Differential().ToLyd();
        public decimal Differentialdec() => Differential();
        public decimal Differential()
        {
            var sumDebt = Grid.Sum(d => d.Debt) ?? 0;
            var sumCredit = Grid.Sum(d => d.Credit) ?? 0;

            var total = sumDebt - sumCredit;

            return Math.Abs(total);
        }

        public long EntryDetailId { get; set; }

        public void AddRow() => Grid.Add(new ManualEntryDetailGridRow(CostCenterList, AccountingManualGrid));

        public void RemoveRow(int index)
        {
            if (index < 0)
                return;

            if (Grid.Count < index)
                return;

            var row = Grid[index];

            if (row.AccountingManualId > 0)
                return;

            Grid.Remove(row);
        }

        public EntryNumberField EvaluteNumber()
        {
            var result = new EntryNumberField(Date, Number);
            Date = result.IsValid ? result.Date : Date;
            return result;
        }

        public void Validate(ModelState modelState)
        {
            if (!Grid.Any())
                modelState.AddError(ValidationMessages.GridShouldContainDetails);

            var row = Grid.FirstOrDefault(r => (r.Credit > 0 && r.Debt > 0) || r.Credit == r.Debt);

            if (row != null)
            {
                var index = Grid.IndexOf(row);
                modelState.AddError(m => this.Grid[index].Debt, ValidationMessages.CannotHaveBothDebtAndCredit);
                modelState.AddError(m => this.Grid[index].Credit, ValidationMessages.CannotHaveBothDebtAndCredit);
            }

            //var field = EvaluteNumber();

            //if (field.IsValid)
            //    return;

            //modelState.AddError(m => this.Date, ValidationMessages.EntryDateDoesntMatch);
            //modelState.AddError(m => this.Date, ValidationMessages.EntryDateDoesntMatch);
        }

     

    }

    public class ManualEntryDetailGridRow
    {
        public ManualEntryDetailGridRow()
        {
        }
        public ManualEntryDetailGridRow(IList<CostCenterListItem> centerList, IList<AccountingManualGridRow> accountingManualGrid)
        {
            CostCenterList = centerList;
            ManualForm.Grid = accountingManualGrid;
        }
        public long EntryDetailId { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.TrueOrZero))]
        [Display(ResourceType = typeof(Phrases),
            Name = nameof(Phrases.Debt))]
        public decimal? Debt { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.TrueOrZero))]
        [Display(ResourceType = typeof(Phrases),
            Name = nameof(Phrases.Credit))]
        public decimal? Credit { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DocumentNumber))]
        public string DocumentNumber { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Notes))]
        public string Notes { get; set; }

        [Range(1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AccountingManualName))]
        public int AccountingManualId => ManualForm.AccountingManualId;
        public int AccountingManualParent { get; set; }
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BondNumber))]
        public bool Confirm { get; set; }
        public long? BondNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BeginSequence))]
        public long? BondBeginSequence { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.EndSequence))]
        public long? BondEndSequence { get; set; }
        public AccountingManualForm ManualForm { get; set; } = new AccountingManualForm();

        //[Range(1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.CostCenter))]
        public int CostCenterId
        {
            get { return CostCenterList.Count == 1 ? CostCenterList.First().CostCenterId : _costCenterId; }
            set { _costCenterId = value; }
        }
        private int _costCenterId;
        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();
        public InfoReport InfoReport { get; set; }
        public EntryResultValue GetValueResult()
        {
            decimal value;
            AccountingType type;

            if (Debt.GetValueOrDefault() > 0)
            {
                value = Debt.GetValueOrDefault();
                type = AccountingType.Debt;
            }
            else
            {
                value = Credit.GetValueOrDefault();
                type = AccountingType.Credit;
            }

            return new EntryResultValue()
            {
                Value = value,
                Type = type
            };
        }
        public bool BondSequenceAreValid(ModelState modelState)
        {
            if (BondEndSequence > BondBeginSequence && BondBeginSequence > 0)
                return true;

            modelState.AddError(m => this.BondBeginSequence, ValidationMessages.BondNumberShouldBeUpdated);
            return false;
        }
    }

    public struct EntryNumberField
    {
        public int Number { get; }
        public string Date { get; }
        public bool IsValid { get; }
        public EntryNumberField(string dateString, string number)
        {
            Date = string.Empty;
            Number = 0;
            IsValid = false;

            var date = dateString.ToDateTime();

            if (date.Year < 1900 || date.Year > 3000)
                return;

            if (!number.Contains("-"))
                return;

            var nums = number.Split('-');

            var monthString = nums[0];
            var entryNumberString = nums[1];

            int month;
            int entryNumber;

            if (!int.TryParse(monthString, out month))
                return;

            if (!int.TryParse(entryNumberString, out entryNumber))
                return;

            if (month < 1 || month > 12)
                return;

            Date = new DateTime(date.Year, month, date.Day).FormatToString();
            Number = entryNumber;
            IsValid = true;
        }
    }
}
