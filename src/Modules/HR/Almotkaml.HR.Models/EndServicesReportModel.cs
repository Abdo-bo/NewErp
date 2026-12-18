using Almotkaml.Attributes;
using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class EndServicesReportModel
    {
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        public IEnumerable<EndServicesReportGridRow> Grid { get; set; } = new HashSet<EndServicesReportGridRow>();

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),Name = nameof(SharedTitles.FromDate))]
        public string DateFrom { get; set; }       
        
        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles),Name = nameof(SharedTitles.ToDate))]
        public string DateTo { get; set; }        

        public string EmployeeName { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public int EmployeeId { get; set; }

        public string SocialSecurityFundBranch { get; set; }//فرع صندوق الضمان
        public string InsuranceNumber { get; set; }//رقم التأمين
        public string CompanySecurityNumber { get; set; }//الرقم الضماني الخاص بالجهة
        public string FeaaDate { get; set; }// ثبت على الفئة بتاريخ
        public string DegreeDate { get; set; } //صنف على الدرجة بتاريخ
        public string StartWorkAgain { get; set; }//إعيد للعمل
        public string QuitWorkDateFrom { get; set; }//إنقطع عن العمل من تاريخ
        public string QuitWorkDateTo { get; set; }//إنقطع عن العمل الى تاريخ
        public string QuitwWorkCuse { get; set; }//سبب الإنقطاع
        public string Notes { get; set; }//بيانات اخرى ترى جهة العمل إضافتها
    }

    public class EndServicesReportGridRow
    {
        public string Note { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string BirthDate { get; set; }
        public int? Degree { get; set; }
        public int? DegreeNow { get; set; }
        public string DecisionDate { get; set; }
        public string DecisionNumber { get; set; }
        public int? JobId { get; set; }
        public string JobName { get; set; }
        public PromotionStatus PromotionStatus { get; set; }
        public int? Bouns { get; set; }
        public int LeaveRemaining { get; set; } // المتبقي من رصيد الاجازة
        public decimal BasicSalary { get; set; }
        public decimal ExtraWork { get; set; }
        public decimal Reward { get; set; }
        public decimal TotalSalary { get; set; }
        public DateTime MonthDate { get; set; }
        public string CenterName { get; set; }
        public string SecurityNumber { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string FinancialNumber { get; set; }//الرقم المالي
        public string BondNumber { get; set; }
        public string Tafkeet { get; set; }
        public string BankName { get; set; }
        public string BankBranchName { get; set; }
        public string EndServicesDate { get; set; }
        public string NextExtraDate { get; set; }
        public string causeOfEndService { get; set; }
        public string DesignationResolutionDate { get; set; }
        public CauseOfEndService CauseOfEndService { get; set; } // سبب انهاء الخدمة
        public string GetCauseOfEndService()
        {
            switch (CauseOfEndService)
            {
                case CauseOfEndService.Death:
                    return Title.Deaths;
                case CauseOfEndService.EndCollaborator:
                    return Title.EndCollaborators;
                case CauseOfEndService.EndDelegation:
                    return Title.EndDelegations;
                case CauseOfEndService.EndEmptied:
                    return Title.EndEmptieds;
                case CauseOfEndService.EndService:
                    return Title.EndServices;
                case CauseOfEndService.Quit:
                    return Title.Quits;
                case CauseOfEndService.RetireOptional:
                    return Title.RetireOptionals;
                case CauseOfEndService.Retirement:
                    return Title.RetireOptionals;
                case CauseOfEndService.EndOut:
                    return Title.EndOut;
                default:
                    return "";
            }
        }
    }

}