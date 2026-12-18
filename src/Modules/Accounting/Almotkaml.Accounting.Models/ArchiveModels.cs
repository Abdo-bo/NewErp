using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class ArchiveModel
    {
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateFrom))]
        [Date]
        public string DateFrom { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateTo))]
        [Date]
        public string DateTo { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.EntryType))]
        public DocumentsType? DocumentsType { get; set; }
        public bool GovernmentBill { get; set; }
        public bool GovernmentCustody { get; set; }
        public bool ManualEntry { get; set; }

        public IEnumerable<ArchiveGridRow> ArchiveGrid { get; set; } = new HashSet<ArchiveGridRow>();

    }


    public class ArchiveGridRow
    {
        public long DocID { get; set; }
        public DocumentsType DocType { get; set; }
         public string EntryNumber { get; set; }
        public string Date { get; set; }
        public string CreditAccountingManualName { get; set; }
        public string DebtAccountingManualName { get; set; }
        public string Note { get; set; }
        public ICollection<long> ImageIDs { get; set; }
        public byte[] Img { get; set; }
        public string ImgName { get; set; }
       
    }

}