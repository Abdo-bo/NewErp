using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum EntryType
    {
        [Display(Name = nameof(Phrases.Unknown),
            ResourceType = typeof(Phrases))]
        Unknown = 0,

        [Display(Name = nameof(Phrases.ManualEntry),
            ResourceType = typeof(Phrases))]
        Manual = 1,

        [Display(Name = nameof(Phrases.BillCashEntry),
            ResourceType = typeof(Phrases))]
        BillCash = 2,

        [Display(Name = nameof(Phrases.BillBondEntry),
            ResourceType = typeof(Phrases))]
        BillBond = 3,

        [Display(Name = nameof(Phrases.ReceiptCashEntry),
            ResourceType = typeof(Phrases))]
        ReceiptCash = 4,

        [Display(Name = nameof(Phrases.ReceiptBondEntry),
            ResourceType = typeof(Phrases))]
        ReceiptBond = 5,

        [Display(Name = nameof(Phrases.ExternalEntry),
            ResourceType = typeof(Phrases))]
        External = 6,

        [Display(Name = nameof(Phrases.ClosingEntry),
            ResourceType = typeof(Phrases))]
        Close = 7,

        [Display(Name = nameof(Phrases.DepreciationEntry),
            ResourceType = typeof(Phrases))]
        Depreciation = 8,

        [Display(Name = nameof(Phrases.CustodyEntry),
            ResourceType = typeof(Phrases))]
        Custody = 9,

        [Display(Name = nameof(Phrases.DeportEntry),
            ResourceType = typeof(Phrases))]
        Deport = 10,

        [Display(Name = nameof(Phrases.RevenueEntry),
           ResourceType = typeof(Phrases))]
        Revenue = 11,

        [Display(Name = nameof(Phrases.CanceledBondeEntry),
          ResourceType = typeof(Phrases))]
        CanceledBonde = 12,

        [Display(Name = nameof(Phrases.Saleinvoce),
          ResourceType = typeof(Phrases))]
        Saleinvoce = 13,
    }
}