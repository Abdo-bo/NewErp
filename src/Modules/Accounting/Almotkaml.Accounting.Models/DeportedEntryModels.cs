using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class DeportedEntryIndexModel
    {
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }
        public IEnumerable<DeportedEntryGridRow> DeportedEntryGrid { get; set; } = new HashSet<DeportedEntryGridRow>();
        public DateTime GetDate()
        {
            DateTime date;
            if (!TryConvert.ToDate(Date, out date))
                date = DateTime.Now;

            return date;
        }
    }

    public class DeportedEntryGridRow
    {
        public long EntryId { get; set; }
        public string Date { get; set; }
        public EntryType Type { get; set; }
        public int Number { get; set; }
        public string GetNumber() => Number.ToYearlyNumber(Date);
    }

    public class DeportedEntryFormModel
    {
        public long EntryId { get; set; }

        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }
        public IEnumerable<DeportedEntryDetailGridRow> DeportedEntryDetailGrid { get; set; } = new HashSet<DeportedEntryDetailGridRow>();
        public int Number { get; set; }
        public string GetNumber() => Number.ToYearlyNumber(Date);
    }

    public class DeportedEntryDetailGridRow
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
    }
}