using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class ExternalEntryIndexModel : IValidatable
    {
        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }
        public IList<ExternalEntryGridRow> ExternalEntryGrid { get; set; } = new List<ExternalEntryGridRow>();
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }

        public void Validate(ModelState modelState)
        {
            if (ExternalEntryGrid.Any(r => r.IsSelected))
                return;

            modelState.AddError(ValidationMessages.NoItemSelected);
        }
    }

    public class ExternalEntryGridRow
    {
        public long EntryId { get; set; }
        public string Date { get; set; }
        public int Number { get; set; }
        public string GetNumber() => Date.ToDateTime().Month + "-" + Number;
        public string Type { get; set; }
        public bool IsCloseable { get; set; }
        public string Statement { get; set; }
        public bool IsDeported { get; set; }
        public bool IsSelected { get; set; }
    }

    public class ExternalEntryFormModel
    {
        public long EntryId { get; set; }

        [Display(ResourceType = typeof(SharedTitles),
            Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public IEnumerable<ExternalEntryDetailGridRow> ExternalEntryDetailGrid { get; set; } = new HashSet<ExternalEntryDetailGridRow>();
    }

    public class ExternalEntryDetailGridRow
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