using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum ApprovementType
    {
        // انواع الموافقات
        //ali alherbade 8-5-2019

        [Display(Name = nameof(Titles.GovernmentBill_AdminApproval),
           ResourceType = typeof(Titles))]
        adminApproval = 3, // موافقة مدير الادارة المالية
        [Display(Name = nameof(Titles.GovernmentBill_TreasuryApproval),
           ResourceType = typeof(Titles))]
        treasuryApproval = 2 ,// موافقة الخزنية
        [Display(Name = nameof(Titles.GovernmentBill_ReferencesApproval),
           ResourceType = typeof(Titles))]
        referencesApproval = 1, // موافقة المراجع المالي

             Non = 0,//لا شي
             Approval = 4,//اعتماد
             rejected = 5,// رفض
    }
}
