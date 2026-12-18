using Almotkaml.HR.Domain.SalaryFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Extensions;
namespace Almotkaml.HR.Domain
{
    public class EmployeeSalary
    {
        #region


        /// <summary>
        /// الأساسي والعلاوات
        /// <summary>

        // المرتب الأساسي
        public decimal BasicSalary { get; set; }

        // الزيادة
        public decimal ExtraValue { get; set; }

        // الزيادة العامة 
        public decimal ExtraGeneralValue { get; set; }

        // زيادة هيئة قضائية
        public decimal ClampExtra { get; set; }

        // المرتب الأساسي والعلاوات
        public decimal SalaryWithExtra { get; set; }

        // قيمة الاضافي 
        public decimal ExtraWork { get; set; }

        // ساعات الاضافي 
        public decimal ExtraWorkHoures { get; set; }

        // قيمة الاضافي الممتاز 
        public decimal ExtraWorkVacation { get; set; }

        // ساعات الاضافي الممتاز 
        public decimal ExtraWorkVacationHoures { get; set; }

        // مكافئات
        public decimal RewindValue { get; internal set; } //الترجيع

        // العلاوات المؤقتة
        public decimal SalaryPremium { get; set; }
        // نفقة الشرعية
        public decimal AlimonyValue { get; set; }
        // العلاوات الغير مؤقتة
        public decimal EmpPremium { get; set; }

        /// <summary>
        /// الإعاشة ......
        /// </summary>

        ///
        /// الوعاء الضريبي
        /// 
        public decimal TaxSalaryTest { get; set; }

        /// <summary>
        /// إجمالي المرتب
        /// </summary>
        // إجمالي المرتب
        public decimal TotalSalary { get; set; }
        // اجمالي المرتب الأول 
        public decimal TotalSalary1 { get; set; }
        // اجمالي المرتب مع الاضافي 
        public decimal TotalSalary2 { get; set; }
        // اجمالي المرتب بالغياب
        public decimal TotalSalary3 { get; set; }
        // اجمالي المرتب بالغياب والاجازات
        public decimal TotalSalary4 { get; set; }

        // اجمالي المرتب النهائي 
        public decimal FinalSalary { get; set; }
        //المرتب الخاضع
        public decimal SubjectSalary { get; set; }
        //صافي المرتب
        public decimal NetSalary { get; set; }

        /// <summary>
        /// الاستقطاعات
        /// <summary>

        // أيام الغياب 
        public decimal AbsenceDays { get; set; }
        // خصم الغياب
        public decimal Absence { get; set; }

        // أيام الاجزة المرضية
        public decimal VacationDaysSick { get; set; }
        // أيام اصابة العمل
        public decimal VacationDaysSickLeave { get; set; }
        // الاجازة المرضية
        public decimal SickVacation { get; set; }
        // اصابة العمل
        public decimal SickLeave { get; set; }


        // باقي ايام عمل الاجازة
        public decimal SalaryDays { get; set; }



        // خصم الضمان للموظف
        public decimal EmpShare { get; set; }

        // مساهمة في الضمان
        // حصة الجهة من الضمان
        public decimal CompanyShare { get; set; }

        // حصة الخزانة من الضمان
        public decimal SafeShare { get; set; }

        // صندوق التضامن
        public decimal SolidarityFund { get; set; }

        // ضريبة الجهاد
        public decimal JihadTax { get; set; }

        // ضريبة الدمغة 
        public decimal StampTax { get; set; }

        // الحياة الجماعي
        public decimal Grouplife { get; set; }

        // ضريبة الدخل
        public decimal IncomeTax { get; set; }

        //إجمالي الخصميات
        public decimal TotalDiscount { get; set; }

        // دعم المودة 
        public decimal Mawada { get; set; }

        // أيام الجزاءات 
        public decimal SanctionDays { get; set; }
        //خصم الجزاءات
        public decimal SanctionDiscount { get; set; }

        //الاعفاء الضريبي
        public decimal ExemptionTax { get; set; }

        //السلف الغبر المجمدة
        public decimal AdvancePeymentNOtFreez { get; set; }

        // السلف المجمدة
        public decimal AdvancePeymentFreez { get; set; }

        // السلف
        public decimal Advance { get; set; }

        // الخصميات المؤقتة
        public decimal DiscountPrimuimm { get; set; }
        // الخصميات الغير مؤقتة
        public decimal EmpDiscount { get; set; }

        // التداول
        public decimal Tadawel { get; set; }
        // الاعاشة
        public decimal Subsistence { get; set; }

