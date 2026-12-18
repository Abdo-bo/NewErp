using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class ClosedDocumentIndexModel
    {
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }

        public ICollection<ClosedDocumentGridRow> ClosedDocumentGrid { get; set; } =
            new Collection<ClosedDocumentGridRow>();
        public DateTime GetDate()
        {
            DateTime date;
            if (!TryConvert.ToDate(Date, out date))
                date = DateTime.Now;

            return date;
        }
        public string SentType { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
    }

    public class ClosedDocumentGridRow
    {
        public long EntryId { get; set; }
        public string Date { get; set; }
        public EntryType Type { get; set; }
    }

    public class ClosedDocumentFormModel
    {
        public long EntryId { get; set; }

        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public IEnumerable<ClosedDocumentDetailGridRow> ClosedDocumentDetailGrid { get; set; } = new HashSet<ClosedDocumentDetailGridRow>();
    }

    public class ClosedDocumentDetailGridRow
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