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
    // add by ali alherbade 19-5-2019
    //جدول الصكوك الملغية
    public class CanceledBondsTempModel
    {
        public bool CanceledBondsTemp_AdminApproval { get; set; }         // اعتماد الادارة صلاحية 
        public bool AdminApproval { get; set; }         // اعتماد الادارة
        public int CanceledID { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        public string BondNumber { get; set; }
        [Date]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateBond))]
        public string Date { get; set; }
        [Date]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CancelDate))]
        public string CancelDate { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
            , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int BankAccountId { get; set; }
        public string BankAccountName { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages)
           , ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Receiver))]
        public int ReceiverAccountId => ReceiverAccount.AccountingManualId;
        public AccountingManualForm ReceiverAccount { get; set; } = new AccountingManualForm();
        public DateTime _DateCreated { get; set; }
        public DateTime _CreatedBy { get; set; }
        //add by ali alherbade 26-09-2019
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Receiver))]
        public string Receiver { get; set; } // اسم الجهة 
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }  // القيمة
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Note { get; set; }
        public IEnumerable<CanceledBondsTempGrid> CanceledBondsGrid1 { get; set; } = new HashSet<CanceledBondsTempGrid>();
        public IEnumerable<AccountingManualListItem> BankAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<AccountingManualListItem> ReceiverAccountList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<CanceledBondsTempReportGrid> CanceledBondsGridReport { get; set; } = new HashSet<CanceledBondsTempReportGrid>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool Confirm { get; set; }
        public bool CanClose { get; set; }
        public int BillId { get; set; }
        public bool Aprovel { get; set; }
        public string Division { get; set; }
        public string Branch { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Statement))]
        public string Statement { get; set; }
    }
    public class CanceledBondsTempReportGrid
    {//-----haithem 06-10-2019
        public int CanceledID { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public string CancelDate { get; set; }
        public int BankAccountId { get; set; }
        public string BankAccountName { get; set; }
        public string UserName { get; set; }
       
        public string Receiver { get; set; } // اسم الجهة 
        public decimal Value { get; set; }  // القيمة
                                            //
        public string Note { get; set; }
        //
       
        public IEnumerable<CanceledBondsTempGrid> DetailGrid { get; set; } = new HashSet<CanceledBondsTempGrid>();
    }



    public class CanceledBondsTempFormModel : IValidatable
    {

        public bool Confirm { get; set; }
        public bool CanDeport { get; set; }
        public bool CanReopen { get; set; }
        public bool CanClose { get; set; }
        public bool CanSubmit { get; set; }
        public bool IsClosed { get; private set; }

        public bool CanceledBondsTemp_AdminApproval { get; set; }         // اعتماد الادارة صلاحية 
        public bool AdminApproval { get; set; }         // اعتماد الادارة
        public void Validate(ModelState modelState)
        {
            throw new NotImplementedException();
        }
    }
        public class CanceledBondsTempGrid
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
        public bool Aprovel { get; set; }
        public bool IsClosed { get; set; }
        public string Note { get; set; }
        //

    }
}

