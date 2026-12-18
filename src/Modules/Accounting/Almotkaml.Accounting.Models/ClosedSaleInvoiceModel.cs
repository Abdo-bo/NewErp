using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class ClosedSaleInvoiceModel
    {
        [Display(ResourceType = typeof(SharedTitles),
          Name = nameof(SharedTitles.FromDate))]
        public string FromDate { get; set; }

        [Display(ResourceType = typeof(SharedTitles),
         Name = nameof(SharedTitles.ToDate))]
        public string ToDate { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.EntryType))]
        public DocumentType Type { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.State))]
        public EntryState EntryState { get; set; }


        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<ClosedSaleInvoiceBillGridRow> Grid { get; set; } = new HashSet<ClosedSaleInvoiceBillGridRow>();
    }

    public class ClosedSaleInvoiceBillGridRow
    {
        public long SaleInvoiceId { get; set; }
        public long Number { get; set; }
        public string Date { get; set; }
        public string Note { get; set; }
        public string ToAccountingManualName { get; set; }
        public string FromAccountingManualName { get; set; }
        public bool IsDeported { get; set; }
        public string Statement { get; set; }
        public decimal Value { get; set; }
        public string Receiver { get; set; }
        public decimal? Exchangee_Rate { get; set; }
        public PaymentMethod Type { get; set; }

    }

}
