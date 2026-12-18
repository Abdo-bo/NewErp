using Almotkaml.HR.Domain.SalaryFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Extensions;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class SalaryImprovement
    {

        public SalaryImprovementModifier Modify()
        {
            return new SalaryImprovementModifier(this);
        }
        //internal SalaryImprovement()
        //{

        //}
        public static SalaryImprovement New(int year,int month, DateTime monthDate,decimal basicSalary,
              decimal extraValue,
               decimal extraGeneralValue,
               decimal withoutPay,
               decimal sanction,
               decimal accumulatedValue,
              decimal rewindValue,
               decimal tadawel,
              decimal sickVacationValue,
              decimal sickLeaveValue,
                decimal solidarityFundValue,
               decimal subsistenceValue,
               decimal companyShareValue,
               decimal employeeShareValue,
                decimal safeShareValue,
               decimal subjectSalaryValue,
               decimal stampTaxValue,
               decimal jihadTaxValue,
                  decimal totalDiscountValue,
                  decimal incomeTaxValue,
                  decimal exemptionTaxValue,
               decimal netSalaryValue,
               decimal totalSalaryValue,
               decimal extraWorkValue,
               decimal absenceValue,
               decimal extraWorkVacationValue,
               decimal finalSalaryValue,
               decimal reward,
               decimal alimonyValue,
               decimal clampExtraValue,
               decimal difrancessSetting,
               string premiumBounList,
               string premiumDiscountList)
        {
            var salaryImprovement = new SalaryImprovement()
            {
              
                MonthDate = monthDate,
                Year = year,
                Month = month,
                BasicSalary=basicSalary,
                ExtraValue= extraValue,
                ExtraGeneralValue= extraGeneralValue,
                WithoutPay= withoutPay,
                Sanction= sanction,
                AccumulatedValue = accumulatedValue,
                RewindValue= rewindValue,
                Tadawel= tadawel,
                SickVacationValue= sickVacationValue,
                SickLeaveValue= sickLeaveValue,
                SolidarityFundValue= solidarityFundValue,
                SubsistenceValue= subsistenceValue,
                CompanyShareValue= companyShareValue,
                EmployeeShareValue= employeeShareValue,
                SafeShareValue=safeShareValue,
                SubjectSalaryValue= subjectSalaryValue,
                StampTaxValue= stampTaxValue,
                JihadTaxValue= jihadTaxValue,
                TotalDiscountValue= totalDiscountValue,
                IncomeTaxValue=incomeTaxValue,
                ExemptionTaxValue= exemptionTaxValue,
                NetSalaryValue=netSalaryValue,
                TotalSalaryValue=totalSalaryValue,
                ExtraWorkValue= extraWorkValue,
                AbsenceValue= absenceValue,
                ExtraWorkVacationValue= extraWorkVacationValue,
                FinalSalaryValue= finalSalaryValue,
                Reward= reward,
                AlimonyValue=alimonyValue,
                ClampExtraValue=clampExtraValue,
                DifrancessSetting= difrancessSetting,
                PremiumBounList=premiumBounList,
                PremiumDiscountList= premiumDiscountList,
            };

            return salaryImprovement;
        }
        public long SalaryImprovementId { get; private set; }
        public DateTime MonthDate { get; set; }//شهر المرتب
        public int Month { get; set; }
        public int Year { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal BasicSalary { get; set; }//المرتب الاساسي
        public bool IsImportExcel { get; set; }
        public bool IsRealSalary { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraValue { get; set; }// الزيادة
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraGeneralValue { get; set; }// الزيادة العامة
        [Column(TypeName = "decimal(18,3)")]
        public decimal WithoutPay { get; set; }//بدون مرتب
        [Column(TypeName = "decimal(18,3)")]
        public decimal AdvancePremiumInside { get; set; }//سلف داخلية
        [Column(TypeName = "decimal(18,3)")]
        public decimal AdvancePremiumOutside { get; set; }//سلف خارجية
        [Column(TypeName = "decimal(18,3)")]
        public decimal PrepaidSalary { get; protected set; }//مرتب المقدم
        [Column(TypeName = "decimal(18,3)")]
        public decimal Sanction { get; set; } //الجزاءات
        [Column(TypeName = "decimal(18,3)")]
        public decimal AccumulatedValue { get; set; } //المتراكم
        [Column(TypeName = "decimal(18,3)")]
        public decimal RewindValue { get; set; } //الترجيع
        [Column(TypeName = "decimal(18,3)")]
        public decimal Tadawel { get; set; }  //تداول 
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SickVacationValue { get; set; }//اجازة مرضية
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SickLeaveValue { get; set; }// اصابة عمل
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SolidarityFundValue { get; set; } // تضامن
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SubsistenceValue { get; set; } // الاعاشة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? CompanyShareValue { get; set; }// حصة الشركة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? EmployeeShareValue { get; set; }// الضمان
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SafeShareValue { get; set; }// خصة الخزانة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SubjectSalaryValue { get; set; }// الخاضع للضريبة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? StampTaxValue { get; set; }// ضريبة الدمغة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? JihadTaxValue { get; set; }// ضريبة الجهاد
        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotalDiscountValue { get; set; }//  مجموع الخصميات
        [Column(TypeName = "decimal(18,3)")]
        public decimal? IncomeTaxValue { get; set; }// ضريبة الدخل
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ExemptionTaxValue { get; set; }// حد الاعفاء
        [Column(TypeName = "decimal(18,3)")]
        public decimal? NetSalaryValue { get; set; }// الاجمالي الاول
        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotalSalaryValue { get; set; }// الاجمالي
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ExtraWorkValue { get; set; }// العمل الاضافي
        [Column(TypeName = "decimal(18,3)")]
        public decimal? AbsenceValue { get; set; } // الغياب
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ExtraWorkVacationValue { get; set; } // العمل الاضافي الممتاز
        [Column(TypeName = "decimal(18,3)")]
        public decimal? FinalSalaryValue { get; set; }// صافي المرتب
        [Column(TypeName = "decimal(18,3)")]
        public decimal? Reward { get; set; }// مكافئات
        [Column(TypeName = "decimal(18,3)")]
        public decimal? AlimonyValue { get; set; }// صافي المرتب
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ClampExtraValue { get; set; }// زيادة هيئة قضائية
        [Column(TypeName = "decimal(18,3)")]
        public decimal DifrancessSetting { get; set; }// رصيد الفروقات
        public string PremiumBounList { get; set; }// قائمة بالعلاوات
        public string PremiumDiscountList { get; set; }// قائمة بالخصميات والسلف
    }
   
}
