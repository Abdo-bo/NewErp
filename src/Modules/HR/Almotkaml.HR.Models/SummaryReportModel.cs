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
    public class SummaryReportModel
    {
        public IEnumerable<SummaryReportGridRow> Grid { get; set; } = new HashSet<SummaryReportGridRow>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clamp))]
        public bool ClampCheck { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.RewardAndExtraWork))]
        public bool SubsistenceCheck { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Premium))]
        public bool PremiumCheck { get; set; }
        public int ISadvanse { get; set; }
        public int IsLegal { get; set; }
        public int IsEndJob { get; set; }
        public bool IsSubsended { get; set; }
        public bool IsSubsendedSalary { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Unit))]
        public int? UnitId { get; set; }
        public IEnumerable<UnitListItem> UnitList { get; set; } = new HashSet<UnitListItem>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Division))]
        public int? DivisionId { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public IEnumerable<DivisionListItem> DivisionList { get; set; } = new HashSet<DivisionListItem>();
        [Display(ResourceType = typeof(Title),Name = nameof(Title.Department))]
        public int? DepartmentId { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int? CenterId { get; set; }
        public IEnumerable<CenterListItem> CenterList { get; set; } = new HashSet<CenterListItem>();
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),Name = nameof(Title.Month))]
        public int Month { get; set; }
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1950, 2250, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),Name = nameof(Title.Year))]
        public int Year { get; set; }
        public IEnumerable<DepartmentListItem> DepartmentList { get; set; } = new HashSet<DepartmentListItem>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.JobNumber))]
        public int JobNumber { get; set; }
        public IEnumerable<EmployeeGridRow> EmployeeGrid { get; set; } = new HashSet<EmployeeGridRow>();
        public IList<PremiumCheckListItem> PremiumCheckListItem { get; set; } = new List<PremiumCheckListItem>();
        public IList<PremiumCheckListItemReport> PremiumListReport { get; set; } = new List<PremiumCheckListItemReport>();
        public IList<PremiumAllListItem> PremiumCheckBounList { get; set; } = new List<PremiumAllListItem>();
        public IList<PremiumAllListItem> PremiumCheckDiscountList { get; set; } = new List<PremiumAllListItem>();
        public IList<PremiumAllListItem> PremiumCheckISAdvanceList { get; set; } = new List<PremiumAllListItem>();
        public IList<PremiumAllListItem> PremiumCheckSettingReport { get; set; } = new List<PremiumAllListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumCheckSalaryFormBounList { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumCheckSalaryFormDiscountList { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumCheckSalaryFormISAdvanceList { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public IList<PremiumAllSalaryFormListItem> PremiumCheckSettingSalaryFormReport { get; set; } = new List<PremiumAllSalaryFormListItem>();
        public int Row { get; set; }
        public int Col { get; set; }
        public decimal BonusesIsNotSubject { get; set; }
        public decimal DiscountsIsNotSubject { get; set; }
    }
        public class SummaryReportGridRow
        {
        public int EmployeeCount { get; set; }
        public int EmployeeStop { get; set; }
        public decimal EmployeesalaryStop { get; set; }
        public decimal EmployeeNet { get; set; }
        public decimal EmployeePremiumNet { get; set; }
        public decimal EmployeeSalaryCount { get; set; }
        public decimal CompanySalary { get; set; }
        public decimal SaveSalary { get; set; }
        public decimal Employeesetting { get; set; }

        public decimal PremiumHome { get; set; }
        public decimal Premiumscar { get; set; }

        public decimal Premiumdiscrimination { get; set; }
        public decimal PremiumTechar { get; set; }
        public decimal Reward { get; set; }
        public decimal PremiumOther { get; set; }
        public decimal Basic { get; set; }
        public decimal Advanced { get; set; }

        public decimal SettingSolidrty { get; set; }
        public decimal SettingGuarantee { get; set; }
        public decimal SettingJihad { get; set; }
        public decimal Settingin { get; set; }
        public decimal SettingMony { get; set; }
        public decimal SettingPunishment { get; set; }
        public decimal Settingstamp { get; set; }
        public decimal SettingAbsence { get; set; }
        public decimal Settingexpense { get; set; }
        public decimal SettingPresented { get; set; }
        public decimal SettingOther { get; set; }
        public decimal Settinginsurance { get; set; }
        public string TafKeet { get; set; }
        public string word { get; set; }
        public string Date { get; set; }
        public decimal Value { get; set; }
        public decimal Rest { get; set; }
        public decimal InstallmentValue { get; set; }
        public string DeductionDate { get; set; }

        public string IsclodseMessage { get; set; }
        public string DateSubsended { get; set; }
        public string dateSalary { get; set; }

        public bool Isubsended { get; set; }
        public bool SubsendedStatus { get; set; }
        public string SubsendedNote { get; set; }
        public string MonthDate { get; set; }
        public SalaryPremiumListItem salarypremium { get; set; }
        //public TemSalaryPremiumListItem salarypremium { get; set; }
        public DiscountOrBoun DiscountOrBoun { get; set; }
        public string PremiumumName { get; set; }
        public decimal ValuePremiumum { get; set; }
        public string DiscountName { get; set; }
        public decimal ValueDiscountm { get; set; }
        public int AdvancePaymentId { get; set; }
        public int choldrenCount { get; set; }

        public decimal SocialSecurityFund { get; set; }
        public int Boun { get; set; }
        public decimal DiscountTotal { get; set; }
        public decimal MawadaFund { get; set; }
        public string AdvancePaymentName { get; set; }
        public decimal AdvancePaymentValue { get; set; }
        public decimal SalaryTotal { get; set; }
        public decimal TaxSum { get; set; }
        public string DateSalary { get; set; }

        public decimal FinalSalaryLegal { get; set; }

        public decimal AdvancePaymentOutside { get; set; }
        public decimal AdvancePaymentInside { get; set; }
        public GuaranteeType GuaranteeType { get; set; }
        public decimal AdvancePremium { get; set; }
        public decimal ShareSum { get; set; }
        public string CostCenterName { get; set; }
        public int CostCenterId { get; set; }
        public string Tafkeet { get; set; }
        public decimal SituationOnNet { get; set; }
        public int EmployeeStat { get; set; }
        public decimal ExtraWorkConst { get; set; }
        public decimal SituationOnTotal { get; set; }
        public int BankBranchId { get; set; }
        public int BankId { get; set; }
        public string JobNumber { get; set; }
        public string financialnumberMinistry { get; set; }
        public string EmployeeID { get; set; }
        public int JobNumberAdvance { get; set; }

        public string Name { get; set; }
        public decimal SafeShare { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Absence { get; set; }
        public decimal SickVacation { get; set; }
        public decimal WithoutPay { get; set; }
        public decimal Sanction { get; set; }
        public decimal ExtraWork { get; set; }
        public decimal ExtraWorkVacation { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal SolidarityFund { get; set; }
        public decimal EmployeeShare { get; set; }
        public decimal CompanyShare { get; set; }
        public decimal SubjectSalary { get; set; }
        public decimal JihadTax { get; set; }
        public decimal IncomeTax { get; set; }                 // ضريبة الدخل
        public decimal GroupLife { get; set; }                       //الحياة الجماعي
        public decimal AdvancePayment { get; set; }               // السلف
        public decimal ExemptionTax { get; set; }
        public decimal PrepaidSalary { get; set; }
        public decimal AdvancePremiumInside { get; set; }
        public decimal AdvancePremiumOutside { get; set; }
        public decimal NetSalary { get; set; }
        public decimal StampTax { get; set; }
        public string BounName { get; set; }
        public decimal BounValue { get; set; }
        public string SecurityNumber { get; set; }
        public string FinancialNumber { get; set; }
        public decimal ExtraWorkFixed { get; set; }
        public decimal ExtraGeneralValue { get; set; }
        public decimal ExtraValue { get; set; }
        public string BondNumber { get; set; }
        public string EmployeeName { get; set; }
        public decimal FinalSalaryCertified { get; set; }

        public string BankName { get; set; }

        public decimal FinalySalary { get; set; }
        public string BankBranchName { get; set; }
        public int EvaluationDate { get; set; }
        public int EvaluationDate2 { get; set; }
        public int EvaluationDate3 { get; set; }

        public string NationaltyMother { get; set; }
        public string BookFamilySourceNumber { get; set; }

        public DateTime? DateQualification { get; set; }
        public string DegreeNote { get; set; }
        public string DonorFoundation { get; set; }
        public string FullName { get; set; }
        public string Specialty { get; set; }
        public Grade Evaluation { get; set; }
        public Grade Evaluation2 { get; set; }
        public Grade Evaluation3 { get; set; }
        public double EvaluationRatio { get; set; }
        public double EvaluationRatio2 { get; set; }
        public double EvaluationRatio3 { get; set; }
        public string QualificationTypeId { get; set; }

        public string Qualification { get; set; }
        public string EnglishFirstName { get; set; }
        public string EnglishLastName { get; set; }
        public string FatherName { get; set; }
        public string FirstName { get; set; }
        public string GrandfatherName { get; set; }
        public string LastName { get; set; }
        public string EnglishFatherName { get; set; }
        public string EnglishGrandfatherName { get; set; }
        public string MotherName { get; set; }
        public Gender Gender { get; set; }
        public string BirthDate { get; set; }
        public string BirthPlace { get; set; }
        public string NationalNumber { get; set; }
        public Religion Religion { get; set; }
        public string NationalityName { get; set; }
        public string BranchName { get; set; }
        public string PlaceName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Notes { get; set; }
        public SocialStatus SocialStatus { get; set; }
        public int ChildernCount { get; set; }
        public LibyanOrForeigner LibyanOrForeigner { get; set; }
        public BloodType BloodType { get; set; }
        public string BookletNumber { get; set; }
        public string BookletFamilyNumber { get; set; }
        public string BookletRegistrationNumber { get; set; }
        public string BookletIssueDate { get; set; }
        public string BookletIssuePlace { get; set; }
        public string BookletCivilRegistry { get; set; }
        public string PassportNumber { get; set; }
        public string PassportAutoNumber { get; set; }
        public string PassportIssueDate { get; set; }
        public string PassportIssuePlace { get; set; }
        public string IdentificationCardNumber { get; set; }
        public string IdentificationCardIssueDate { get; set; }
        public string IdentificationCardIssuePlace { get; set; }
        public string ContactInfoPhone { get; set; }
        public string ContactInfoNote { get; set; }
        public string ContactInfoNearKindr { get; set; }
        public string ContactInfoRelativeRelation { get; set; }
        public string ContactInfoNearPoint { get; set; }
        public string ContactInfoAddress { get; set; }
        public string ContactInfoWorkAddress { get; set; }
        public string DirectlyDate { get; set; } // تاريخ المباشرة
        public int Degree { get; set; } // درجة التوظيف
        public string JobName { get; set; }
        public JobType JobType { get; set; }
        public int JobNumberApproved { get; set; } // ر.و لدى الملاك الوظيفي
        public string CurrentSituationName { get; set; }
        public string UnitName { get; set; }
        public string DivisionName { get; set; }
        public string DepartmentName { get; set; }
        public int DegreeNow { get; set; }
        public string DateDegreeNow { get; set; } // تاريخ الدرجة
        public int DegreeLastResolutionNumber { get; set; }// رقم قرار اخر درجة
        public string DateMeritDegreeNow { get; set; } // تاريخ استحقاق الدرجة
        public int Bouns { get; set; } // العلاوات
        public int Bounshr { get; set; } // العلاوات

        public string DateBouns { get; set; } // تاريخ العلاوة
        public string DateMeritBouns { get; set; } // تاريخ استحقاق العلاوة
        public string AdjectiveEmployeeName { get; set; }
        public string AdjectiveEmployeeTypeName { get; set; }
        public string StaffingName { get; set; }
        public string StaffingTypeName { get; set; }
        public string CenterName { get; set; }
        public string ClassificationOnSearchingName { get; set; }
        public string ClassificationOnWorkName { get; set; }
        public int VacationBalance { get; set; }
        public string JobInfoNotes { get; set; }
        public AdjectiveMilitary AdjectiveMilitary { get; set; }
        public string MilitaryNumber { get; set; }
        public string Subunit { get; set; }
        public string Rank { get; set; }
        public string GranduationDate { get; set; }
        public string MotherUnit { get; set; }
        public string College { get; set; }
        public string DateOfAppointmentDecision { get; set; }   // تاريخ قرار التعين
        public string NumberOfAppointmentDecision { get; set; } // رقم قرار التعين

        public decimal Clamp { get; set; }                        //هيئات قضائية
        public decimal Subsistence { get; set; }                       // اعاشة
        public decimal Premium { get; set; }                  //مكافئات

        public decimal AccumulatedValue { get; set; } //المتراكم

        public decimal RewindValue { get; set; } //الترجيع
        public decimal Discound { get; set; }
        public decimal AllBouns { get; set; }
        public decimal RewardValue { get; set; }
        public decimal PremiumActive { get; set; }
        public decimal Alimony { get; set; }
        public string CourtName { get; set; }
        public IEnumerable<PremiumCheckListItemReport> PremiumListReport { get; set; } = new HashSet<PremiumCheckListItemReport>();

        public decimal TotalOtherDiscounts { get; set; }
        public decimal TotalOtherAdvance { get; set; }
        public decimal TotalOtherBonuses { get; set; }
        public decimal TotalDiscounts { get; set; }
        public decimal BonusesIsNotSubject { get; set; }
        public decimal DiscountsIsNotSubject { get; set; }

    }
    }
