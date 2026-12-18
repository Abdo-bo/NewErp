using Almotkaml.HR.Domain.SalaryFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Extensions;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class Salary
    {
        public SalaryModifier Modify()
        {
            return new SalaryModifier(this);
        }
        internal Salary()
        {

        }
        public bool IsImportExcel { get; internal set; }
        public bool IsRealSalary { get; internal set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal DifrancessSetting { get; set; }// رصيد الفروقات
        public bool IsSubsendedSalary { get; internal set; }//حالة الافراج
        public SalaryInfo SalaryInfo { get; set; }
        public static IMonthDateHolder New() => new SalaryBuilder();
        public long SalaryId { get; private set; }
        public DateTime Date { get; internal set; }
        public DateTime MonthDate { get; internal set; }//شهر المرتب
        public int Month { get; internal set; }
        public bool IsClose { get; internal set; }// حالة اغلاق شهر المرتب
        public string SuspendedNote { get; internal set; } //سبب ايقاف المرتب
        public bool IsSuspended { get; internal set; }//حالة ايقاف مرتب
        public int EmployeeId { get; internal set; }
        public Employee Employee { get; internal set; }
        public string JobNumber { get; internal set; }//الرقم الوظيفي
        public string TaxBondNumber { get; internal set; }
        public string SolidarityFundBondNumber { get; internal set; }//الرقم الضمان
        public string SocialSecurityFundBondNumber { get; internal set; }
        public int AbsenceDays { get; internal set; }//عدد ايام الغياب
        public int SanctionDays { get; internal set; }//عدد ايام العقوبة
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraValue { get; internal set; }// الزيادة
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraGeneralValue { get; internal set; }// الزيادة العامة
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraWorkHoures { get; internal set; }//عمل الاضافي 
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraWorkVacationHoures { get; internal set; }// عمل الاضافي الممتاز
        public int BankBranchId { get; internal set; }
        public BankBranch BankBranch { get; internal set; }
        public string BondNumber { get; internal set; }//رقم الحساب المصرفي
        public string FileNumber { get; internal set; }//رق المالية
        [Column(TypeName = "decimal(18,3)")]
        public decimal BasicSalary { get; internal set; }//المرتب الاساسي
        [Column(TypeName = "decimal(18,3)")]
        public decimal WithoutPay { get; internal set; }//بدون مرتب
        [Column(TypeName = "decimal(18,3)")]
        public decimal AdvancePremiumInside { get; internal set; }//سلف داخلية
        [Column(TypeName = "decimal(18,3)")]
        public decimal AdvancePremiumOutside { get; internal set; }//سلف خارجية
        [Column(TypeName = "decimal(18,3)")]
        public decimal PrepaidSalary { get; protected set; }//مرتب المقدم
        [Column(TypeName = "decimal(18,3)")]
        public decimal Sanction { get; internal set; } //الجزاءات
        [Column(TypeName = "decimal(18,3)")]
        public decimal AccumulatedValue { get; internal set; } //المتراكم
        [Column(TypeName = "decimal(18,3)")]
        public decimal RewindValue { get; internal set; } //الترجيع
        [Column(TypeName = "decimal(18,3)")]
        public decimal tadawel { get; internal set; }  //تداول 
        public Premium Premium { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PremiumActive { get; internal set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Differences { get; internal set; }
        //****/////////// add new by 17-3-2021
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SickVacationValue { get; internal set; }//اجازة مرضية
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SickLeaveValue { get; internal set; }// اصابة عمل
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SolidarityFundValue { get; internal set; } // تضامن
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SubsistenceValue { get; internal set; } // الاعاشة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? CompanyShareValue { get; internal set; }// حصة الشركة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? EmployeeShareValue { get; internal set; }// الضمان
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SafeShareValue { get; internal set; }// خصة الخزانة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? SubjectSalaryValue { get; internal set; }// الخاضع للضريبة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? StampTaxValue { get; internal set; }// ضريبة الدمغة
        [Column(TypeName = "decimal(18,3)")]
        public decimal? JihadTaxValue { get; internal set; }// ضريبة الجهاد
        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotalDiscountValue { get; internal set; }//  مجموع الخصميات
        [Column(TypeName = "decimal(18,3)")]
        public decimal? IncomeTaxValue { get; internal set; }// ضريبة الدخل
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ExemptionTaxValue { get; internal set; }// حد الاعفاء
        [Column(TypeName = "decimal(18,3)")]
        public decimal? NetSalaryValue { get; internal set; }// الاجمالي الاول
        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotalSalaryValue { get; internal set; }// الاجمالي
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ExtraWorkValue { get; internal set; }// العمل الاضافي
        [Column(TypeName = "decimal(18,3)")]
        public decimal? AbsenceValue { get; internal set; } // الغياب
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ExtraWorkVacationValue { get; internal set; } // العمل الاضافي الممتاز
        [Column(TypeName = "decimal(18,3)")]
        public decimal? FinalSalaryValue { get; internal set; }// صافي المرتب
        [Column(TypeName = "decimal(18,3)")]
        public decimal? Reward { get; internal set; }// مكافئات
        [Column(TypeName = "decimal(18,3)")]
        public decimal? AlimonyValue { get; internal set; }// صافي المرتب
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ClampExtraValue { get; internal set; }// زيادة هيئة قضائية



        //**--////////////////////---/////////////////////-*---///////////////////////////////////////////////////////////////////////////////////////////////
        public decimal _VacationDaysLeave() => Employee?.Vacations?.Where(v => v.VacationType.VacationEssential == VacationEssential.Sickleave
       && (v.DeductionMonth == MonthDate.Date.Month)
       && (v.DeductionYear == MonthDate.Date.Year)).Sum(v => v.DeductionDays) ?? 0;

        public decimal _SalaryDays() => Employee?.Vacations?.Where(v => v.VacationType.VacationEssential == VacationEssential.WithoutPay &&
         v.DateTo.Date.Month == MonthDate.Date.Month).Sum(v => v.CountDays) ?? 0;//.Sum(v => v.GetDays(v.DateFrom, v.DateTo, v.VacationTypeId)
        public decimal _VacationDaysSick() => Employee?.Vacations?.Where(v => v.VacationType.VacationEssential == VacationEssential.Sick
        && (v.DeductionMonth == MonthDate.Date.Month)
        && (v.DeductionYear == MonthDate.Date.Year)).Sum(v => v.DeductionDays ) ?? 0;//.Sum(v => v.GetDays(v.DateFrom, v.DateTo, v.VacationTypeId)

        public decimal SickVacation0(ISettings settings) => ((BasicSalary + ExtraValue + ExtraGeneralValue + (SalaryPremiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Boun).Sum(p => p.Value) + Employee.Premiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value))) * (decimal)(_VacationDaysSick() / 30) * settings.SickVacation);  // settings.SickVacation /** 0*/; // * ايام الاجازة المرضية
        public decimal SickVacation(ISettings settings)
        {
            decimal sickVacation = 0;
            sickVacation = ((BasicSalary + ExtraValue + ExtraGeneralValue + (SalaryPremiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Boun).Sum(p => p.Value) + Employee.Premiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value))) * (decimal)(_VacationDaysSick() / 30) * settings.SickVacation);
            var value2 = string.Format("{0:0.000}", /*Math.Truncate(*/sickVacation * 1000/*)*/ / 1000);

            return decimal.Parse(value2);
        }
        public decimal SickLeave(ISettings settings) => (BasicSalary + ExtraValue + ExtraGeneralValue + (SalaryPremiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Boun).Sum(p => p.Value) + Employee.Premiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value))) * ((decimal)_VacationDaysLeave() / 30) * settings.SickLeave;

        public decimal SolidarityFund(ISettings settings)
        {
            decimal SolidarityFundValu = 0;
            SolidarityFundValu = TotalSalary(settings) * settings.SolidarityFund;
            var value2 = string.Format("{0:0.000}", /*Math.Truncate(*/SolidarityFundValu * 1000/*)*/ / 1000);

            return decimal.Parse(value2);
        }

        //public decimal ClampValue(ISettings settings)
        //{
        //    //var clamp = Employee.Salaries.Where(m => Employee.JobInfo.SalayClassification == SalayClassification.Clamp).Select(o => o.BasicSalary).Single();
        //    decimal ClampValue = 0;
        //    ClampValue = clamp *( 40/100);
        //    var value2 = string.Format("{0:0.000}", /*Math.Truncate(*/ClampValue * 1000/*)*/ / 1000);

        //    return decimal.Parse(value2);
        //}
        public decimal Subsistence(ISettings settings)
        {
            decimal subsistence = 0;
          
            var wList = Employee.WorkTimePaper.ToList().Where(w => w.EmployeeId == EmployeeId).FirstOrDefault();
            var countdays = wList?.CountDays??0;
          
            subsistence = countdays * settings.Subsistence;
            var value2 = string.Format("{0:0.000}", subsistence * 1000 / 1000);

            return decimal.Parse(value2);
        }

        //public decimal NewBasicSalary()
        //{
        //    decimal newBasicSalary = 0;

        //    var DaysWithoutPayMonths = Employee .Vacations.Where(e => e.VacationType.VacationEssential == VacationEssential.WithoutPay).Select(v => v.WithoutPayMonths).Single().ToDeserializedObject<List<v>>();
        //    var SalaryDays = DaysWithoutPayMonths.Where(g => g.Year == MonthDate.Year && g.Month == MonthDate.Month).Sum(m => m.CountDays) ?? 30;

        //    newBasicSalary =BasicSalary/30* SalaryDays;
        //    var value2 = string.Format("{0:0.000}", newBasicSalary * 1000 / 1000);

        //    return decimal.Parse(value2);
        //}

        public int CountDays(WorkTimePaper workTimePaper, int month)
        {

            var days = DateTime.DaysInMonth(workTimePaper.ThisYear, workTimePaper.ThisMonth);
            var dateFrom = new DateTime(workTimePaper.ThisYear, workTimePaper.ThisMonth,1);
            var dateTo = new DateTime(workTimePaper.ThisYear, workTimePaper.ThisMonth, days);
            var TheDay = workTimePaper.Friday==true? DayOfWeek.Friday:0;
            var coumtDay = JobInfo.CountDays(workTimePaper.Saturday == true ? DayOfWeek.Saturday : 0, dateFrom, dateTo);
            coumtDay = +JobInfo.CountDays(workTimePaper.Sunday == true ? DayOfWeek.Sunday : 0, dateFrom, dateTo);
            coumtDay = +JobInfo.CountDays(workTimePaper.Monday == true ? DayOfWeek.Monday : 0, dateFrom, dateTo);
            coumtDay = +JobInfo.CountDays(workTimePaper.Tuesday == true ? DayOfWeek.Tuesday : 0, dateFrom, dateTo);
            coumtDay = +JobInfo.CountDays(workTimePaper.Wednesday == true ? DayOfWeek.Wednesday : 0, dateFrom, dateTo);
            coumtDay = +JobInfo.CountDays(workTimePaper.Thursday == true ? DayOfWeek.Thursday : 0, dateFrom, dateTo);
            coumtDay = +JobInfo.CountDays(workTimePaper.Friday == true ? DayOfWeek.Friday : 0, dateFrom, dateTo);
   




            return coumtDay;
        }
        public decimal ExtraWorksDays(ISettings settings, IList<Holiday> holidays)
        {

            var year = MonthDate.Year;
            decimal extraWorkHoure = 0;
            //decimal extraWorkVacationHoure = 0;

            var extraworks = Employee.Extraworks.Where(e => (e.DateFrom.Year == MonthDate.Year
                                                             && e.DateFrom.Date.Month == MonthDate.Month)
                                                            || (e.DateTo.Year == MonthDate.Year &&
                                                                e.DateTo.Month == MonthDate.Month));

            foreach (var extrawork in extraworks)
            {
                var calculatedDate = extrawork.DateFrom.Date;

                while (calculatedDate.Day <= extrawork.DateTo.Day)
                {
                    if (holidays.Any(h => h.DateFrom(year) <= calculatedDate && h.DateTo(year) >= calculatedDate))
                    {
                        //extraWorkVacationHoure += extrawork.TimeCount;
                        calculatedDate = calculatedDate.AddDays(1);
                        continue;
                    }

                    switch (calculatedDate.DayOfWeek)
                    {
                        case DayOfWeek.Friday:
                            if (!settings.Friday)
                                // extraWorkVacationHoure += extrawork.TimeCount;
                                //else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Monday:
                            if (!settings.Monday)
                                // extraWorkVacationHoure += extrawork.TimeCount;
                                //else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Saturday:
                            if (!settings.Saturday)
                                //extraWorkVacationHoure += extrawork.TimeCount;
                                //else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Sunday:
                            if (!settings.Sunday)
                                //extraWorkVacationHoure += extrawork.TimeCount;
                                //else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Thursday:
                            if (!settings.Thursday)
                                //extraWorkVacationHoure += extrawork.TimeCount;
                                //else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Tuesday:
                            if (!settings.Tuesday)
                                //extraWorkVacationHoure += extrawork.TimeCount;
                                //else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Wednesday:
                            if (!settings.Wednesday)
                                //extraWorkVacationHoure += extrawork.TimeCount;
                                //else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        default:
                            throw new ArgumentOutOfRangeException(nameof(calculatedDate));
                    }
                    // التأكد من التاريخ(اخر يوم من الشهر)
                    if (calculatedDate.Day < DateTime.DaysInMonth(calculatedDate.Year, calculatedDate.Month))
                        calculatedDate = calculatedDate.AddDays(1);
                    else
                        break;
                }
            }


            return extraWorkHoure;


        }

        public decimal ExtraWorkVacationDays(ISettings settings, IList<Holiday> holidays)
        {
      var year = MonthDate.Year;
      decimal extraWorkVacationHoure = 0;
      var extraworks = Employee.Extraworks.Where(e => (e.DateFrom.Year == MonthDate.Year && e.DateFrom.Date.Month == MonthDate.Month)
                                                   || (e.DateTo.Year == MonthDate.Year && e.DateTo.Month == MonthDate.Month));            
                                                            
                                                                

            foreach (var extrawork in extraworks)
            {
                var calculatedDate = extrawork.DateFrom.Date;

                while (calculatedDate.Day <= extrawork.DateTo.Day)
                {
                    if (holidays.Any(h => h.DateFrom(year) <= calculatedDate && h.DateTo(year) >= calculatedDate))
                    {
                        extraWorkVacationHoure += extrawork.HoursCount;
                        calculatedDate = calculatedDate.AddDays(1);
                        continue;
                    }

                    switch (calculatedDate.DayOfWeek)
                    {
                        case DayOfWeek.Friday:
                            if (settings.Friday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Monday:
                            if (settings.Monday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Saturday:
                            if (settings.Saturday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Sunday:
                            if (settings.Sunday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Thursday:
                            if (settings.Thursday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Tuesday:
                            if (settings.Tuesday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Wednesday:
                            if (settings.Wednesday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            break;

                        default:
                            throw new ArgumentOutOfRangeException(nameof(calculatedDate));
                    }
                    // التأكد من التاريخ(اخر يوم من الشهر)
                    if (calculatedDate.Day < DateTime.DaysInMonth(calculatedDate.Year, calculatedDate.Month))
                        calculatedDate = calculatedDate.AddDays(1);
                    else
                        break;
                }
            }


            return extraWorkVacationHoure;


        }

        public decimal accumulatedValue()
        {
            decimal accumulatedValue = 0;

            var value2 = string.Format("{0:0.000}", /*Math.Truncate(*/AccumulatedValue * 1000/*)*/ / 1000);
            return decimal.Parse(value2);

        }
        //public decimal EmpAdvance()
        //{
        //    var Advance = Employee?.AdvancePayments?.Where(s => s.EmployeeId == EmployeeId).Sum(pp => pp.InstallmentValue);
        //    return (decimal)Advance;
        //}
        public decimal EmpAdvance()
        {
            var Advance = AdvancePaymentDetails.Where(s => s.IsFrozen == IsFrozen.IsNotFrozen && s.MonthDate == MonthDate)?.Sum(pp => pp.Value) ?? 0;

            if (Employee.SalaryInfo.AdvancePremiumFreezeState == false)

            {
                Advance = AdvancePaymentDetails?.Sum(pp => pp.Value) ?? 0;
            }
            else
            {
                Advance = AdvancePaymentDetails.Where(s => s.IsFrozen == IsFrozen.IsFrozen)?.Sum(pp => pp.Value) ?? 0;

            }
            return (decimal)Advance;
        }
        public decimal EmpPremium()
        => Math.Round((Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject
        && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun&& p.MonthDate == MonthDate).Sum(p => p.Value)), 3)
        + Math.Round((SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject
        && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value)), 3);
        public decimal EmpDiscount()
        => Math.Round((Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject
        && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount && p.MonthDate == MonthDate).Sum(p => p.Value)), 3)
        + Math.Round((SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject
        && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount && p.MonthDate == MonthDate).Sum(p => p.Value)), 3);



        public decimal EmpPremiumByMonthDate()
        => (Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject
        && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun
        && (p.MonthDate.Year == MonthDate.Year && p.MonthDate.Month == MonthDate.Month)).Sum(p => p.Value))
        + (SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject
        && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun).Sum(p => p.Value));

        public decimal EmpDiscountByMonthDate()
          => (Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject
          && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount
          && (p.MonthDate.Year == MonthDate.Year && p.MonthDate.Month == MonthDate.Month)).Sum(p => p.Value))
          + (SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject
          && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount).Sum(p => p.Value));

        public decimal SalPremiumByMonthDate()
      => (SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject).Sum(p => p.Value));



        public decimal Tadawel()
        {


            var value2 = string.Format("{0:0.000}", /*Math.Truncate(*/ Employee.SalaryInfo.Tadawl * 1000/*)*/ / 1000);
            return decimal.Parse(value2);

        }
        public decimal RewardValue()
        {
            decimal Rew = 0;
           


            decimal Reward = Employee.Rewards?. Where(s => s.EmployeeId == EmployeeId
                && s.Date.Month == MonthDate.Month
                && s.Date.Year == MonthDate.Year).Sum(r => Convert.ToDecimal(r.Value)) ?? 0;

            if (Reward != 0)
                Rew = Reward;

            var value = string.Format("{0:0.000}", Math.Truncate(Rew * 1000) / 1000);

            return decimal.Parse(value);


        }

        public decimal rewindValue()
        {
            decimal rewindValue = 0;

            var value2 = string.Format("{0:0.000}",/* Math.Truncate(*/RewindValue * 1000/*)*/ / 1000);
            return decimal.Parse(value2);

        }
        /// <summary>
        /// حصة الشركة
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal CompanyShare(ISettings settings)
        {
            decimal value = 0;
            switch (Employee.SalaryInfo.GuaranteeType)
            {
                case GuaranteeType.All:
                    value = settings.CompanyShareAll * (TotalSalaryV(settings) + Absence());
                    break;
                case GuaranteeType.Reduced:
                    value = settings.CompanyShareReduced * (TotalSalaryV(settings) + Absence());
                    break;
                case GuaranteeType.WithoutReduced:
                    value = settings.CompanyShareWithoutReduced * (TotalSalaryV(settings) + Absence());
                    break;
                case GuaranteeType.Reduced35Year:
                    value = settings.CompanyShareReduced35Year * (TotalSalaryV(settings) + Absence());
                    break;
            }
            var value2 = string.Format("{0:0.000}", /*Math.Truncate(*/value * 1000/*)*/ / 1000);

            return decimal.Parse(value2);
        }
        /// <summary>
        /// حصة الموظف
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal EmployeeShare(ISettings settings)
        {
            decimal value = 0;
            switch (Employee.SalaryInfo.GuaranteeType)
            {
                case GuaranteeType.All:
                    value = settings.EmployeeShareAll * (TotalSalaryV(settings) + Absence());
                    break;
                case GuaranteeType.Reduced:
                    value = settings.EmployeeShareReduced * (TotalSalaryV(settings) + Absence());
                    break;
                case GuaranteeType.WithoutReduced:
                    value = settings.EmployeeShareWithoutReduced * (TotalSalaryV(settings) + Absence());
                    break;
                case GuaranteeType.Reduced35Year:
                    value = settings.EmployeeShareReduced35Year * (TotalSalaryV(settings) + Absence());
                    break;
            }
            var value2 = string.Format("{0:0.000}", value /*Math.Truncate(value * 1000) / 1000*/);

            return decimal.Parse(value2);
        }
        /// <summary>
        /// حصة الخزانة
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal SafeShare(ISettings settings)
        {
            decimal value = 0;
            switch (Employee.SalaryInfo.GuaranteeType)
            {
                case GuaranteeType.All:
                    value = settings.SafeShareAll * (TotalSalary(settings) + Absence());
                    break;
                case GuaranteeType.Reduced:
                    value = settings.SafeShareReduced * (TotalSalary(settings) + Absence());
                    break;

            }
            var value2 = string.Format("{0:0.000}", Math.Truncate(value * 1000) / 1000);

            return decimal.Parse(value2);
        }

        // public decimal StampTax(ISettings settings) => NetSalary(settings) * settings.StampTax;
        /// <summary>
        /// الخاضع
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal SubjectSalary(ISettings settings)
            => TotalSalary(settings) - SanctionDiscount() - EmployeeShare(settings) - SolidarityFund(settings) - Grouplife(settings);

        public decimal SubjectSalary1(ISettings settings)
           => NetSalary1(settings) - ExemptionTax(settings) + IncomeTax(settings);

        public decimal StampTax(ISettings settings)
        {
            string stampTaxLen = ""; string stampTaxLen2 = ""; string stampTaxLen1 = ""; int Len = 0;

            var x = Math.Round((NetSalary1(settings) * settings.StampTax), 3);
            stampTaxLen = x.ToString();//((NetSalary(settings) * settings.StampTax)).ToString(); 
            stampTaxLen1 = (stampTaxLen).Substring(0, (stampTaxLen).LastIndexOf("."));
            stampTaxLen2 = (stampTaxLen).Substring((stampTaxLen).LastIndexOf(".") + 1, 3);
            Len = Convert.ToInt32((stampTaxLen2.ToString()).Substring(0, 3));
            if (Len > 500)
            {
                stampTaxLen = Math.Round(x).ToString();
                //stampTaxLen2 = ".500";
                //stampTaxLen = stampTaxLen1 + stampTaxLen2;
            }
            else
            {
                stampTaxLen2 = ".500";
                stampTaxLen = stampTaxLen1 + stampTaxLen2;

            }
            //stampTaxLen = Math.Round(x).ToString();
            decimal stampTax = 0;
            stampTax = Convert.ToDecimal(0);
            var value = string.Format("{0:0.000}",stampTax * 1000 / 1000);
            return decimal.Parse(value);

        }

   
        /// <summary>
        /// /////////////////منفرد الخاضع
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal Subject(ISettings settings)
                => TotalSalary(settings)  - SanctionDiscount() - ExemptionTax(settings) - EmployeeShare(settings) - SolidarityFund(settings) - Grouplife(settings);
        
        
        /// <summary>
        /// EDIT BY HAITHEM الحياة الجماعي
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal Grouplife(ISettings settings)
        {
            if (Employee.SalaryInfo.GroupLifeChich == false)
            {
                decimal Grouplife = 0;
                Grouplife = ((TotalSalaryV(settings) + Absence()) * settings.Grouplife);
                var value2 = string.Format("{0:0.000}", Math.Truncate(Grouplife * 1000) / 1000);
                return decimal.Parse(value2);
            }
            else return 0;
        }
         
        /// <summary>
        ///العامة -- ضريبة الجهاد
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        //public decimal JihadTax(ISettings settings)
        //{
        //    decimal jihadValu = 0;
        //    jihadValu = Math.Round(((TotalSalary(settings) - EmployeeShare(settings)) * settings.JihadTax), 3);
        //    var value2 = string.Format("{0:0.000}", jihadValu * 1000 / 1000);
        //    return decimal.Parse(value2);

        //}
        ///الخاصة -- ضريبة الجهاد
        public decimal JihadTax(ISettings settings)
        {
            decimal jihadValu = 0;
            jihadValu = Math.Round(((TotalSalary(settings) - EmployeeShare(settings) - SolidarityFund(settings)) * settings.JihadTax), 3);
            var value2 = string.Format("{0:0.000}",/* Math.Truncate(*/jihadValu * 1000/*)*/ / 1000);
            return decimal.Parse(value2);

        }

        /// <summary>
        /// مجموع الخصميات
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        /// 

        public decimal TotalDiscount(ISettings settings)

        {
            var Advance1 = Employee?.AdvancePayments.Where(s => s.EmployeeId == EmployeeId).Sum(pp => pp.InstallmentValue);
            decimal DiscountValues = 0;
            
            DiscountValues = +SolidarityFund(settings)
                    + JihadTax(settings) + IncomeTax(settings) + Tadawel() + EmployeeShare(settings) + Grouplife(settings) + AdvancePeymentFreez() + AdvancePeymentNOtFreez() + DiscountPrimuimm() - (PremiumActive) + Absence() + Sanction1()/*+ CompanyShare(settings)*/ /*(SalaryPremiums.Where(p => p.Premium.IsSubject == false && p.Premium.IsTemporary == false && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount).Sum(p => p.Value)*/;


            var value2 = string.Format("{0:0.000}",/* Math.Truncate(*/DiscountValues * 1000/*)*/ / 1000);

            return decimal.Parse(value2);
        }



        public decimal AdvancePeymentNOtFreez()

        {
            decimal Advance1 = 0;
         
            if (Employee.SalaryInfo.AdvancePremiumFreezeState == false)

            {
                Advance1 = AdvancePaymentDetails?.Sum(pp => pp.Value) ?? 0;
            }
            else
            {
                Advance1 = AdvancePaymentDetails.Where(s => s.IsFrozen == IsFrozen.IsFrozen)?.Sum(pp => pp.Value) ?? 0;

            }
            decimal DiscountValues = 0;
        
            DiscountValues = Advance1;



            var value2 = string.Format("{0:0.000}", Math.Truncate(DiscountValues * 1000) / 1000);

            return decimal.Parse(value2);


        }
        public decimal AdvancePeymentFreez()

        {
            decimal Advance1 = 0;

            decimal DiscountValues = 0;
            if (Employee.SalaryInfo.AdvancePremiumFreezeState == false)

            {
                Advance1 = Employee?.AdvancePayments.Where(s => s.EmployeeId == EmployeeId && s.Premium?.IsFrozen == IsFrozen.IsFrozen && s.Premium?.ISAdvancePremmium == ISAdvancePremmium.ISAdvance)?.Sum(pp => pp.InstallmentValue) ?? 0;
               // var Advance2 = AdvancePaymentDetails.Where(s => s.SalaryId == SalaryId && s.AdvancePayment.Premium?.IsFrozen == IsFrozen.IsNotFrozen && s.AdvancePayment.Premium?.ISAdvancePremmium == ISAdvancePremmium.ISAdvance)?.Sum(pp => pp.Value) ?? 0;

            }
            else
            {
                return 0;
            }
            DiscountValues = Advance1;



            var value2 = string.Format("{0:0.000}", Math.Truncate(DiscountValues * 1000) / 1000);

            return decimal.Parse(value2);

        }

        public decimal DiscountPrimuimm()

        {
            // var Advance1 = Employee?.AdvancePayments.Where(s => s.EmployeeId == EmployeeId).Sum(pp => pp.InstallmentValue);
            decimal DiscountValues = 0;
            DiscountValues = (SalaryPremiums.Where(p => /*p.Premium.IsSubject == IsSubject.IsNotSubject  &&*/ p.Premium.DiscountOrBoun == DiscountOrBoun.Discount && p.Premium.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance).Sum(p => p.Value)
                + Employee.Premiums.Where(p => /*p.Premium.IsSubject == IsSubject.IsNotSubject  &&*/ p.Premium.DiscountOrBoun == DiscountOrBoun.Discount && p.Premium.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && p.MonthDate == MonthDate).Sum(p => p.Value));

            var value2 = string.Format("{0:0.000}", Math.Truncate(DiscountValues * 1000) / 1000);

            return decimal.Parse(value2);
        }

        /// <summary>
        /// ضريبة الدخل
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal IncomeTax(ISettings settings)
        {
            decimal incomeTax = 0;
            if (SubjectSalary(settings) - ExemptionTax(settings) <= 1000)
            {
                incomeTax = (SubjectSalary(settings) - ExemptionTax(settings)) * settings.IncomeTaxOne;
                var incomeTaxV = string.Format("{0:0.000}", /*Math.Truncate(*/incomeTax * 1000/*)*/ / 1000);
                return decimal.Parse(incomeTaxV);

                //return (SubjectSalary(settings) - ExemptionTax(settings)) * settings.IncomeTaxOne;
            }

            var value = 1000 * settings.IncomeTaxOne;
            incomeTax = (SubjectSalary(settings) - ExemptionTax(settings) - 1000) * settings.IncomeTaxTwo;
            var value2 = string.Format("{0:0.000}", /*Math.Truncate(*/incomeTax * 1000/*)*/ / 1000);

            return decimal.Parse(value2) + value;
        }

        /// <summary>
        /// ضريبة الاعفاء
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal ExemptionTax(ISettings settings)
        {
            decimal exemptionTax = 0;
            if (Employee.SocialStatus == SocialStatus.Single)
            {
                exemptionTax = settings.ExemptionTaxOne;
            }
            else if ((Employee.SocialStatus == SocialStatus.Divorcee || Employee.SocialStatus == SocialStatus.Marrid ||
                     Employee.SocialStatus == SocialStatus.Widower || Employee.SocialStatus == SocialStatus.MarridAndNurture) && Employee.Gender == Gender.Male)
            {
                if (Employee.ChildernCount > 0)
                    exemptionTax = settings.ExemptionTaxTwo
                                   + (settings.ChilderPermium
                                   * Employee.ChildernCount ?? 0);
                else
                    exemptionTax = settings.ExemptionTaxTwo;
            }
            else if ((Employee.SocialStatus == SocialStatus.Divorcee ||
                   Employee.SocialStatus == SocialStatus.Widower || Employee.SocialStatus == SocialStatus.MarridAndNurture) && Employee.Gender == Gender.Female)
            {
                if (Employee.ChildernCount > 0)
                    exemptionTax = settings.ExemptionTaxTwo
                                   + (settings.ChilderPermium
                                   * Employee.ChildernCount ?? 0);
                else
                    exemptionTax = settings.ExemptionTaxTwo;
            }
            else if ((Employee.SocialStatus == SocialStatus.Marrid) && Employee.Gender == Gender.Female)
            {
                exemptionTax = settings.ExemptionTaxOne;
            }
            var value = string.Format("{0:0.000}",/* Math.Truncate(*/exemptionTax * 1000/*)*/ / 1000);

            return decimal.Parse(value);
        }

        ////
        /////////////////////////////////////////////////////////// // LIC Haithem 7/4/2020

        /// <summary>
        /// اجمالي الخصميات
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal Discount(ISettings settings)
        {
            //// update by Haithem  



            decimal dd = 0;

            dd = (SalaryPremiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Discount).Sum(p => p.Value));

            var value = string.Format("{0:0.000}", /*Math.Truncate(*/dd * 1000/*)*/ / 1000);

            return decimal.Parse(value);




        }

        /// <summary>
        /// اجمالي الخصميات
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal AllBouns(ISettings settings)
        {
            //// update by Haithem  



            decimal dd = 0;

            //if (SalaryPremiums.Any(p => p.Premium.IsSubject == true && p.Premium.IsSubject == true &&(p.Premium.DiscountOrBoun == DiscountOrBoun.Boun || p.Premium.DiscountOrBoun == DiscountOrBoun.Boun)))
            //{

            dd = (SalaryPremiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Boun).Sum(p => p.Value) + Employee.Premiums.Where(p => p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value));


            //}


            var value = string.Format("{0:0.000}",/* Math.Truncate(*/dd * 1000/*)*/ / 1000);

            return decimal.Parse(value);




        }




        decimal dd, gg, hh = 0;
        /// <summary>
        ///صافي الدخل 
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal NetSalary(ISettings settings)
        {

            var _vacatio = _VacationDaysLeave();
            var sickV = SickVacation(settings);
            //***************************************
            decimal? Advance = 0;
            //foreach (var advancePayment in Employee.AdvancePayments.ToList())
            //{                         
            //    var advanceP= Employee.AdvancePayments.FirstOrDefault(e => e.PremiumId == advancePayment.Premium.PremiumId && e.EmployeeId == EmployeeId);
            //    if (advanceP != null)
            //    {

            //        var advancePaymentDetails = AdvancePaymentDetails.FirstOrDefault(e => e.SalaryId == SalaryId && e.AdvancePaymentId == advancePayment.AdvancePaymentId);
            //        if (advancePaymentDetails != null)
            //        {
            //            var salaryEmp = advancePayment.AdvancePaymentDetails.Where(a => a.MonthDate >= (new DateTime(advancePayment.DeductionDate.Year, advancePayment.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId);
            //            var AdvanceRepayment = advancePayment.AdvancePaymentDetails.Where(a => a.MonthDate >= (new DateTime(advancePayment.DeductionDate.Year, advancePayment.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId && a.Repayment == true);
            //            var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum() - advancePaymentDetails.Value;

            //            Advance = AdvancePeymentNOtFreez();
            //                // +(advancePayment.InstallmentValue > (advancePayment.AllValue - empSalary) ? (advancePayment.AllValue - empSalary) <= 0 ? 0 : (advancePayment.AllValue - empSalary) : advancePayment.InstallmentValue);
            //        }
            //    }
            //}
           //***************************************
            var fsfsf = (BasicSalary) * ((decimal)_vacatio / 30) * (settings.SickVacation);
          
            dd = TotalSalary(settings) - TotalDiscount(settings)+RewindValue
                 + Math.Round((SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount).Sum(p => p.Value)), 3)
                 + Math.Round((Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value)), 3)
                 + Math.Round((Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount && p.MonthDate == MonthDate).Sum(p => p.Value)), 3)
                 + Advance ?? 0;

            var value = string.Format("{0:0.000}", /*Math.Truncate(*/dd * 1000/*)*/ / 1000);
            return decimal.Parse(value);




        }
        /// <summary>
        /// صافي الدخل بإستتناء احتساب قيمة الترجيع للمرتب
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal NetSalary1(ISettings settings)
        {

            var _vacatio = _VacationDaysLeave();
            var sickV = SickVacation(settings);
            //***************************************
            decimal? Advance = 0;
            //foreach (var advancePayment in Employee.AdvancePayments.ToList())
            //{
            //    var advanceP = Employee.AdvancePayments.FirstOrDefault(e => e.PremiumId == advancePayment.Premium.PremiumId && e.EmployeeId == EmployeeId);
            //    if (advanceP != null)
            //    {

            //        var advancePaymentDetails = AdvancePaymentDetails.FirstOrDefault(e => e.SalaryId == SalaryId && e.AdvancePaymentId == advancePayment.AdvancePaymentId);
            //        if (advancePaymentDetails != null)
            //        {
            //            var salaryEmp = advancePayment.AdvancePaymentDetails.Where(a => a.MonthDate >= (new DateTime(advancePayment.DeductionDate.Year, advancePayment.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId);
            //            var AdvanceRepayment = advancePayment.AdvancePaymentDetails.Where(a => a.MonthDate >= (new DateTime(advancePayment.DeductionDate.Year, advancePayment.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId && a.Repayment == true);
            //            var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum() - advancePaymentDetails.Value;

            //            Advance = +(advancePayment.InstallmentValue > (advancePayment.AllValue - empSalary) ? (advancePayment.AllValue - empSalary) <= 0 ? 0 : (advancePayment.AllValue - empSalary) : advancePayment.InstallmentValue);
            //        }
            //    }
            //}
            //***************************************
            var fsfsf = (BasicSalary) * ((decimal)_vacatio / 30) * (settings.SickVacation);

            dd = TotalSalary(settings) - TotalDiscount(settings)
                 + Math.Round((SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount).Sum(p => p.Value)), 3)
                 + Math.Round((Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value)), 3)
                 + Math.Round((Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Discount && p.MonthDate == MonthDate).Sum(p => p.Value)), 3)
                 + Advance ?? 0;

            var value = string.Format("{0:0.000}", /*Math.Truncate(*/dd * 1000/*)*/ / 1000);
            return decimal.Parse(value);




        }
        /// <summary>
        /// اجمالي المرتب
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal TotalSalary(ISettings settings)
        {
            decimal basicSalary;
            //if (Employee.Vacations?.Any(d => d.VacationType.VacationEssential == VacationEssential.Sick))
            //    basicSalary = (BasicSalary + ExtraValue + ExtraGeneralValue + AccumulatedValue) * SickVacation(settings);
            //else if (Employee.Vacations.Any(d => d.VacationType.VacationEssential == VacationEssential.sickleave))
            //    basicSalary = (BasicSalary + ExtraValue + ExtraGeneralValue + AccumulatedValue) * SickLeave(settings);
            //else
            basicSalary = (BasicSalary );

            var employeePremium = Employee.Premiums.Count > 0 ? Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject && p.MonthDate == MonthDate).Sum(p => p.Value) : 0;
            var value3 = basicSalary + SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun).Sum(p => p.Value) + Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value) + ExtraWork(settings) + ExtraWorkVacation(settings) + ExtraWork(settings) - Absence() - SickVacation(settings) - SickLeave(settings);
            var value2 = string.Format("{0:0.000}", value3);

            return decimal.Parse(value2);

        }
        /// <summary>
        ///  اجمالي المرتب لحتساب المرضية واصابة العمل
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal TotalSalaryV(ISettings settings)
        {
            decimal basicSalary;
         
            basicSalary = (BasicSalary );

            var employeePremium = Employee.Premiums.Count > 0 ? Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject && p.MonthDate == MonthDate).Sum(p => p.Value) : 0;
            var value3 = basicSalary + SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun).Sum(p => p.Value) + Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value) + ExtraWork(settings) + ExtraWorkVacation(settings) + ExtraWork(settings) - Absence();
            var value2 = string.Format("{0:0.000}", value3);

            return decimal.Parse(value2);

        }
        /// <summary>
        /// الاضافي
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal ExtraWork(ISettings settings)
        {
            if (ExtraWorkHoures != 0 && settings.ExtraWork != 0)
            {
                var ExtraW = (BasicSalary + ExtraValue + ExtraGeneralValue) / 210 * (ExtraWorkHoures * settings.ExtraWork);
                var value = string.Format("{0:0.000}", Math.Truncate(ExtraW * 1000) / 1000);
                return decimal.Parse(value);
                // return (BasicSalary + ExtraValue + ExtraGeneralValue) / 210 * (ExtraWorkHoures * settings.ExtraWork);
            }
            return 0;
        }
        /// <summary>
        /// الاضافي الممتاز
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal ExtraWorkVacation(ISettings settings)
        {
            if (ExtraWorkVacationHoures != 0 && settings.ExtraWorkVacation != 0)
            {
                var ExtraW = (BasicSalary + ExtraValue + ExtraGeneralValue) / 210 * (ExtraWorkVacationHoures * settings.ExtraWorkVacation);
                var value = string.Format("{0:0.000}", Math.Truncate(ExtraW * 1000) / 1000);
                return decimal.Parse(value);
                // return (BasicSalary + ExtraValue + ExtraGeneralValue) / 210 * (ExtraWorkVacationHoures * settings.ExtraWorkVacation);
            }
            return 0;
        }
        public decimal SanctionDiscount1()
        {
            decimal Ab = 0;

            if (Sanction != 0)

                Ab = (BasicSalary) / 30 * Sanction;
            var value = string.Format("{0:0.000}", Math.Truncate(Ab * 1000) / 1000);

            return decimal.Parse(value);
        }
        /// <summary>
        /// الغياب
        /// </summary>
        /// <returns></returns>
        /// <summary>
        /// الغياب
        /// </summary>
        /// <returns></returns>
        public decimal Absence()
        {
            decimal Ab = 0;

            //if (AbsenceDays != 0)

            //    Ab= (BasicSalary + ExtraValue + ExtraGeneralValue) / 30 * AbsenceDays;
            // if (AbsenceDays != 0)
            DateTime monthDate;
            DateTime date = DateTime.Now.Date;
            monthDate = MonthDate;
            var employeePremium = Employee.Premiums.Count > 0 ? Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject && p.MonthDate == MonthDate).Sum(p => p.Value) : 0;

            //&& s.Date.Month == monthDate.Month
            //    && s.Date.Year == monthDate.Year)
            int Abs = Employee?.Absences.Where(s => s.EmployeeId == EmployeeId
                   && s.DeductionMonth == monthDate.Month
                && s.DeductionYear == monthDate.Year).Sum(abc => abc.AbsenceDay) ?? 0;

            if (Abs != 0)
            {
                Ab = (BasicSalary + ExtraValue + ExtraGeneralValue + (SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject).Sum(p => p.Value)) + employeePremium) / 30 * Abs;

            }

            var value = string.Format("{0:0.000}",/* Math.Truncate(*/Ab * 1000/*) *// 1000);

            return decimal.Parse(value);
        }

        public decimal Absence(DateTime date)
        {
            decimal Ab = 0;

            //if (AbsenceDays != 0)

            //    Ab= (BasicSalary + ExtraValue + ExtraGeneralValue) / 30 * AbsenceDays;
            // if (AbsenceDays != 0)

            DateTime monthDate;
            monthDate = date;

            int Abs = Employee?.Absences.Where(s => s.EmployeeId == EmployeeId
                && s.Date.Month == monthDate.Month
                && s.Date.Year == monthDate.Year).Sum(abc => abc.AbsenceDay) ?? 0;

            if (Abs != 0)
                Ab = (BasicSalary + ExtraValue + ExtraGeneralValue) / 30 * Abs;

            var value = string.Format("{0:0.000}", Math.Truncate(Ab * 1000) / 1000);

            return decimal.Parse(value);
        }
        /// <summary>
        /// أيام الغياب
        public int AbsenceDayEmployee(DateTime date)
        {
            DateTime monthDate;
            monthDate = date;

            int Abs = Employee?.Absences.Where(s => s.EmployeeId == EmployeeId
                && s.Date.Month == monthDate.Month
                && s.Date.Year == monthDate.Year).Sum(abc => abc.AbsenceDay) ?? 0;



            return Abs;
        }

        //***////*/*/*//////////////// الجزاءات

      
        /// <summary>
        /// الجزاءات
        /// </summary>
        /// <returns></returns>
        public decimal Sanction1()
        {
            decimal Ab = 0;

            //if (AbsenceDays != 0)

            //    Ab= (BasicSalary + ExtraValue + ExtraGeneralValue) / 30 * AbsenceDays;
            // if (AbsenceDays != 0)
            DateTime monthDate;
            DateTime date = DateTime.Now.Date;
            monthDate = MonthDate;
            //int g = int.Parse(monthDate.Month.ToString());

            int Abs = Employee?.Sanctions.Where(s => s.EmployeeId == EmployeeId
                && s.DeductionMonth == monthDate.Month
                && s.DeductionYear == monthDate.Year).Sum(abc => abc.SanctionDay) ?? 0;

            if (Abs != 0)
                Ab = (BasicSalary + ExtraValue + ExtraGeneralValue) / 30 * Abs;

            var value = string.Format("{0:0.000}", /*Math.Truncate(*/Ab * 1000/*) *// 1000);

            return decimal.Parse(value);
        }

        public decimal SanctionDiscount()
        {
            decimal Ab = 0;

            int Abs = Employee?.Sanctions.Where(s => s.EmployeeId == EmployeeId
                && s.Date.Month == MonthDate.Month
                && s.Date.Year == MonthDate.Year).Sum(abc => abc.Date.Day) ?? 0;

            if (Abs != 0)
                Ab = (BasicSalary + ExtraValue + ExtraGeneralValue + (SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject).Sum(p => p.Value))) / 30 * Abs;

            var value = string.Format("{0:0.000}",/* Math.Truncate(*/Ab * 1000/*)*/ / 1000);

            return decimal.Parse(value);


        }
        /// <summary>
        /// أيام العقوبة
        public int SanctionDayEmployee(DateTime date)
        {
            DateTime monthDate;
            monthDate = date;
            int Abs = Employee?.Sanctions.Where(s => s.EmployeeId == EmployeeId
                && s.Date.Month == monthDate.Month
                && s.Date.Year == monthDate.Year).Sum(abc => abc.SanctionDay) ?? 0;



            return Abs;
        }



        
        /// <summary>
        /// المحول للمصرف
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        public decimal FinalSalary(ISettings settings)
        {
            var finalSalary= TotalSalary(settings) - TotalDiscount(settings)
            + Math.Round((Employee.Premiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject && p.Premium.DiscountOrBoun == DiscountOrBoun.Boun && p.MonthDate == MonthDate).Sum(p => p.Value)), 3)
            + rewindValue();

            var value = string.Format("{0:0.000}", Math.Truncate(finalSalary * 1000) / 1000);
            return decimal.Parse(value);
        }

        public decimal GetBasicSalary()
        {

            var result = BasicSalary + ExtraValue + ExtraGeneralValue + Absence();
            var value = string.Format("{0:0.000}", result);
            return decimal.Parse(value);

        }
        /// <summary>
        /// المرتب الاساسي للطلبة 
        ///  add by ali alherbade 20-07-2019
        /// </summary>
        /// <returns>المرتب الاساسي + الزياد (100)/ 4</returns>
        public decimal StudyBasicSalary() => (BasicSalary + ExtraValue) / 4;

        //السلف
        public decimal InstallmentValueAdvancePremiumInside()
        {

            decimal installmentValueInside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate.Month < MonthDate.Month && a.IsInside).Sum(a => a.InstallmentValue);

            return installmentValueInside;
        }
        // السلف عادية - غير مؤقتة
        public decimal ValueAdvancePremiumIsNotTemporary()
        {

            decimal IsNotTemporaryValue = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate.Month == MonthDate.Month && a.Premium.IsTemporary == IsTemporary.IsNotTemporary).Sum(a => a.InstallmentValue);

            return IsNotTemporaryValue;
        }
        // السلف مؤقتة
        public decimal ValueAdvancePremiumIsTemporary()
        {

            decimal IsTemporaryValue = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate.Month == MonthDate.Month && a.Premium.IsTemporary == IsTemporary.IsTemporary).Sum(a => a.InstallmentValue);

            return IsTemporaryValue;
        }
        public decimal InstallmentValueAdvancePremiumOutside()
        {

            decimal installmentValueOutside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                 && a.DeductionDate.Month < MonthDate.Month && a.IsInside == false).Sum(a => a.InstallmentValue);

            return installmentValueOutside;
        }
        public decimal InstallmentValue()
        {
            decimal valueAdvancePremiumInside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                                    && a.IsInside).Sum(a => a.RestValue);
            decimal installmentValueInside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate < MonthDate && a.IsInside).Sum(a => a.InstallmentValue);

            decimal valueAdvancePremiumOutside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                                    && a.IsInside == false).Sum(a => a.RestValue);
            decimal installmentValueOutside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate < MonthDate && a.IsInside == false).Sum(a => a.InstallmentValue);

            decimal sumAdvancePremiumInside = Employee.Salaries.Where(s => s.IsClose && s.MonthDate < MonthDate)
                            .Sum(s => s.AdvancePremiumInside);

            decimal sumAdvancePremiumOutside = Employee.Salaries.Where(s => s.IsClose && s.MonthDate < MonthDate)
                            .Sum(s => s.AdvancePremiumOutside);

            if (sumAdvancePremiumInside >= valueAdvancePremiumInside)
                installmentValueInside = 0;
            else if (sumAdvancePremiumInside + installmentValueInside > valueAdvancePremiumInside)
                installmentValueInside = valueAdvancePremiumInside - sumAdvancePremiumInside;

            if (sumAdvancePremiumOutside >= valueAdvancePremiumOutside)
                installmentValueOutside = 0;
            else if (sumAdvancePremiumOutside + installmentValueOutside > valueAdvancePremiumOutside)
                installmentValueOutside = valueAdvancePremiumOutside - sumAdvancePremiumOutside;

            return installmentValueInside + installmentValueOutside;
        }
        public ICollection<EmployeePremium> EmployeePremium { get; } = new HashSet<EmployeePremium>();
        public ICollection<AdvancePaymentDetails> AdvancePaymentDetails { get; } = new HashSet<AdvancePaymentDetails>();
        public ICollection<SalaryPremium> SalaryPremiums { get; } = new HashSet<SalaryPremium>();
        public ICollection<HistorySubsended> HistorySubsendeds { get; } = new HashSet<HistorySubsended>();
        public ICollection<TemporaryPremium> TemporaryPremiums { get; } = new HashSet<TemporaryPremium>();
        public void Closed() => IsClose = true;
        public void SuspendedTrue(string suspendedNote)
        {
            SuspendedNote = suspendedNote;
            IsSuspended = true;
        }
        public void InsideAdvancePremiumFreeze()
        {
            AdvancePremiumInside = 0;
        }
        public void OutsideAdvancePremiumFreeze()
        {
            AdvancePremiumOutside = 0;
        }
        public void InsideAdvancePremiumAllow()
        {
            decimal valueAdvancePremiumInside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                                   && a.IsInside).Sum(a => a.RestValue);
            decimal installmentValueInside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate < MonthDate && a.IsInside).Sum(a => a.InstallmentValue);

            decimal sumAdvancePremiumInside = Employee.Salaries.Where(s => s.IsClose && s.MonthDate < MonthDate)
                            .Sum(s => s.AdvancePremiumInside);

            if (sumAdvancePremiumInside >= valueAdvancePremiumInside)
                installmentValueInside = 0;
            else if (sumAdvancePremiumInside + installmentValueInside > valueAdvancePremiumInside)
                installmentValueInside = valueAdvancePremiumInside - sumAdvancePremiumInside;

            AdvancePremiumInside = installmentValueInside;
        }
        public void OutsideAdvancePremiumAllow()
        {
            decimal valueAdvancePremiumOutside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                                    && a.IsInside == false).Sum(a => a.RestValue);
            decimal installmentValueOutside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate < MonthDate && a.IsInside == false).Sum(a => a.InstallmentValue);

            decimal sumAdvancePremiumOutside = Employee.Salaries.Where(s => s.IsClose && s.MonthDate < MonthDate)
                            .Sum(s => s.AdvancePremiumOutside);

            if (sumAdvancePremiumOutside >= valueAdvancePremiumOutside)
                installmentValueOutside = 0;
            else if (sumAdvancePremiumOutside + installmentValueOutside > valueAdvancePremiumOutside)
                installmentValueOutside = valueAdvancePremiumOutside - sumAdvancePremiumOutside;

            AdvancePremiumOutside = installmentValueOutside;
        }
        public void SuspendedSalary() => IsSubsendedSalary = true;

        public void SuspendedFalse() => IsSuspended = false;
        public void Modify(string taxBondNumber, string solidarityFundBondNumber, string socialSecurityFundBondNumber)
        {
            TaxBondNumber = taxBondNumber;
            SolidarityFundBondNumber = solidarityFundBondNumber;
            SocialSecurityFundBondNumber = socialSecurityFundBondNumber;
        }
        public void ModifySubsended()
        {
            IsSuspended = true;
        }
        public void Modify(decimal extraWorkHoures, decimal extraWorkVacationHoures, int absenceDays,int sanctionDays
            , decimal prepaidSalary, decimal sanction, decimal advancePremiumInside, decimal advancePremiumOutside, decimal accumulatedValue, decimal rewindValue
            , IEnumerable<PremiumDto> premiumDtos)
        {
            if (IsClose)
                throw new Exception("cannot modify the salaies is closed");

            PrepaidSalary = prepaidSalary;
            Sanction = sanction;
            AdvancePremiumInside = advancePremiumInside;
            AdvancePremiumOutside = advancePremiumOutside;
            AbsenceDays = absenceDays;
            SanctionDays = sanctionDays;
            ExtraWorkHoures = extraWorkHoures;
            ExtraWorkVacationHoures = extraWorkVacationHoures;
            AccumulatedValue = accumulatedValue;
            RewindValue = rewindValue;
            foreach (var dto in premiumDtos.ToList())
            {
                var salaryPremium = SalaryPremiums.FirstOrDefault(e => e.PremiumId == dto.Premium.PremiumId
                                                                           && e.SalaryId == SalaryId);
               
                if (salaryPremium == null)
                {

                    SalaryPremiums.Add(new SalaryPremium()
                    {
                        Salary = this,
                        Premium = dto?.Premium,
                        PremiumId = dto?.Premium.PremiumId ?? 0,
                        SalaryId = SalaryId,
                        IsAdvansePremmium = dto.Premium?.ISAdvancePremmium ?? 0,
                        IsTemporary = dto.Premium?.IsTemporary ?? 0,
                        Value = dto.Value,
                        MonthDate = this.MonthDate,
                        ////////////////////////////
                    });
                }

                else
                {
                    salaryPremium.Modify(dto.Value);
                }

                var advancePayment = Employee.AdvancePayments.FirstOrDefault(e => e.PremiumId == dto.Premium.PremiumId && e.EmployeeId == EmployeeId);
                //AdvancePaymentDetails.FirstOrDefault(e => e.AdvancePayment.EmployeeId == EmployeeId);
                                                                          
                if (advancePayment != null)
                {
                        var advancePaymentDetails = AdvancePaymentDetails.FirstOrDefault(e => e.SalaryId == SalaryId && e.AdvancePaymentId == advancePayment.AdvancePaymentId);
                        var salaryEmp = advancePayment.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(advancePayment.DeductionDate.Year, advancePayment.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId);// ls.AdvancePaymentDetails.Where(a=>a.MonthDate >= ls.DeductionDate);
                        var AdvanceRepayment = advancePayment.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(advancePayment.DeductionDate.Year, advancePayment.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId && a.Repayment == true);
                        var empSalary = salaryEmp?.Select(s => s.Value).Sum()??0 + AdvanceRepayment?.Select(s => s.PaymentValue).Sum()??0 - advancePaymentDetails?.Value??0;

                        decimal APDetails = advancePayment.InstallmentValue > (advancePayment.AllValue - empSalary) ? (advancePayment.AllValue - empSalary) <= 0 ? 0 : (advancePayment.AllValue - empSalary) : advancePayment.InstallmentValue;
                    if (advancePaymentDetails == null)
                    {

                        //******************************************************
                        AdvancePaymentDetails.Add(new AdvancePaymentDetails()
                        {
                            AdvancePaymentId = Employee.AdvancePayments.FirstOrDefault(e => e.PremiumId == dto.Premium.PremiumId && e.EmployeeId == EmployeeId).AdvancePaymentId,
                            Value = APDetails,// dto.Value,
                            MonthDate = this.MonthDate,
                            IsFrozen = dto.Premium?.IsFrozen ?? 0,
                            IsTemporary = dto.Premium?.IsTemporary ?? 0,
                            SalaryId= SalaryId,
                        });
                        advancePayment.Repayment = (advancePayment.AllValue - empSalary) <= 0 ? true : false;
                    }
                    else
                    {
                        advancePaymentDetails.Modify(advancePayment.AdvancePaymentId
                            , APDetails, this.MonthDate, dto.Premium?.IsTemporary ?? 0
                            , dto.Premium?.IsFrozen ?? 0, SalaryId);
                        advancePayment.Repayment = (advancePayment.AllValue - empSalary) <= 0 ? true : false;
                    }
                }
               


            }
        }
        public void Update(IList<Holiday> holidays, IList<Employee> employees, ISettings settings
            , IList<SalaryUnit> salaryUnits)
        {
            var year = MonthDate.Year;
            decimal extraWorkHoure = 0;
            decimal extraWorkVacationHoure = 0;

            var extraworks = Employee.Extraworks.Where(e => (e.DateFrom.Year == MonthDate.Year
                                                             && e.DateFrom.Date.Month == MonthDate.Month)
                                                            || (e.DateTo.Year == MonthDate.Year &&
                                                                e.DateTo.Month == MonthDate.Month));

            foreach (var extrawork in extraworks)
            {
                var calculatedDate = extrawork.DateFrom.Date;

                while (calculatedDate.Day <= extrawork.DateTo.Day)
                {
                    if (holidays.Any(h => h.DateFrom(year) <= calculatedDate && h.DateTo(year) >= calculatedDate))
                    {
                        extraWorkVacationHoure += extrawork.HoursCount;
                        calculatedDate = calculatedDate.AddDays(1);
                        continue;
                    }

                    switch (calculatedDate.DayOfWeek)
                    {
                        case DayOfWeek.Friday:
                            if (settings.Friday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Monday:
                            if (settings.Monday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Saturday:
                            if (settings.Saturday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Sunday:
                            if (settings.Sunday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Thursday:
                            if (settings.Thursday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Tuesday:
                            if (settings.Tuesday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Wednesday:
                            if (settings.Wednesday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        default:
                            throw new ArgumentOutOfRangeException(nameof(calculatedDate));
                    }
                    // التأكد من التاريخ(اخر يوم من الشهر)
                    if (calculatedDate.Day < DateTime.DaysInMonth(calculatedDate.Year, calculatedDate.Month))
                        calculatedDate = calculatedDate.AddDays(1);
                    else
                        break;
                }
            }
           
            BasicSalary = Employee.JobInfo.JobType == JobType.Designation
                                              ? Employee.GetBasicSalaryByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                                              : BasicSalary;
            AbsenceDays = Employee.Absences.Count(a => a.Date.Month == MonthDate.Month && a.Date.Year == MonthDate.Year);
            SanctionDays = Employee.Sanctions.Count(a => a.Date.Month == MonthDate.Month && a.Date.Year == MonthDate.Year); ;
            BankBranchId = Employee.SalaryInfo.BankBranchId;
            ExtraValue = Employee.JobInfo.JobType == JobType.Designation
                ? Employee.GetExtraValueByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                : Employee.SalaryInfo.ExtraValue;
            ExtraGeneralValue = Employee.JobInfo.JobType == JobType.Designation
                ? Employee.GetExtraGeneralValueByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                : Employee.SalaryInfo.ExtraGeneralValue;
            BondNumber = Employee.SalaryInfo.BondNumber;
            FileNumber = Employee.SalaryInfo.FileNumber;
            ////حسبة الايام من غير العطل
            //ExtraWorkHoures = extraWorkHoure;
            // حسبة ايام العطل
            //ExtraWorkVacationHoures = extraWorkVacationHoure;
            JobNumber = Employee?.JobInfo?.JobNumber.ToString ();
            
            if (Employee.AdvancePayments.Count() > 0)
            {
                    foreach (var premium in Employee.AdvancePayments)
                    {
                    var advancePaymentDetails = AdvancePaymentDetails.FirstOrDefault(e => e.SalaryId == SalaryId && e.AdvancePaymentId == premium.AdvancePaymentId);
                    var salaryEmp = premium.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(premium.DeductionDate.Year, premium.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == premium.AdvancePaymentId);// ls.AdvancePaymentDetails.Where(a=>a.MonthDate >= ls.DeductionDate);
                    var AdvanceRepayment = premium.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(premium.DeductionDate.Year, premium.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == premium.AdvancePaymentId && a.Repayment == true);
                    var empSalary = salaryEmp?.Select(s => s.Value).Sum()??0 + AdvanceRepayment?.Select(s => s.PaymentValue).Sum()??0 - advancePaymentDetails?.Value??0;

                    decimal APDetails = premium.InstallmentValue > (premium.AllValue - empSalary) ? (premium.AllValue - empSalary) <= 0 ? 0 : (premium.AllValue - empSalary) : premium.InstallmentValue;

                        if (advancePaymentDetails == null)
                        {
                            AdvancePaymentDetails.Add(new AdvancePaymentDetails()
                                {
                                    AdvancePaymentId = Employee.AdvancePayments.FirstOrDefault(e => e.PremiumId == premium.Premium.PremiumId && e.EmployeeId == EmployeeId).AdvancePaymentId,
                                    Value = APDetails,//premium.InstallmentValue,
                                    MonthDate = this.MonthDate,
                                    IsFrozen = premium.Premium?.IsFrozen ?? 0,
                                    IsTemporary = premium.Premium?.IsTemporary ?? 0,
                                    SalaryId = SalaryId,
                                });
                        premium.Repayment = (premium.AllValue - empSalary) <= 0 ? true : false;
                    }
                        else
                        {
                            advancePaymentDetails.Modify(premium.AdvancePaymentId
                                    , APDetails, this.MonthDate, premium.Premium?.IsTemporary ?? 0
                                    , premium.Premium?.IsFrozen ?? 0, SalaryId);
                        premium.Repayment = (premium.AllValue - empSalary) <= 0 ? true : false;
                    }
                    }
            }
            if (Employee.Premiums.Count() > 0)
            {
                foreach (var empPremium in Employee.Premiums.Where(e => e.MonthDate.Date == DateTime.MinValue.Date))
                {
                    empPremium.Modify(empPremium.Value, empPremium.ISAdvancePremmium, this.MonthDate);
                }
                foreach (var empPremium in Employee.Premiums.Where(e => e.MonthDate == this.MonthDate))
                {
                    empPremium.Modify(empPremium.Value, empPremium.ISAdvancePremmium, this.MonthDate);
                }
            }

        }
        public void Update(IList<Holiday> holidays, IList<Employee> employees, ISettings settings
           , IList<SalaryUnit> salaryUnits,EmployeeSalary EmpSal,Salary sal)
        {
            var year = MonthDate.Year;
            decimal extraWorkHoure = 0;
            decimal extraWorkVacationHoure = 0;

            var extraworks = Employee.Extraworks.Where(e => (e.DateFrom.Year == MonthDate.Year
                                                             && e.DateFrom.Date.Month == MonthDate.Month)
                                                            || (e.DateTo.Year == MonthDate.Year &&
                                                                e.DateTo.Month == MonthDate.Month));

            foreach (var extrawork in extraworks)
            {
                var calculatedDate = extrawork.DateFrom.Date;

                while (calculatedDate.Day <= extrawork.DateTo.Day)
                {
                    if (holidays.Any(h => h.DateFrom(year) <= calculatedDate && h.DateTo(year) >= calculatedDate))
                    {
                        extraWorkVacationHoure += extrawork.HoursCount;
                        calculatedDate = calculatedDate.AddDays(1);
                        continue;
                    }

                    switch (calculatedDate.DayOfWeek)
                    {
                        case DayOfWeek.Friday:
                            if (settings.Friday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Monday:
                            if (settings.Monday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Saturday:
                            if (settings.Saturday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Sunday:
                            if (settings.Sunday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Thursday:
                            if (settings.Thursday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Tuesday:
                            if (settings.Tuesday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Wednesday:
                            if (settings.Wednesday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        default:
                            throw new ArgumentOutOfRangeException(nameof(calculatedDate));
                    }
                    // التأكد من التاريخ(اخر يوم من الشهر)
                    if (calculatedDate.Day < DateTime.DaysInMonth(calculatedDate.Year, calculatedDate.Month))
                        calculatedDate = calculatedDate.AddDays(1);
                    else
                        break;
                }
            }

            //  BasicSalary = EmpSal.BasicSalary;
            if (Employee.SalaryInfo.FinancialImportState)
            {
                BasicSalary = EmpSal.BasicSalary;
                }
            else
            {
                BasicSalary = Employee.JobInfo.JobType == JobType.Designation
                                                                 ? Employee.GetBasicSalaryByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                                                                 : BasicSalary;

            }
            AbsenceDays = Employee.Absences.Count(a => a.Date.Month == MonthDate.Month && a.Date.Year == MonthDate.Year);
            SanctionDays = Employee.Sanctions.Count(a => a.DeductionMonth == MonthDate.Month && a.DeductionYear == MonthDate.Year);


            BankBranchId = Employee.SalaryInfo.BankBranchId;
            ExtraValue = Employee.JobInfo.JobType == JobType.Designation
                ? Employee.GetExtraValueByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                : Employee.SalaryInfo.ExtraValue;
            ExtraGeneralValue = Employee.JobInfo.JobType == JobType.Designation
                ? Employee.GetExtraGeneralValueByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                : Employee.SalaryInfo.ExtraGeneralValue;
            BondNumber = Employee.SalaryInfo.BondNumber;
            FileNumber = Employee.SalaryInfo.FileNumber;          
            JobNumber = Employee?.JobInfo?.JobNumber.ToString();
            
            //************************************************
            AbsenceValue = EmpSal.Absence;
            Sanction = EmpSal.SanctionDiscount;
            AccumulatedValue = AccumulatedValue;
            SickVacationValue = EmpSal.SickVacation;
            SickLeaveValue = EmpSal.SickLeave;
            SolidarityFundValue = EmpSal.SolidarityFund;
            SubsistenceValue =sal.Subsistence(settings);
            Reward = sal.RewardValue();
            CompanyShareValue = EmpSal.CompanyShare;
            EmployeeShareValue = EmpSal.EmpShare;
            SafeShareValue = EmpSal.SafeShare;
            SubjectSalaryValue = EmpSal.SubjectSalary;
            StampTaxValue = EmpSal.StampTax;
            JihadTaxValue = EmpSal.JihadTax;
            TotalDiscountValue = EmpSal.TotalDiscount;
            IncomeTaxValue = EmpSal.IncomeTax;
            ExemptionTaxValue = EmpSal.ExemptionTax;
            NetSalaryValue = EmpSal.NetSalary;
            TotalSalaryValue = EmpSal.TotalSalary;
            ExtraWorkValue = EmpSal.ExtraWork;
            ExtraWorkVacationValue = EmpSal.ExtraWorkVacation;
            FinalSalaryValue = EmpSal.FinalSalary;
            //Reward = EmpSal.RewindValue;   
            AlimonyValue = EmpSal?.AlimonyValue??0;
            ClampExtraValue = EmpSal?.ClampExtra ?? 0;

            //**************************************************
            if (Employee.EmployeeId == 1111)
            {
                var x = 1;
            }
            if (Employee.AdvancePayments.Count() > 0)
            {
                foreach (var premium in Employee.AdvancePayments)
                {
                    var advancePaymentDetails = AdvancePaymentDetails.FirstOrDefault(e => e.SalaryId == SalaryId && e.AdvancePaymentId == premium.AdvancePaymentId);
                    var salaryEmp = premium.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(premium.DeductionDate.Year, premium.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == premium.AdvancePaymentId);// ls.AdvancePaymentDetails.Where(a=>a.MonthDate >= ls.DeductionDate);
                    var AdvanceRepayment = premium.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(premium.DeductionDate.Year, premium.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == premium.AdvancePaymentId && a.Repayment == true);
                    var empSalary = salaryEmp?.Select(s => s.Value).Sum() ?? 0 + AdvanceRepayment?.Select(s => s.PaymentValue).Sum() ?? 0 - advancePaymentDetails?.Value ?? 0;

                    decimal APDetails = premium.InstallmentValue > (premium.AllValue - empSalary) ? (premium.AllValue - empSalary) <= 0 ? 0 : (premium.AllValue - empSalary) : premium.InstallmentValue;

                    if (advancePaymentDetails == null)
                    {
                        AdvancePaymentDetails.Add(new AdvancePaymentDetails()
                        {
                            AdvancePaymentId = Employee.AdvancePayments.FirstOrDefault(e => e.PremiumId == premium.Premium.PremiumId && e.EmployeeId == EmployeeId).AdvancePaymentId,
                            Value = advancePaymentDetails?.Repayment==false? APDetails:0,//premium.InstallmentValue,
                            MonthDate = this.MonthDate,
                            IsFrozen = premium.Premium?.IsFrozen ?? 0, 
                            IsTemporary = premium.Premium?.IsTemporary ?? 0,
                            SalaryId = SalaryId,
                        });
                        premium.Repayment = (premium.AllValue - empSalary) <= 0 ? true : false;
                    }
                    else
                    {
                        advancePaymentDetails.Modify(premium.AdvancePaymentId
                                , advancePaymentDetails?.Repayment == false ? APDetails : 0
                                , this.MonthDate, premium.Premium?.IsTemporary ?? 0
                                , premium.Premium?.IsFrozen ?? 0, SalaryId);
                        premium.Repayment = (premium.AllValue - empSalary) <= 0 ? true : false;
                    }
                }
            }
            if (Employee.Premiums.Count() > 0)
            {
                foreach (var empPremium in Employee.Premiums.Where(e => e.MonthDate.Date == DateTime.MinValue.Date))
                {
                    empPremium.Modify(empPremium.Value, empPremium.ISAdvancePremmium, this.MonthDate);
                }
                foreach (var empPremium in Employee.Premiums.Where(e => e.MonthDate == this.MonthDate))
                {
                    empPremium.Modify(empPremium.Value, empPremium.ISAdvancePremmium, this.MonthDate);
                }
            }

        }

        public void Update(Salary salary, AdvancePayment advancePayments, decimal apDetail)
        {
            AdvancePaymentDetails.Add(new AdvancePaymentDetails()
            {
                AdvancePaymentId = advancePayments.AdvancePaymentId,
                SalaryId = salary.SalaryId,
                Value = apDetail,
                MonthDate = salary.MonthDate,
                IsTemporary = IsTemporary.IsNotTemporary,
                IsFrozen = IsFrozen.IsNotFrozen,
            });
        }
        public void Update(Salary salary, AdvancePaymentDetails advancePaymentDetails)
        {
            var value = 0;
            advancePaymentDetails.Modify(value);
        }
    }
   
}
