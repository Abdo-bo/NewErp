using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Models
{
    public class SalaryUnitModel
    {
        public IList<SalaryUnitGridRow> SalaryUnitGrid { get; set; } = new List<SalaryUnitGridRow>();
        public bool CanSave { get; set; }
        public int SalaryUnitId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Degree))]
        public int Degree { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BeginningValue))]
        public decimal BeginningValue { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.PremiumValue))]
        public decimal PremiumValue { get; set; }
        public decimal PremiumValue1 { get; set; }
        public decimal PremiumValue2 { get; set; }
        public decimal PremiumValue3 { get; set; }
        public decimal PremiumValue4 { get; set; }

        public decimal LeaderSalaryOfficeHeads_1To5 { get;  set; }
        public decimal LeaderSalaryOfficeHeads_6To10 { get;  set; }
        public decimal LeaderSalaryOfficeHeads_11To15 { get;  set; }
        public decimal LeaderSalaryOfficeHeads_16To20 { get;  set; }
        public decimal LeaderSalaryOfficeHeads_UpTo21 { get;  set; }

        public decimal LeaderSalaryHeadDepartment_1To5 { get;  set; }
        public decimal LeaderSalaryHeadDepartment_6To10 { get;  set; }
        public decimal LeaderSalaryHeadDepartment_11To15 { get;  set; }
        public decimal LeaderSalaryHeadDepartment_16To20 { get;  set; }
        public decimal LeaderSalaryHeadDepartment_UpTo21 { get;  set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.SalayClassification))]
        public SalayClassification SalayClassification { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.ExtraValue))]
        public decimal ExtraValue { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.ExtraGeneralValue))]
        public decimal ExtraGeneralValue { get; set; }

        public decimal GetPremium(int premium, int degree)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.Degree == degree);
            return salaryUnit.BeginningValue + salaryUnit.PremiumValue * premium;
        }
        public decimal GetPremium1(int premium, int degree)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.Degree == degree);
            return salaryUnit.BeginningValue + salaryUnit.PremiumValue1 * premium;
        }
        public decimal GetPremium2(int premium, int degree)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.Degree == degree);
            return salaryUnit.BeginningValue + salaryUnit.PremiumValue2 * premium;
        }
        public decimal GetPremium3(int premium, int degree)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.Degree == degree);
            return salaryUnit.BeginningValue + salaryUnit.PremiumValue3 * premium;
        }
        public decimal GetPremium4(int premium, int degree)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.Degree == degree);
            return salaryUnit.BeginningValue + salaryUnit.PremiumValue4 * premium;
        }
        public decimal GetExtraValue(int premium, int degree)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.Degree == degree);
            return (salaryUnit.BeginningValue + salaryUnit.PremiumValue * premium) * 40 / 100;
        }
        public decimal GetleaderSalaryOfficeHeads_1To5(decimal leaderSalaryOfficeHeads_1To5)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryOfficeHeads_1To5 == leaderSalaryOfficeHeads_1To5);
            return leaderSalaryOfficeHeads_1To5;
        }
        public decimal GetLeaderSalaryOfficeHeads_6To10(decimal leaderSalaryOfficeHeads_6To10)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryOfficeHeads_6To10 == leaderSalaryOfficeHeads_6To10);
            return LeaderSalaryOfficeHeads_6To10;
        }
        public decimal GetLeaderSalaryOfficeHeads_11To15(decimal leaderSalaryOfficeHeads_11To15)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryOfficeHeads_11To15 == leaderSalaryOfficeHeads_11To15);
            return leaderSalaryOfficeHeads_11To15;
        }
        public decimal GetleaderSalaryOfficeHeads_16To20(decimal leaderSalaryOfficeHeads_16To20)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryOfficeHeads_16To20 == leaderSalaryOfficeHeads_16To20);
            return leaderSalaryOfficeHeads_16To20;
        }
        public decimal GetleaderSalaryOfficeHeads_UpTo21(decimal leaderSalaryOfficeHeads_UpTo21)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryOfficeHeads_UpTo21 == leaderSalaryOfficeHeads_UpTo21);
            return leaderSalaryOfficeHeads_UpTo21;
        }
        public decimal GetLeaderSalaryHeadDepartment_1To5(decimal leaderSalaryOfficeHeads_1To5)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryHeadDepartment_1To5 == LeaderSalaryHeadDepartment_1To5);
            return leaderSalaryOfficeHeads_1To5;
        }
        public decimal GetLeaderSalaryHeadDepartment_6To10(decimal leaderSalaryHeadDepartment_6To10)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryHeadDepartment_6To10 == LeaderSalaryOfficeHeads_1To5);
            return leaderSalaryHeadDepartment_6To10;
        }
        public decimal GetleaderSalaryHeadDepartment_11To15(decimal leaderSalaryHeadDepartment_11To15)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryHeadDepartment_11To15 == leaderSalaryHeadDepartment_11To15);
            return leaderSalaryHeadDepartment_11To15;
        }
        public decimal GetleaderSalaryHeadDepartment_16To20(decimal leaderSalaryHeadDepartment_16To20)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryHeadDepartment_16To20 == leaderSalaryHeadDepartment_16To20);
            return leaderSalaryHeadDepartment_16To20;
        }
        public decimal GetleaderSalaryHeadDepartment_UpTo21(decimal leaderSalaryHeadDepartment_UpTo21)
        {
            var salaryUnit = SalaryUnitGrid.FirstOrDefault(s => s.LeaderSalaryHeadDepartment_UpTo21 == leaderSalaryHeadDepartment_UpTo21);
            return leaderSalaryHeadDepartment_UpTo21;
        }
    }

    public class SalaryUnitGridRow
    {
        public int SalaryUnitId { get; set; }
        public int Degree { get; set; }
        public decimal BeginningValue { get; set; }
        public decimal PremiumValue { get; set; }
        public decimal PremiumValue1 { get; set; }
        public decimal PremiumValue2 { get; set; }
        public decimal PremiumValue3 { get; set; }
        public decimal PremiumValue4 { get; set; }
        public decimal ExtraValue { get; set; }
        public decimal ExtraGeneralValue { get; set; }

        public decimal LeaderSalaryOfficeHeads_1To5 { get; set; }
        public decimal LeaderSalaryOfficeHeads_6To10 { get; set; }
        public decimal LeaderSalaryOfficeHeads_11To15 { get; set; }
        public decimal LeaderSalaryOfficeHeads_16To20 { get; set; }
        public decimal LeaderSalaryOfficeHeads_UpTo21 { get; set; }

        public decimal LeaderSalaryHeadDepartment_1To5 { get; set; }
        public decimal LeaderSalaryHeadDepartment_6To10 { get; set; }
        public decimal LeaderSalaryHeadDepartment_11To15 { get; set; }
        public decimal LeaderSalaryHeadDepartment_16To20 { get; set; }
        public decimal LeaderSalaryHeadDepartment_UpTo21 { get; set; }


    }
}
