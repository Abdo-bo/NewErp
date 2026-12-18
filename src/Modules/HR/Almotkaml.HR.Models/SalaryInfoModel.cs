using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class SalaryInfoIndexModel
    {
        
             public IEnumerable<SalaryInfoFormModel> SalaryInfoForm{ get; set; } = new HashSet<SalaryInfoFormModel>();
        public IEnumerable<SalaryInfoGridRow> SalaryInfoGrid { get; set; } = new HashSet<SalaryInfoGridRow>();
        public SalaryInfoSearch SalaryInfoSearch { get; set; }
        public bool CanSubmit { get; set; }
        public bool CanTransition { get; set; }
        
        public bool CanEditeEmployee { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Department))]
        public int? DepartmentId { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int? CenterId { get; set; }
        public IEnumerable<CenterListItem> CenterList { get; set; } = new HashSet<CenterListItem>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Unit))]
        public int? UnitId { get; set; }
        public IEnumerable<UnitListItem> UnitList { get; set; } = new HashSet<UnitListItem>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Division))]
        public int? DivisionId { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DegreeNow))]
        public ClampDegree? ClampDegreeNow { get; set; }
        public IEnumerable<DepartmentListItem> DepartmentList { get; set; } = new HashSet<DepartmentListItem>();
        public IEnumerable<DivisionListItem> DivisionList { get; set; } = new HashSet<DivisionListItem>();

    }
    public class SalaryInfoGridRow
    {
        public bool Active { get; set; }
        public string FinancialNumber { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public decimal BasicSalary { get; set; }
        public string JobNumber { get; set; }
        public bool Edit { get; set; }
    }
    public class TemEmployeePremiumListItemEE
    {
        public int EmployeeId { get; set; }
        public int PremiumId { get; set; }
        public decimal Value { get; set; }
        public decimal alllValue { get; set; }
        public ISAdvancePremmium ISAdvancePremmium { get; set; }
        public int Inspect { get; set; }
        public IsTemporary IsTemporary { get; set; }

    }
    public class NotTemEmployeePremiumListItemEE
    {
        public int EmployeeId { get; set; }
        public int PremiumId { get; set; }
        public decimal Value { get; set; }
        public decimal alllValue { get; set; }
        public ISAdvancePremmium ISAdvancePremmium { get; set; }
        public int Inspect { get; set; }
        public IsTemporary IsTemporary { get; set; }
    }
    public class SalaryInfoFormModel
    {
        public int EmployeeId { get; set; }
        public bool IsDesignation { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeName))]
        public string EmployeeName { get; set; }  

        [Display(ResourceType = typeof(Title),Name = nameof(Title.DegreeNow))]
        public int? DegreeNow { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DegreeNow))]
        public string ClampDegreeNow { get; set; }
        [Display(ResourceType = typeof(Title),Name = nameof(Title.Bouns))]
        public int? Bouns { get; set; } // ا    
        
        //الدرجة من الخزانة
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DegreeNow))]
        public int? FinancialDegree { get; set; }
       //العلاوة من الخزانة
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bouns))]
        public int? FinancialBouns { get; set; } // 

        [Display(ResourceType = typeof(Title),Name = nameof(Title.Bounshr))]
        public int? Bounshr { get; set; } // العلاوات   

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int BankId { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Court))]
        public int? CourtId { get; set; }
        public IList<SalaryAdvancePymentListItem> SalaryAdvancPremiumListNewValues { get; set; } = new List<SalaryAdvancePymentListItem>();
        public IList<SalaryAdvancePymentListItem> SalaryAdvancPremiumList { get; set; } = new List<SalaryAdvancePymentListItem>();

        public IEnumerable<BankListItem> BankList { get; set; } = new HashSet<BankListItem>();
        public IEnumerable<BankBranchListItem> BankBranchList { get; set; } = new HashSet<BankBranchListItem>();
        public IEnumerable<CourtListItem> CourtList { get; set; } = new HashSet<CourtListItem>();
        public ICollection<TemporaryPremiumList> TemporaryList { get; set; } = new HashSet<TemporaryPremiumList>();

        public ICollection<NotTemporaryPremiumList> NotTemporaryList { get; set; } = new HashSet<NotTemporaryPremiumList>();
        public ICollection<AdvanseListItem> AdvanseListItem { get; set; } = new HashSet<AdvanseListItem>();
        public IList<TemporaryPremmiumListItem> TemporaryPremiumListItem { get; set; } = new List<TemporaryPremmiumListItem>();
        public IList<NotTemporaryPremmiumListE> NotTemporaryPremiumList { get; set; } = new List<NotTemporaryPremmiumListE>();
        public IList<EmployeeAdvancePymentListItem> AdvancPremiumList { get; set; } = new List<EmployeeAdvancePymentListItem>();
        //  public IList<EmployeeAdvancePymentListItem> AdvancPremiumList { get; set; } = new List<EmployeeAdvancePymentListItem>();
        public IList<NotTemEmployeePremiumListItemEE> NotTemEmployeePremiumListItem { get; set; } = new List<NotTemEmployeePremiumListItemEE>();
        public IList<TemEmployeePremiumListItemEE> TemEmployeePremiumListItem { get; set; } = new List<TemEmployeePremiumListItemEE>();
        public ICollection<GeneralorSinglePremiumList> GeneralorSinglePremium { get; set; } = new HashSet<GeneralorSinglePremiumList>();
        public IList<GeneralorSinglePremiumListItem> GeneralorSinglePremiumListItem { get; set; } = new List<GeneralorSinglePremiumListItem>();
        public IList<GeneralorSinglePremiumListItem> GeneralorSinglePremiumListItemNew { get; set; } = new List<GeneralorSinglePremiumListItem>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.NameSecurtey))]
        public string NameSecurity { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BankBranch))]
        public int BankBranchId { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.stamptest))]
        public GuaranteeType GuaranteeTypeSafe { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.GuaranteeType))]
        public GuaranteeType GuaranteeType { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BondNumber))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        public string BondNumber { get; set; }
        
        [Required(ErrorMessageResourceType = typeof(SharedMessages),ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BasicSalary))]
        public decimal BasicSalary { get; set; }         

        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExtraValueBasicSalary))]
        public decimal ExtraValueBasicSalary { get; set; }
       
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DiscountValueBasicSalary))]
        public decimal DiscountValueBasicSalary { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExtraValue))]
        public decimal ExtraValue { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExtraGeneralValue))]
        public decimal ExtraGeneralValue { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.SecurityNumber))]
        public string SecurityNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.FinancialNumber))]
        public string FinancialNumber { get; set; }

        //[Display(ResourceType = typeof(Title), Name = nameof(Title.SalayClassification))]
        //public string SalayClassification { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.SalayClassification))]
        public string SalayClassification { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.FileNumber))]
        public string FileNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.GroupLifeChich))]
        public bool GroupLifeChich { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Tadawl))]
        public decimal  Tadawl { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Alimony))]
        public decimal Alimony { get; set; }

        public bool CanSubmit { get; set; }
        public long SalaryId { get; set; }

    }
}
