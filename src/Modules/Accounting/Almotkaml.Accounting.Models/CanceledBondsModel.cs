using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.Accounting.Models
{
    // add by ali alherbade 19-5-2019
    //جدول الصكوك الملغية
    public class CanceledBondsModel
    {
        public int CanceledID { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public string BondNumber { get; set; }
        [Date]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateBond))]
        public string Date { get; set; }
        [Date]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateFrom))]
        public string DateFrom { get; set; }
        [Date]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateTo))]
        public string DateTo { get; set; }
        [Date]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CancelDate))]
        public string CancelDate { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int? BankAccountId { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public string BankAccountName { get; set; }
        public DateTime _DateCreated { get; set; }
        public DateTime _CreatedBy { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Receiver))]
        //add by ali alherbade 26-09-2019
        public string Receiver { get; set; } // اسم الجهة 
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }  // القيمة
                                            
        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<CanceledBondsGridList> CanceledBondsGrid { get; set; } = new HashSet<CanceledBondsGridList>();
    }

    public class CanceledBondsGridList
    {
        public int CanceledID { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public string CancelDate { get; set; }
        public int BankAccountId { get; set; }
        public string BankAccountName { get; set; }
        public string UserName { get; set; }
        //add by ali alherbade 26-09-2019
        public string Receiver { get; set; } // اسم الجهة 
        public decimal Value { get; set; }  // القيمة
        public string Note { get; set; }
        //

    }
}