        /// <summary>
        /// ايقاف العلاوة......
        /// </summary>

        /// <summary>
        /// النفقة الشرعية......
        /// </summary>

        public ICollection<SalaryPremium> SalaryPremiums { get; } = new HashSet<SalaryPremium>();
        #endregion

        public void CalculateSalary(ISettings settings)

        {
            
 
                BasicSalary = BasicSalary / 30 * (SalaryDays);
         

            SalaryWithExtra = decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round(  ( BasicSalary + SalaryPremium + EmpPremium) , 3) * 1000) / 1000));

           


            // FinalSalary = TotalSalary - TotalDiscount + RewindValue;
           
            SalaryWithExtra = decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round(  ( BasicSalary+ SalaryPremium + EmpPremium) , 3) * 1000) / 1000));


            ExtraWork = decimal.Parse( string.Format("{0:0.000}", GetExtraWork(settings) * 1000/ 1000));
     
            ExtraWorkVacation = GetExtraVWork(settings);
          //  ("   {0,-28:C2}{1,14:C2}", amounts[0], amounts[1])
            TotalSalary = SalaryWithExtra + ExtraWork + ExtraWorkVacation + Subsistence;
            Absence = decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round(((TotalSalary / 30) * AbsenceDays), 3) * 1000) / 1000));

            SanctionDiscount = decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round(((BasicSalary / 30) * SanctionDays), 3) * 1000) / 1000));

            EmpShare =   decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round(   EmployeeShare(settings) , 3) * 1000) / 1000));
           
            CompanyShare = decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round( GetCompanyShare(settings)  , 3) * 1000) / 1000)); 
           

           
            SickVacation = TotalSalary * (decimal)(VacationDaysSick / 30) * settings.SickVacation;


            SickLeave = TotalSalary * (decimal)(VacationDaysSickLeave / 30) * settings.SickLeave;
            SolidarityFund =  decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round(  ((TotalSalary) * settings.SolidarityFund)  , 3) * 1000) / 1000));

           
            SafeShare =  decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round( GetSafeShare(settings)  , 3) * 1000) / 1000));
          
            TaxSalaryTest =   decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round(  (TotalSalary - EmpShare - SolidarityFund
             - SanctionDiscount - SickVacation - SickLeave) , 3) * 1000) / 1000));

            JihadTax = decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round(((TotalSalary - EmpShare - SolidarityFund - Absence-SanctionDiscount-SickVacation) * settings.JihadTax), 3) * 1000) / 1000));

            IncomeTax = GetIncomeTax(settings);


            Grouplife = GetGrouplife(settings);// TotalSalary3 * settings.Grouplife;

            SubjectSalary = TotalSalary  - EmpShare - SolidarityFund ;



          
            TotalDiscount = decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round((SolidarityFund + JihadTax + IncomeTax + EmpShare
            + Advance
                + Absence + SanctionDiscount + DiscountPrimuimm + AlimonyValue), 3) * 1000) / 1000));

            NetSalary = GetNetSalary() ;
            StampTax = GetStampTax(settings);
            FinalSalary =   decimal.Parse(string.Format("{0:0.000}", /*Math.Truncate*/(Math.Round((TotalSalary - TotalDiscount), 3) * 1000) / 1000));
            
        }



        public decimal GetNetSalary()
        {
            var dd = TotalSalary - TotalDiscount;
            //+ DiscountPrimuimm + EmpPremium 
            //+ EmpDiscount  + Advance ;

            var value = string.Format("{0:0.000}", Math.Truncate(dd * 1000) / 1000);

            return decimal.Parse(value);
        }

        public GuaranteeType GuaranteeType { get; set; }

        public decimal EmployeeShare(ISettings settings)
        {
            decimal value = 0;
            switch (GuaranteeType)
            {
                case GuaranteeType.All:
                    value = settings.EmployeeShareAll * (TotalSalary );
                    break;
                case GuaranteeType.Reduced:
                    value = settings.EmployeeShareReduced * (TotalSalary );
                    break;
                case GuaranteeType.WithoutReduced:
                    value = settings.EmployeeShareWithoutReduced * (TotalSalary );
                    break;
                case GuaranteeType.Reduced35Year:
                    value = settings.EmployeeShareReduced35Year * (TotalSalary );
                    break;
            }
            var value2 = string.Format("{0:0.000}", value /*Math.Truncate(value * 1000) / 1000*/);

            return decimal.Parse(value2);
        }

        public decimal GetCompanyShare(ISettings settings)
        {
            decimal value = 0;
            switch (GuaranteeType)
            {
                case GuaranteeType.All:
                    value = settings.CompanyShareAll * (TotalSalary );
                    break;
                case GuaranteeType.Reduced:
                    value = settings.CompanyShareReduced * (TotalSalary );
                    break;
                case GuaranteeType.WithoutReduced:
                    value = settings.CompanyShareWithoutReduced * (TotalSalary );
                    break;
                case GuaranteeType.Reduced35Year:
                    value = settings.CompanyShareReduced35Year * (TotalSalary );
                    break;
            }
            var value2 = string.Format("{0:0.000}", value * 1000 / 1000);

            return decimal.Parse(value2);
        }

        public decimal GetSafeShare(ISettings settings)
        {
            decimal value = 0;
            switch (GuaranteeType)
            {
                case GuaranteeType.All:
                    value = settings.SafeShareAll * TotalSalary;
                    break;
                case GuaranteeType.Reduced:
                    value = settings.SafeShareReduced * TotalSalary;
                    break;

            }
            var value2 = string.Format("{0:0.000}", Math.Truncate(value * 1000) / 1000);

            return decimal.Parse(value2);
        }

        public decimal GetStampTax(ISettings settings)
        {
            string stampTaxLen = ""; string stampTaxLen2 = ""; string stampTaxLen1 = ""; int Len = 0;

            var x = Math.Round((NetSalary * settings.StampTax), 3);
            stampTaxLen = x.ToString();
            stampTaxLen1 = (stampTaxLen).Substring(0, (stampTaxLen).LastIndexOf("."));
            stampTaxLen2 = (stampTaxLen).Substring((stampTaxLen).LastIndexOf(".") + 1, 3);
            Len = Convert.ToInt32((stampTaxLen2.ToString()).Substring(0, 3));
            if (Len > 500)
            {
                stampTaxLen = Math.Round(x).ToString();
            }
            else
            {
                stampTaxLen2 = ".500";
                stampTaxLen = stampTaxLen1 + stampTaxLen2;

            }
            decimal stampTax = 0;
            stampTax = Convert.ToDecimal(stampTaxLen);
            var value = string.Format("{0:0.000}", Math.Truncate(stampTax * 1000) / 1000);
            return (0);

        }

        public bool GroupLifeChich { get; set; }
        public decimal GetGrouplife(ISettings settings)
        {
            decimal _grouplife = 0;
            if (GroupLifeChich == false)
            {
                _grouplife = (TaxSalaryTest * settings.Grouplife);
                var value2 = string.Format("{0:0.000}", Math.Truncate(_grouplife * 1000) / 1000);
                return decimal.Parse(value2);
            }
            else return _grouplife;
        }

        public decimal GetIncomeTax(ISettings settings)
        {
            decimal incomeTax = 0;
            if ((TaxSalaryTest - ExemptionTax) <= 1000)
                return (TaxSalaryTest - ExemptionTax) * settings.IncomeTaxOne;

            var value = 1000 * settings.IncomeTaxOne;
            incomeTax = (TaxSalaryTest - ExemptionTax) * settings.IncomeTaxTwo;
            var value2 = string.Format("{0:0.000}", Math.Truncate(incomeTax * 1000) / 1000);

            return decimal.Parse(value2) + value;
        }
        public decimal GetExtraWork(ISettings settings)
        {
            if (ExtraWorkHoures != 0 && settings.ExtraWork != 0)
            {
                //return (BasicSalary + ExtraValue + ExtraGeneralValue) / 210 * (extraWorkHoure * settings.ExtraWork);
                var value = string.Format("{0:0.000}", Math.Truncate(((SalaryWithExtra) / 210 * (ExtraWorkHoures * settings.ExtraWork)) * 1000) / 1000);

                return decimal.Parse(value);
            }

            return 0;
        }
        public decimal GetExtraVWork(ISettings settings)
        {
            if (ExtraWorkVacationHoures != 0 && settings.ExtraWorkVacation != 0)
            {
                //return (BasicSalary + ExtraValue + ExtraGeneralValue) / 210 * (ExtraWorkVacationHoures * settings.ExtraWorkVacation);
                var value = string.Format("{0:0.000}", Math.Truncate(((SalaryWithExtra) / 210 * (ExtraWorkVacationHoures * settings.ExtraWorkVacation)) * 1000) / 1000);

                return decimal.Parse(value);
            }
            return 0;
        }


    }
}