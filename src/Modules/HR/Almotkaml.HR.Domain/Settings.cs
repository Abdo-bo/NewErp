using System;
using Almotkaml.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class Settings : ISettings
    {
        private DateTime dateTime;

        public IYearlyVacationRule YearlyVacationRule { get; private set; }
        public DateTime Date { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal SickVacation { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal SickLeave { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraWork { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraWorkVacation { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal SolidarityFund { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal EmployeeShareAll { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal EmployeeShareReduced { get; protected set; }
        public string TextboxFrom { get; protected set; }
        public string TextboxTo { get; protected set; }

        public string NumberCheck { get; protected set; }
        public int Number { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal SafeShareAll { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal SafeShareReduced { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal EmployeeShareWithoutReduced { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal EmployeeShareReduced35Year { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal CompanyShareAll { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal CompanyShareReduced { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal CompanyShareWithoutReduced { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal CompanyShareReduced35Year { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal JihadTax { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExemptionTaxOne { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExemptionTaxTwo { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal IncomeTaxOne { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal IncomeTaxTwo { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal StampTax { get; protected set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ChilderPermium { get; protected set; }
        public bool Saturday { get; protected set; }
        public bool Sunday { get; protected set; }
        public bool Monday { get; protected set; }
        public bool Thursday { get; protected set; }
        public bool Wednesday { get; protected set; }
        public bool Tuesday { get; protected set; }
        public bool Friday { get; protected set; }
        public bool VacationIncludesHolidays { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Grouplife { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Subsistence { get; protected set; }
        public bool StaticOrDynamic { get; set; }
        public string BackUpPath { get; set; }
        public string GeneralorSingleListItems { get; set; }
        //*********************************************************
        public string PremiumAllListItem { get; set; }
        public string PremiumAllSalaryFormListItem { get; set; }
        public int Col { get; set; }
        public int Row { get; set; }
        //*********************************************************
        [Column(TypeName = "decimal(18,3)")]
        public decimal AccumulatedValue { get; protected set; } //المتراكم
        [Column(TypeName = "decimal(18,3)")]
        public decimal RewindValue { get; protected set; } //الترجيع
        //*********************************************************
        public int Banks { get; set; }
        public int CostCenter { get; set; }
        public string SalaryBillItems { get; set; }
        

        public void Initialize(ISettings settings)
        {
            var setting = (Settings)settings;
            TextboxFrom = setting.TextboxFrom;
            TextboxTo = setting.TextboxTo;
            Number = setting.Number;
            NumberCheck = setting.NumberCheck;
            YearlyVacationRule = setting.YearlyVacationRule;
            SafeShareAll = setting.SafeShareAll;
            SafeShareReduced = setting.SafeShareReduced;
            SickVacation = setting.SickVacation;
            SickLeave = setting.SickLeave;
            ExtraWork = setting.ExtraWork;
            ExtraWorkVacation = setting.ExtraWorkVacation;
            SolidarityFund = setting.SolidarityFund;
            EmployeeShareAll = setting.EmployeeShareAll;
            EmployeeShareReduced = setting.EmployeeShareReduced;
            EmployeeShareWithoutReduced = setting.EmployeeShareWithoutReduced;
            EmployeeShareReduced35Year = setting.EmployeeShareReduced35Year;
            CompanyShareAll = setting.CompanyShareAll;
            CompanyShareReduced = setting.CompanyShareReduced;
            CompanyShareWithoutReduced = setting.CompanyShareWithoutReduced;
            CompanyShareReduced35Year = setting.CompanyShareReduced35Year;
            JihadTax = setting.JihadTax;
            ExemptionTaxOne = setting.ExemptionTaxOne;
            ExemptionTaxTwo = setting.ExemptionTaxTwo;
            IncomeTaxOne = setting.IncomeTaxOne;
            IncomeTaxTwo = setting.IncomeTaxTwo;
            StampTax = setting.StampTax;
            ChilderPermium = setting.ChilderPermium;
            Date = setting.Date;
            Saturday = setting.Saturday;
            Sunday = setting.Sunday;
            Monday = setting.Monday;
            Thursday = setting.Thursday;
            Wednesday = setting.Wednesday;
            Tuesday = setting.Tuesday;
            Friday = setting.Friday;
            VacationIncludesHolidays = setting.VacationIncludesHolidays;
            Subsistence = setting.Subsistence;
            StaticOrDynamic = setting.StaticOrDynamic;
            BackUpPath = setting.BackUpPath;
            PremiumAllListItem = setting.PremiumAllListItem;
            PremiumAllSalaryFormListItem = setting.PremiumAllSalaryFormListItem;
            Col = setting.Col;
            Row = setting.Row;
            Banks = setting.Banks;
            CostCenter = setting.CostCenter;
            SalaryBillItems = setting.SalaryBillItems;
        //AccumulatedValue = setting.AccumulatedValue;
        //RewindValue = setting.RewindValue;

        }

        public Settings()
        {

        }
        public Settings(decimal sickVacation, decimal sickLeave, decimal extraWork, decimal extraWorkVacation, decimal solidarityFund, decimal employeeShareAll
            , decimal employeeShareReduced, decimal employeeShareWithoutReduced, decimal employeeShareReduced35Year, decimal companyShareAll
            , decimal companyShareReduced, decimal companyShareWithoutReduced, decimal companyShareReduced35Year, decimal jihadTax
            , decimal exemptionTaxOne, decimal exemptionTaxTwo, decimal stampTax, decimal childerPermium, decimal incomeTaxOne
            , decimal incomeTaxTwo, DateTime date, bool saturday, bool sunday, bool monday, bool thursday, bool wednesday
            , bool tuesday, bool friday, bool vacationIncludesHolidays, decimal subsistence , string backUpPath,bool staticOrDynamic
            , decimal safeShareAll, decimal safeShareReduced, string textboxFrom
            , string textboxTo, int number, string numberCheck/*,decimal rewindValue,decimal accumulatedValue*/)
        {
            NumberCheck = numberCheck;
            Number = number;
            TextboxFrom = textboxFrom;
            TextboxTo = textboxTo;
            SafeShareAll = safeShareAll;
            SafeShareReduced = safeShareReduced;
            SickVacation = sickVacation;
            SickLeave = sickLeave;
            ExtraWork = extraWork;
            ExtraWorkVacation = extraWorkVacation;
            SolidarityFund = solidarityFund;
            EmployeeShareAll = employeeShareAll;
            EmployeeShareReduced = employeeShareReduced;
            EmployeeShareWithoutReduced = employeeShareWithoutReduced;
            EmployeeShareReduced35Year = employeeShareReduced35Year;
            CompanyShareAll = companyShareAll;
            CompanyShareReduced = companyShareReduced;
            CompanyShareWithoutReduced = companyShareWithoutReduced;
            CompanyShareReduced35Year = companyShareReduced35Year;
            JihadTax = jihadTax;
            ExemptionTaxOne = exemptionTaxOne;
            ExemptionTaxTwo = exemptionTaxTwo;
            IncomeTaxOne = incomeTaxOne;
            IncomeTaxTwo = incomeTaxTwo;
            StampTax = stampTax;
            ChilderPermium = childerPermium;
            Date = date;
            Saturday = saturday;
            Sunday = sunday;
            Monday = monday;
            Thursday = thursday;
            Wednesday = wednesday;
            Tuesday = tuesday;
            Friday = friday;
            VacationIncludesHolidays = vacationIncludesHolidays;
            Subsistence = subsistence;
            BackUpPath =backUpPath;
            StaticOrDynamic = staticOrDynamic;
            //AccumulatedValue = accumulatedValue;
            //RewindValue = rewindValue;

        }

        public Settings(decimal grouplife, decimal sickVacation, decimal sickLeave, decimal extraWork, decimal extraWorkVacation, decimal solidarityFund
            , decimal employeeShareAll, decimal employeeShareReduced, decimal employeeShareWithoutReduced
            , decimal employeeShareReduced35Year, decimal companyShareAll, decimal companyShareReduced
            , decimal companyShareWithoutReduced, decimal companyShareReduced35Year, decimal jihadTax
            , decimal exemptionTaxOne, decimal exemptionTaxTwo, decimal stampTax, decimal childerPermium
            , decimal incomeTaxOne, decimal incomeTaxTwo, DateTime dateTime, bool saturday, bool sunday
            , bool monday, bool thursday, bool wednesday, bool tuesday, bool friday, decimal safeShareAll
            , decimal safeShareReduced, string textboxFrom, string textboxTo, int number, string numberCheck
            , bool vacationIncludesHolidays, decimal subsistence,string backUpPath,bool staticOrDynamic, string premiumAllListItem,string premiumAllSalaryFormListItem,int col,int row
            ,int banks ,int costCenter,string salaryBillItems)
        {
            Grouplife = grouplife;
            SickVacation = sickVacation;
            SickLeave = sickLeave;
            ExtraWork = extraWork;
            ExtraWorkVacation = extraWorkVacation;
            SolidarityFund = solidarityFund;
            EmployeeShareAll = employeeShareAll;
            EmployeeShareReduced = employeeShareReduced;
            EmployeeShareWithoutReduced = employeeShareWithoutReduced;
            EmployeeShareReduced35Year = employeeShareReduced35Year;
            CompanyShareAll = companyShareAll;
            CompanyShareReduced = companyShareReduced;
            CompanyShareWithoutReduced = companyShareWithoutReduced;
            CompanyShareReduced35Year = companyShareReduced35Year;
            JihadTax = jihadTax;
            ExemptionTaxOne = exemptionTaxOne;
            ExemptionTaxTwo = exemptionTaxTwo;
            StampTax = stampTax;
            ChilderPermium = childerPermium;
            IncomeTaxOne = incomeTaxOne;
            IncomeTaxTwo = incomeTaxTwo;
            this.dateTime = dateTime;
            Date = dateTime;
            Saturday = saturday;
            Sunday = sunday;
            Monday = monday;
            Thursday = thursday;
            Wednesday = wednesday;
            Tuesday = tuesday;
            Friday = friday;
            SafeShareAll = safeShareAll;
            SafeShareReduced = safeShareReduced;
            TextboxFrom = textboxFrom;
            TextboxTo = textboxTo;
            Number = number;
            NumberCheck = numberCheck;
            VacationIncludesHolidays = vacationIncludesHolidays;
            Subsistence = subsistence;
            BackUpPath = backUpPath;
            StaticOrDynamic = staticOrDynamic;
            PremiumAllListItem = premiumAllListItem;
            PremiumAllSalaryFormListItem = premiumAllSalaryFormListItem;
            Col = col;
            Row = row;
            Banks = banks;
            CostCenter = costCenter;
            SalaryBillItems = salaryBillItems;
    }

        //public Settings(Settings settings, string premiumAllListItem)
        //{
        //    Grouplife = settings.Grouplife;
        //    SickVacation = settings.SickVacation;
        //    SickLeave = settings. SickLeave;
        //    ExtraWork = settings. ExtraWork;
        //    ExtraWorkVacation = settings. ExtraWorkVacation;
        //    SolidarityFund = settings. SolidarityFund;
        //    EmployeeShareAll = settings. EmployeeShareAll;
        //    EmployeeShareReduced = settings. EmployeeShareReduced;
        //    EmployeeShareWithoutReduced = settings. EmployeeShareWithoutReduced;
        //    EmployeeShareReduced35Year = settings. EmployeeShareReduced35Year;
        //    CompanyShareAll = settings. CompanyShareAll;
        //    CompanyShareReduced = settings. CompanyShareReduced;
        //    CompanyShareWithoutReduced = settings. CompanyShareWithoutReduced;
        //    CompanyShareReduced35Year = settings. CompanyShareReduced35Year;
        //    JihadTax = settings. JihadTax;
        //    ExemptionTaxOne = settings. ExemptionTaxOne;
        //    ExemptionTaxTwo = settings. ExemptionTaxTwo;
        //    StampTax = settings. StampTax;
        //    ChilderPermium = settings. ChilderPermium;
        //    IncomeTaxOne = settings. IncomeTaxOne;
        //    IncomeTaxTwo = settings. IncomeTaxTwo;
        //    this.dateTime = settings. dateTime;
        //    Date = settings. dateTime;
        //    Saturday = settings. Saturday;
        //    Sunday = settings. Sunday;
        //    Monday = settings. Monday;
        //    Thursday = settings. Thursday;
        //    Wednesday = settings. Wednesday;
        //    Tuesday = settings. Tuesday;
        //    Friday = settings. Friday;
        //    SafeShareAll = settings. SafeShareAll;
        //    SafeShareReduced = settings. SafeShareReduced;
        //    TextboxFrom = settings. TextboxFrom;
        //    TextboxTo = settings. TextboxTo;
        //    Number = settings. Number;
        //    NumberCheck = settings. NumberCheck;
        //    VacationIncludesHolidays = settings. VacationIncludesHolidays;
           
        //}

    }
    public class PremiumAllListItem
    {
        public int PremiumId { get; set; }
        public string Name { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Value { get; set; }
        public int EmployeeID { get; set; }
        public bool IsSelected { get; set; }
        public DiscountOrBoun DiscountOrBoun { get; set; }
        public ISAdvancePremmium ISAdvancePremmium { get; set; }
        public ISAdvanceInside ISAdvanceInside { get; set; }
        public IsTemporary IsTemporary { get; set; }
        public IsSubject IsSubject { get; set; }
        public IsFrozen IsFrozen { get; set; }
        public PremiumAllListItem()
        { }
           
    }
    public class PremiumAllSalaryFormListItem
    {
        public int PremiumId { get; set; }
        public string Name { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Value { get; set; }
        public int EmployeeID { get; set; }
        public bool IsSelected { get; set; }
        public int? Location { get; set; }
        public string LocationXY { get; set; }
        public DiscountOrBoun DiscountOrBoun { get; set; }
        public ISAdvancePremmium ISAdvancePremmium { get; set; }
        public ISAdvanceInside ISAdvanceInside { get; set; }
        public IsTemporary IsTemporary { get; set; }
        public IsSubject IsSubject { get; set; }
        public IsFrozen IsFrozen { get; set; }
        public SalaryFormReportList SalaryForm { get; set; }
        public PremiumAllSalaryFormListItem()
        { }

    }
    public class SalaryBillItems
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int? AccountingManualId { get; set; }
        public string AccountName { get; set; }
        public SalariesItems SalaryBill { get; set; }
        public int PremiumId { get; set; }
        public SalaryBillItems()
        { }

    }
    public class GeneralorSingleListItems
    {
        public int PremiumId { get; set; }
        public string Name { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Value { get; set; }

        public GeneralorSingleListItems()
        { }

    }


}