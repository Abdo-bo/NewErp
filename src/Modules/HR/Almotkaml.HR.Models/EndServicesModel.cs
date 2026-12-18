using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;
using System;

namespace Almotkaml.HR.Models
{
    public class EndServicesIndexModel
    {
        public IList<EndServicesGridRow> EndServicesGrid { get; set; } = new List<EndServicesGridRow>();

        public IEnumerable<LastSalariesReport> LastSalariesReport { get; set; } = new HashSet<LastSalariesReport>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanPrintHr { get; set; }
        public bool CanPrintSalary { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int? EndServicesId { get; set; }
    }

    public class EndServicesGridRow
    {
        public int EndServicesId { get; set; }
        public string DecisionDate { get; set; }
        public string DecisionNumber { get; set; }
        public string Cause { get; set; }
        public string Note { get; set; }
        public string TransferredTo { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        //public CauseOfEndService CauseOfEndService { get; set; }
        public string MoneyNumber { get; set; }
        public string Current { get; set; }
        public string NumberApp { get; set; }
        public string DateApp { get; set; }
        public string DirectleyDate { get; set; }       //تاريخ المباشرة
        public int? DegreeNow { get; set; } //تاريخ الدرجة

        public string Employeer { get; set; }           //اسم الموظف
        public string JobTiTle { get; set; }            //المسمى الوظيفي
        public string Notes { get; set; }               //ملاحظات

        public string JobClass { get; set; }
        public string JobNumber { get; set; }           //الرقم الوظيفي
        public string Name { get; set; }
        public string Center { get; set; }              // المركز
        public string Department { get; set; }          //الادارة 
        public string Division { get; set; }            //القسم
        public string Unit { get; set; }                //الوحدة
        public string NationalNumber { get; set; }      //رقم الوطني
        public string Qualification { get; set; }       //الموهل العلمي             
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

    public class EndServicesFormModel
    {
        public IEnumerable<LastSalariesReport> LastSalariesReport { get; set; } = new HashSet<LastSalariesReport>();
        public int EndServicesId { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        // ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionDate))]
        public string DecisionDate { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public string EmployeeName { get; set; }

     //   [Required(ErrorMessageResourceType = typeof(SharedMessages),
     //ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionNumber))]
        public string DecisionNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
       ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 9, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CauseEndServices))]
        public CauseOfEndService CauseOfEndService { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Cause { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.TransferredTo))]
        public string TransferredTo { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),Name = nameof(Title.EmployeeName))]
          
        public int EmployeeId { get; set; }  
        
         public string DeathDate { get; set; }
        public bool IsStillPay { get; set; }
        public string LastSalaryMonth { get; set; }

        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        public bool CanSubmit { get; set; }
        public VacationDecisionModel VacationDecisionModel { get; set; }

    }

    public class LastSalariesReport
    {

        public int EmployeeId { get; set; } // رصيد الاجازات
        public string EmployeeName { get; set; }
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
    }
    public class VacationDecisionModel
    {
        public int VacationDecisionId { get; set; }
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public int EmployeeId { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public string EmployeeName { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionNumber))]
        public string DecisionNumber { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionDate))]
        public string DecisionDate { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Days))]
        public int? Days { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Note))]
        public string Note { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        public IEnumerable<VacationDecisionGridRow> VacationDecisionGrid { get; set; } = new HashSet<VacationDecisionGridRow>();
    }
    public class VacationDecisionGridRow
    {
        public long VacationDecisionId { get; set; }
        public int Days { get; set; }
        public string DecisionNumber { get; set; }
        public string DecisionDate { get; set; }

    }
}
