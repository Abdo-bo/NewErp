using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class EmployeePremium
    {
        public static EmployeePremium New( Employee employee, Premium premium, decimal value
            ,  int isadvance, ISAdvancePremmium isAdvancePremmium
            , IsTemporary IsTemporary, AdvancePayment advancePayment,DateTime monthDate)
        {
            var employeePremium = new EmployeePremium()
            {
                AdvancePayment = advancePayment,
                Employee = employee,
                Premium = premium,
                Value = value,
                IsAdvansePremmium=isadvance,
                IsTemporary = IsTemporary,
                ISAdvancePremmium = isAdvancePremmium,
                MonthDate= monthDate,
            };

            return employeePremium;
        }
        public static EmployeePremium New( int employeeId, int premiumId, decimal value, int isadvance
            , IsTemporary IsTemporary, ISAdvancePremmium isAdvancePremmium , DateTime monthDate)
        {
            var employeePremium = new EmployeePremium()
            {
                EmployeeId = employeeId,
                PremiumId = premiumId,
                IsAdvansePremmium = isadvance,
                Value = value,
                ISAdvancePremmium = isAdvancePremmium,
                IsTemporary = IsTemporary,
                MonthDate= monthDate,
            };

            return employeePremium;
        }
        public int EmployeePremiumId { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public int PremiumId { get; set; }
        public Premium Premium { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Value { get; set; }
        public int IsAdvansePremmium { get; set; }
        public AdvancePayment AdvancePayment { get; set; }
        public ISAdvancePremmium ISAdvancePremmium { get; set; }
        public IsTemporary IsTemporary { get; set; }
        public DateTime MonthDate { get; set; }
        public void Modify(decimal value,int isadvance, ISAdvancePremmium isAdvancePremmium)
        {
            Value = value;
            IsAdvansePremmium = isadvance;
            ISAdvancePremmium = isAdvancePremmium;
        }
        public void Modify(decimal value, ISAdvancePremmium isAdvancePremmium, DateTime monthDate)
        {
            Value = value;
            ISAdvancePremmium = isAdvancePremmium;
            MonthDate = monthDate;
        }
       
    }
}