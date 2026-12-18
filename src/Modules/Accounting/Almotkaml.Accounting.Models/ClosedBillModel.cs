using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class ClosedBillModel
    {
        [Display(ResourceType = typeof(SharedTitles),
          Name = nameof(SharedTitles.FromDate))]
        public string FromDate { get; set; }

        [Display(ResourceType = typeof(SharedTitles),
         Name = nameof(SharedTitles.ToDate))]
        public string ToDate { get; set; }
        public string BondNumber { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EntryType))]
        public DocumentType Type { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.State))]
        public EntryState EntryState { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int? BankAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<ClosedBillGridRow> Grid { get; set; } = new HashSet<ClosedBillGridRow>();
    }

    public class ClosedBillGridRow
    {
        public long BillId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string ToAccountingManualName { get; set; }
        public bool IsDeported { get; set; }
        public PaymentMethod Type { get; set; }
        public string Statement { get; set; }
        public decimal TotalValue { get; set; }
        public string Receiver { get; set; }
        public string BondNumber { get; set; }
    }

}
