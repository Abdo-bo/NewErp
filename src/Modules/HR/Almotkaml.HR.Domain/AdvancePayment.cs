using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class AdvancePayment
    {
        public static AdvancePayment New( int employeeId, decimal value, decimal installmentValue
            , DateTime deductionDate, bool isInside, DateTime date,int id, bool repayment)
        {
            var advancePayment = new AdvancePayment()
            {
                PremiumId = id,
                AllValue = value,
                EmployeeId = employeeId,
                RestValue = value,
                InstallmentValue = installmentValue,
                DeductionDate = deductionDate,
                IsInside = isInside,
                Date = date,
               // Repayment=repayment
            };

            return advancePayment;
        }
        public static AdvancePayment New(int employeeId, Employee employee, decimal value, decimal installmentValue, DateTime deductionDate
                            , bool isInside, DateTime date,int id, bool repayment)
        {
            var advancePayment = new AdvancePayment()
            {
                AllValue = value,
                PremiumId = id,
                EmployeeId = employeeId,
                RestValue = value,
                InstallmentValue = installmentValue,
                DeductionDate = deductionDate,
                IsInside = isInside,
                Date = date,
                Repayment=repayment
            };

            return advancePayment;
        }
        public int AdvancePaymentId { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public int PremiumId { get; set; }
        public Premium Premium { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal RestValue { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal AllValue { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal InstallmentValue { get; set; }
        public bool IsInside { get; set; }
        public DateTime DeductionDate { get; set; } // تاريخ بدء الخصم
        public DateTime Date { get; set; } // تاريخ بدء الخصم
        public bool Repayment { get; set; }
        public ICollection<AdvancePaymentDetails> AdvancePaymentDetails { get; set; } = new HashSet<AdvancePaymentDetails>();

        public void Modify(decimal value, decimal installmentValue, DateTime deductionDate,
                    bool isInside, DateTime date,int id)
        {
            PremiumId = id;            
            RestValue = value;
            InstallmentValue = installmentValue;
            DeductionDate = deductionDate;
            IsInside = isInside;
            Date = date;
        }
        public void Modify(decimal value, decimal allValue, decimal installmentValue, DateTime deductionDate,
                   bool isInside, DateTime date, int id)
        {
            PremiumId = id;
            RestValue = value;
            InstallmentValue = installmentValue;
            DeductionDate = deductionDate;
            IsInside = isInside;
            Date = date;
            AllValue = allValue;
        }
        public void Modify(decimal value, decimal installmentValue, DateTime deductionDate,
                   bool isInside, DateTime date, int id, bool repayment)
        {
            PremiumId = id;
            RestValue = value;
            InstallmentValue = installmentValue;
            DeductionDate = deductionDate;
            IsInside = isInside;
            Date = date;
            Repayment = repayment;
        }
        public void Modify(bool repayment)
        {
            Repayment = repayment;
        }
        public void Modify(AdvancePaymentDetails APDetails, IsFrozen isFrozen)
        {
            APDetails.Modify(APDetails.AdvancePaymentId,APDetails.Value,
                APDetails.MonthDate, APDetails.IsTemporary,
                isFrozen, APDetails.SalaryId);
        }
    }
}