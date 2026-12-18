using Almotkaml.HR.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR
{
    public enum SalaryFormReportList
    {
        
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BasicSalary))]
        BasicSalary = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.FinalSalary))]
        FinalySalary = 2,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.JihadTax))]
        JihadTax = 3,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Absence))]
        Absence = 4,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SanctionSalary))]
        SanctionSalary = 5,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.StampTax))]
        StampTax = 6,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SubjectSalary))]
        SubjectSalary = 7,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.TotalSalary))]
        TotalSalary = 8,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.GroupLife1))]
        GroupLife = 9,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExemptionTax))]
        ExemptionTax = 10,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SickVacation))]
        SickVacation = 11,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.IncomeTax))]
        IncomeTax = 12,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AccumulatedValue))]
        AccumulatedValue = 13,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.RewindValue))]
        RewindValue = 14,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.NetSalary))]
        NetSalary = 15,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SolidarityFund))]
        SolidarityFund = 16,        
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeShare))]
        EmployeeShare = 17,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.TotalOtherAdvance))]
        TotalOtherAdvance = 18,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.TotalOtherBonuses))]
        TotalOtherBonuses = 19,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.TotalOtherDiscounts))]
        TotalOtherDiscounts = 20,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.TotalDiscounts))]
        TotalDiscounts = 21,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CompanyShare))]
        CompanyShare = 22,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExtraWork))]
        ExtraWork1 = 23,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SafeShare))]
        SafeShare = 24
    }
    public enum SalariesItems
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BasicSalaries))]
        BasicSalaries = 1,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.EmployeeShare))]
        EmployeeShare = 2,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SafeShare))]
        SafeShare = 3,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SolidarityFund))]
        SolidarityFund = 4,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.JihadTax))]
        JihadTax = 5,      
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Alimony))]
        Alimony = 6,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CompanyShare))]
        CompanyShare = 7,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ContributionInSecurity))]
        ContributionInSecurity = 8,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.SocialSolidarityFund))]
        SocialSolidarityFund = 9,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.MawadaFund))]
        MawadaFund = 10,
        [Display(ResourceType = typeof(Title), Name = nameof(Title.LibyanArmyAdvancePayment))]
        LibyanArmyAdvancePayment =11,
    }   
}