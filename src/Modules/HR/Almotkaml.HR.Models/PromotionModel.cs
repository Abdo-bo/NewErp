using Almotkaml.Attributes;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.HR.Models
{
    //class PromotionModel
    //{
    //}

    public class PromotionModel
    {
        //public IEnumerable<PromotionGridRow> PromotionGrid { get; set; } = new HashSet<PromotionGridRow>();
        public IList<PromotionGridRow> PromotionGrid { get; set; } = new List<PromotionGridRow>();
        public IList<SettlementGridRow> SettlementGrid { get; set; } = new List<SettlementGridRow>();
        //public IList<ExtraordinaryGridRow> ExtraordinaryGrid { get; set; } = new List<ExtraordinaryGridRow>();
        public IEnumerable<JobListItem> JobList { get; set; } = new HashSet<JobListItem>();
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        public ExtraordinaryPromotionModel ExtraordinaryPromotionModel { get; set; } = new ExtraordinaryPromotionModel();

        public bool CanSubmit { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public int PromotionId { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }
        public string ExtraordinaryEmployeeName { get; set; }

        //[RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        //[Range(1, 24, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.DaysInMonth))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Degree))]
        public int? Degree { get; set; }
        public int? NewDueDegree { get; set; }
        public int? DueDegree { get; set; }
        public int? ExtraordinaryDueDegree { get; set; }
        
        [Display(ResourceType = typeof(Title),Name = nameof(Title.JobTitel))]
        public int? JobId { get; set; }
        public string  JobName { get; set; }
        public string ExtraordinaryJobName { get; set; }
        
        public int DegreeYears { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bouns))]
        public int? Bouns { get; set; }
        public int? ExtraordinaryBouns { get; set; }


        //[Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),Name = nameof(Title.PromotionStatus))]
        public PromotionStatus PromotionStatus { get; set; }   
         
        //[Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionNumber))]
        public string DecisionNumber { get; set; }
        
         public string LastDecisionNumber { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        //[Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionDate))]
        public string DecisionDate { get; set; }

        public string LastDecisionDate { get; set; }
        public string DueDecisionDate { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Note { get; set; }

        [Display(ResourceType = typeof(Title),
             Name = nameof(Title.SitionsNew))]
        public SiutiontnType Situons { get; set; }

        public EmploymentValuesModel EmploymentValues { get; set; }
        public SituationResolveJobModel SituationResolveJob { get; set; }



        public Adjective Adjective { get; set; }

        public string CurrentClassification { get; set; }

        public string HealthStatus { get; set; }


        public string OldJobNumber { get; set; }
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DirectlyDate))]
        public string DirectlyDate { get; set; } // تاريخ المباشرة




  

        public JobType JobType { get; set; }


        [Display(ResourceType = typeof(Title),Name = nameof(Title.DegreeNow))]
        public int? DegreeNow { get; set; }
        public int? ExtraordinaryDegreeNow { get; set; }

        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DateDegreeNow))]
        public string DateDegreeNow { get; set; } // تاريخ الدرجة
        public int? DegreeLastResolutionNumber { get; set; }// رقم قرار اخر درجة


        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DateMeritDegreeNow))]
        public string DateMeritDegreeNow { get; set; } // تاريخ استحقاق الدرجة

        public int? NewVal => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Year));
        public int? NewVal2 => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Month));
        public int NewVal3 => Convert.ToInt16((DateTime.Now.Month));
        public int NewVal1 => Convert.ToInt16((DateTime.Now.Year));
        public int Sum => Convert.ToInt16((NewVal1 - NewVal)) - 1;
        public int Sum1 => Convert.ToInt16((NewVal1 - NewVal));
        public int TenVal = 10;
        public int SituationResolveJobId;

        public int? NewVal4 => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Year + 4));
        public int? NewVal5 => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Year + 5));
        public int? NewVal7 => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Year + 7));

        [Display(ResourceType = typeof(Title),
           Name = nameof(Title.Bouns))]
        public int? Bounshr { get; set; } // العلاوات
        public decimal ? NewBasicSalary { get; set; } 
        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DateBouns))]
        public string DateBouns { get; set; } // تاريخ العلاوة


        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DateMeritBouns))]
        public string DateMeritBouns { get; set; } // تاريخ استحقاق العلاوة

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AdjectiveEmployee))]
        public int? AdjectiveEmployeeId { get; set; }

        public IEnumerable<AdjectiveEmployeeListItem> AdjectiveEmployeeList { get; set; }
            = new HashSet<AdjectiveEmployeeListItem>();


        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AdjectiveEmployeeType))]
        public int? AdjectiveEmployeeTypeId { get; set; }

        public IEnumerable<AdjectiveEmployeeTypeListItem> AdjectiveEmployeeTypeList { get; set; }
            = new HashSet<AdjectiveEmployeeTypeListItem>();



        public IEnumerable<CenterListItem> CenterList { get; set; } = new HashSet<CenterListItem>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ClassificationOnSearching))]
        public int? ClassificationOnSearchingId { get; set; }

        public IEnumerable<ClassificationOnSearchingListItem> ClassificationOnSearchingList { get; set; }
            = new HashSet<ClassificationOnSearchingListItem>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ClassificationOnWork))]
        public int? ClassificationOnWorkId { get; set; }

        public IEnumerable<ClassificationOnWorkListItem> ClassificationOnWorkList { get; set; }
            = new HashSet<ClassificationOnWorkListItem>();



        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.SerialNumber))]
        public int? SerialNumber { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.VacationBalance))]
        public int VacationBalance { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Notes { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Degree))]
        public ClampDegree? ClampDegree { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Degree))]
        public ClampDegree? DueClampDegree { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DegreeNow))]
        public ClampDegree? ClampDegreeNow { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.DegreeNow))]
        public ClampDegree? dueClampDegreeNow { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeClassification))]
        public SalayClassification? SalayClassification { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Redirection))]
        public Redirection Redirection { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.RedirectionNote))]
        public string RedirectionNote { get; set; }

        //*******************************************************************************
   

        public bool CanPromotion { get; set; }
        public bool CanSettlement { get; set; }

        //public IEnumerable<PromotionGridRow> PromotionGrid { get; set; } = new HashSet<PromotionGridRow>();
        public PromotionType PromotionType { get; set; }
        public PromotionSeason PromotionSeason { get; set; }


      
        [Display(ResourceType = typeof(Title), Name = nameof(Title.JobTitel))]
        public int? NewJobId { get; set; }


    }

    public class PromotionGridRow
    {
        public int PromotionId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public Employee Employee { get; set; }
        public string Degree { get; set; }
        public string DueDegree { get; set; }
        public PromotionStatus PromotionStatus { get; set; }
        public string DecisionNumber { get; set; }
        public string DecisionDate { get; set; }
        public string DueDecisionDate { get; set; }
        public string Note { get; set; }
        public int? Jobid { get; set; }
        public Job Job { get; set; }
        public int PromotionSettingID { get;  set; }
        public string JobNunber { get; set; }
        public string Jobname { get; set; }
    }
    public class SettlementGridRow
    {
        public int PromotionId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int? Degree { get; set; }
        public PromotionStatus PromotionStatus { get; set; }
        public string DecisionNumber { get; set; }
        public string DecisionDate { get; set; }
        public string Note { get; set; }
        public int? Jobid { get; set; }
        public Job Job { get; set; }
        public int PromotionSettingID { get; set; }
        public string JobNunber { get; set; }
        public string Jobmame { get; set; }
        public bool CANEDIT { get; set; }
    }
    public class ExtraordinaryGridRow
    {
        public int PromotionId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int? Degree { get; set; }
        public PromotionStatus PromotionStatus { get; set; }
        public string DecisionNumber { get; set; }
        public string DecisionDate { get; set; }
        public string Note { get; set; }
        public int? Jobid { get; set; }
        public Job Job { get; set; }
        public int PromotionSettingID { get; set; }
        public string JobNunber { get; set; }
        public string Jobname { get; set; }
        public bool CANEDIT { get; set; }

    }

    public class ExtraordinaryPromotionModel
    {
        //public IEnumerable<PromotionGridRow> PromotionGrid { get; set; } = new HashSet<PromotionGridRow>();
        public IList<PromotionGridRow> PromotionGrid { get; set; } = new List<PromotionGridRow>();
        public IList<SettlementGridRow> SettlementGrid { get; set; } = new List<SettlementGridRow>();
        public IList<ExtraordinaryGridRow> ExtraordinaryGrid { get; set; } = new List<ExtraordinaryGridRow>();
        public IEnumerable<JobListItem> JobList { get; set; } = new HashSet<JobListItem>();
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        public bool CanSubmit { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public int PromotionId { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }
        public string ExtraordinaryEmployeeName { get; set; }

        //[RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        //[Range(1, 24, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.DaysInMonth))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Degree))]
        public int? Degree { get; set; }
        public int? DueDegree { get; set; }
        public int? ExtraordinaryDueDegree { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.JobTitel))]
        public int? JobId { get; set; }
        public string JobName { get; set; }
        public string ExtraordinaryJobName { get; set; }

        public int DegreeYears { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bouns))]
        public int? Bouns { get; set; }
        public int? ExtraordinaryBouns { get; set; }


        //[Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.PromotionStatus))]
        public PromotionStatus PromotionStatus { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionNumber))]
        public string DecisionNumber { get; set; }

        public string LastDecisionNumber { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        //[Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DecisionDate))]
        public string DecisionDate { get; set; }
        public decimal? NewBasicSalary { get; set; }
        public string LastDecisionDate { get; set; }
        public string DueDecisionDate { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Note { get; set; }

        [Display(ResourceType = typeof(Title),
             Name = nameof(Title.SitionsNew))]
        public SiutiontnType Situons { get; set; }

        public EmploymentValuesModel EmploymentValues { get; set; }
        public SituationResolveJobModel SituationResolveJob { get; set; }



        public Adjective Adjective { get; set; }

        public string CurrentClassification { get; set; }

        public string HealthStatus { get; set; }


        public string OldJobNumber { get; set; }
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DirectlyDate))]
        public string DirectlyDate { get; set; } // تاريخ المباشرة






        public JobType JobType { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.DegreeNow))]
        public int? DegreeNow { get; set; }
        public int? ExtraordinaryDegreeNow { get; set; }

        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DateDegreeNow))]
        public string DateDegreeNow { get; set; } // تاريخ الدرجة
        public int? DegreeLastResolutionNumber { get; set; }// رقم قرار اخر درجة


        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DateMeritDegreeNow))]
        public string DateMeritDegreeNow { get; set; } // تاريخ استحقاق الدرجة

        public int? NewVal => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Year));
        public int? NewVal2 => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Month));
        public int NewVal3 => Convert.ToInt16((DateTime.Now.Month));
        public int NewVal1 => Convert.ToInt16((DateTime.Now.Year));
        public int Sum => Convert.ToInt16((NewVal1 - NewVal)) - 1;
        public int Sum1 => Convert.ToInt16((NewVal1 - NewVal));
        public int TenVal = 10;
        public int SituationResolveJobId;

        public int? NewVal4 => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Year + 4));
        public int? NewVal5 => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Year + 5));
        public int? NewVal7 => Convert.ToInt16((Convert.ToDateTime(DateDegreeNow).Date.Year + 7));

        [Display(ResourceType = typeof(Title),
           Name = nameof(Title.Bouns))]
        public int? Bounshr { get; set; } // العلاوات

        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DateBouns))]
        public string DateBouns { get; set; } // تاريخ العلاوة


        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.DateMeritBouns))]
        public string DateMeritBouns { get; set; } // تاريخ استحقاق العلاوة

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AdjectiveEmployee))]
        public int? AdjectiveEmployeeId { get; set; }

        public IEnumerable<AdjectiveEmployeeListItem> AdjectiveEmployeeList { get; set; }
            = new HashSet<AdjectiveEmployeeListItem>();


        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AdjectiveEmployeeType))]
        public int? AdjectiveEmployeeTypeId { get; set; }

        public IEnumerable<AdjectiveEmployeeTypeListItem> AdjectiveEmployeeTypeList { get; set; }
            = new HashSet<AdjectiveEmployeeTypeListItem>();



        public IEnumerable<CenterListItem> CenterList { get; set; } = new HashSet<CenterListItem>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ClassificationOnSearching))]
        public int? ClassificationOnSearchingId { get; set; }

        public IEnumerable<ClassificationOnSearchingListItem> ClassificationOnSearchingList { get; set; }
            = new HashSet<ClassificationOnSearchingListItem>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ClassificationOnWork))]
        public int? ClassificationOnWorkId { get; set; }

        public IEnumerable<ClassificationOnWorkListItem> ClassificationOnWorkList { get; set; }
            = new HashSet<ClassificationOnWorkListItem>();



        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.SerialNumber))]
        public int? SerialNumber { get; set; }


        [Display(ResourceType = typeof(Title), Name = nameof(Title.VacationBalance))]
        public int VacationBalance { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Notes { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Degree))]
        public ClampDegree? ClampDegree { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Degree))]
        public ClampDegree? DueClampDegree { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DegreeNow))]
        public ClampDegree? ClampDegreeNow { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeClassification))]
        public SalayClassification? SalayClassification { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Redirection))]
        public Redirection Redirection { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.RedirectionNote))]
        public string RedirectionNote { get; set; }

        //*******************************************************************************


        public bool CanPromotion { get; set; }
        public bool CanSettlement { get; set; }

        //public IEnumerable<PromotionGridRow> PromotionGrid { get; set; } = new HashSet<PromotionGridRow>();
        public PromotionType PromotionType { get; set; }
        public PromotionSeason PromotionSeason { get; set; }



        [Display(ResourceType = typeof(Title), Name = nameof(Title.JobTitel))]
        public int? NewJobId { get; set; }


    }



}
