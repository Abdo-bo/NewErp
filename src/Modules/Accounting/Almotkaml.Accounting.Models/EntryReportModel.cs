using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class EntryReportModel : IValidatable
    {
        // ali alherbade 6/5/2019
        public bool CanReDeport { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.FromDate))]
        public string DateFrom { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.ToDate))]
        public string DateTo { get; set; }


        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Number))]
        public string Number { get; set; }

        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        public int FromNumber { get; set; }
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        public int ToNumber { get; set; }
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        public int FromMonth { get; set; }
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        public int ToMonth { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.State))]
        public EntryState State { get; set; }
        public DateTime GetDateFrom()
        {
            var result = GetNumber();
            if (result.IsValid && result.Month != null)
                return new DateTime(DateTime.Now.Year, result.Month.Value, 1);

            return DateFrom.ToDateTime();
        }

        public DateTime GetDateTo()
        {
            var result = GetNumber();
            var date = DateTime.Now;
            if (result.IsValid && result.Month != null)
                return new DateTime(date.Year, result.Month.Value, DateTime.DaysInMonth(date.Year, result.Month.Value));

            return DateTo.ToDateTime();
        }

        public EntryNumberResult GetNumber() => new EntryNumberResult(Number);
        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<EntryReportGridRow> Grid { get; set; } = new HashSet<EntryReportGridRow>();
        public void Validate(ModelState modelState)
        {
            if (FromMonth > ToMonth)
                modelState.AddError(m => this.ToMonth, SharedMessages.InvalidDateRange);

            if (FromMonth == ToMonth && ToNumber <= FromNumber)
                modelState.AddError(SharedMessages.InvalidDateRange);
        }
    }

    public class EntryReportGridRow
    {
        public long EntryId { get; set; }
        public string Date { get; set; }
        public int Number { get; set; }
        public string Statement { get; set; }
        public string Type { get; set; }
        public decimal Debt { get; set; }
        public string DebtLyd() => Debt.ToLyd();
        public decimal Credit { get; set; }
        public string CreditLyd() => Credit.ToLyd();
        public string GetNumber() => Date.ToDateTime().Month + "-" + Number;
        public IEnumerable<EntryDetailGridRow> DetailGrid { get; set; } = new HashSet<EntryDetailGridRow>();
        //public IEnumerable<InfoReport> InfoReports { get; set; } = new HashSet<InfoReport>();

    }

    [Obsolete]
    public class EntryDetailReportGridRow
    {
        public decimal Credit { get; set; }
        public string CreditLyd() => Credit.ToLyd();
        public decimal Debt { get; set; }
        public string DebtLyd() => Debt.ToLyd();
        public string BondNumber { get; set; }
        public string Receiver { get; set; }
        public string AuthorizationNumber { get; set; }
        public string DocumentNumber { get; set; }
        public string Notes { get; set; }
        public string CostCenterName { get; set; }
        public string AccountingManualNameSon { get; set; }
        public string AccountingManualNumberSon { get; set; }
        public string AccountingManualNameFather { get; set; }
        public string AccountingManualNumberFather { get; set; }
        public string AccountingManualNameGrandfather { get; set; }
        public string AccountingManualNumberGrandfather { get; set; }

    }
}