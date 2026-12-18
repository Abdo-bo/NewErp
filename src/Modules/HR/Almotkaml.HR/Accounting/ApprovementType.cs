using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR
{
    public enum ApprovementType
    {
        // انواع الموافقات
     
        [Display(Name = nameof(Titles.GovernmentBill_AdminApproval),  ResourceType = typeof(Titles))]
        adminApproval = 3, // موافقة مدير الادارة المالية
        [Display(Name = nameof(Titles.GovernmentBill_TreasuryApproval), ResourceType = typeof(Titles))]
        treasuryApproval = 2,// موافقة الخزنية
        [Display(Name = nameof(Titles.GovernmentBill_ReferencesApproval), ResourceType = typeof(Titles))]
        referencesApproval = 1, // موافقة المراجع المالي
        [Display(Name = nameof(Titles.Non), ResourceType = typeof(Titles))]
        Non = 0,//لا شي
        [Display(Name = nameof(Titles.Approval), ResourceType = typeof(Titles))]
        Approval = 4,//اعتماد
        [Display(Name = nameof(Titles.Rejected), ResourceType = typeof(Titles))]
        Rejected = 5,// رفض
    }
}