using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
namespace Almotkaml.Accounting.Models
{
    //جدول الصكوك 
    public class BondModel
    {
        public long BondID { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public long BondNumber { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateBond))]
        public DateTime Date { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int BankAccountId { get; set; }
        public string BankAccountName { get; set; }
        public DateTime _DateCreated { get; set; }
        public DateTime _CreatedBy { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Receiver))]
        public string Receiver { get; set; } // اسم الجهة 
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }  // القيمة
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Note { get; set; }
        public IEnumerable<BondGrid> BondGrid { get; set; } = new HashSet<BondGrid>();
        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<CanceledBondsTempReportGrid> CanceledBondsGridReport { get; set; } = new HashSet<CanceledBondsTempReportGrid>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public int BillId { get; set; }
    }
    public class BondReportGrid
    {
        public int CanceledID { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public int BankAccountId { get; set; }
        public string BankAccountName { get; set; }
        public string UserName { get; set; }
        public string Receiver { get; set; } // اسم الجهة 
        public decimal Value { get; set; }  // القيمة
        public string Note { get; set; }
        public IEnumerable<CanceledBondsTempGrid> DetailGrid { get; set; } = new HashSet<CanceledBondsTempGrid>();
    }



    public class BondFormModel : IValidatable
    {
        public bool Confirm { get; set; }
        public bool CanSubmit { get; set; }
        public void Validate(ModelState modelState)
        {
            throw new NotImplementedException();
        }
    }
        public class BondGrid
    {
        public long BondID { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public int BankAccountId { get; set; }
        public string BankAccountName { get; set; }
        public string UserName { get; set; }
        public string Receiver { get; set; } // اسم الجهة 
        public decimal Value { get; set; }  // القيمة
        public string Category { get; set; }  
        public string Note { get; set; }
        //

    }
}

