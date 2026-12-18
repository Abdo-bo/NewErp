using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class AdvancePaymentDetails
    {

        public int AdvancePaymentDetailsId { get; set; }
        public int AdvancePaymentId { get; set; }
        public AdvancePayment AdvancePayment { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Value { get; set; }
        public DateTime MonthDate { get; set; }
        public IsTemporary IsTemporary { get; set; }
        public IsFrozen IsFrozen { get; set; }
        public long SalaryId { get; set; }
        public Salary Salary { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PaymentValue { get; set; }
        public bool Repayment { get; set; }
        public PaymentType PaymentType { get; set; }
        public bool WithADiscount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int BankBranchId { get; set; }
        public string BondNumber { get; set; }
        public string CheckNumber { get; set; }
        public static AdvancePaymentDetails New(int advancePaymentId, decimal value, DateTime monthDate
          , IsTemporary isTemporary, IsFrozen isFrozen, long salaryId)
        {
            var advancePaymentDetails = new AdvancePaymentDetails()
            {
                AdvancePaymentId = advancePaymentId,
                Value = value,
                MonthDate = monthDate,
                IsTemporary = isTemporary,
                IsFrozen = isFrozen,
                SalaryId = salaryId,
            };

            return advancePaymentDetails;
        }

        public static AdvancePaymentDetails New(int advancePaymentId, decimal value, DateTime monthDate
            , IsTemporary isTemporary, IsFrozen isFrozen, long salaryId
             , decimal paymentValue, PaymentType paymentType, bool repayment, bool withADiscount
            , DateTime paymentDate, int bankBranchId, string bondNumber, string checkNumber)
        {
            var advancePaymentDetails = new AdvancePaymentDetails()
            {
                AdvancePaymentId = advancePaymentId,
                Value = value,
                MonthDate = monthDate,
                IsTemporary = isTemporary,
                IsFrozen = isFrozen,
                SalaryId = salaryId,
                PaymentValue = paymentValue,
                PaymentType = paymentType,
                Repayment = repayment,
                WithADiscount = withADiscount,
                PaymentDate = paymentDate,
                BankBranchId = bankBranchId,
                BondNumber = bondNumber,
                CheckNumber = checkNumber,
            };

            return advancePaymentDetails;
        }
        public void Modify(int advancePaymentId, decimal value, DateTime monthDate
          , IsTemporary isTemporary, IsFrozen isFrozen, long salaryId)
        {
            AdvancePaymentId = advancePaymentId;
            Value = value;
            MonthDate = monthDate;
            IsTemporary = isTemporary;
            IsFrozen = isFrozen;
            SalaryId = salaryId;
        }
        public void Modify(int advancePaymentId, decimal value, DateTime monthDate
            , IsTemporary isTemporary, IsFrozen isFrozen, long salaryId
             , decimal paymentValue, PaymentType paymentType, bool repayment, bool withADiscount
            , DateTime paymentDate, int bankBranchId, string bondNumber, string checkNumber)
        {
            AdvancePaymentId = advancePaymentId;
            Value = value;
            MonthDate = monthDate;
            IsTemporary = isTemporary;
            IsFrozen = isFrozen;
            SalaryId = salaryId;
            PaymentValue = paymentValue;
            PaymentType = paymentType;
            Repayment = repayment;
            WithADiscount = withADiscount;
            PaymentDate = paymentDate;
            BankBranchId = bankBranchId;
            BondNumber = bondNumber;
            CheckNumber = checkNumber;
        }

        public void Modify(bool repayment)
        {
            Repayment = repayment;
        }
        public void Modify(decimal value)
        {
            Value = value;
        }
        public void Modify(IsFrozen isFrozen)
        {
            IsFrozen = isFrozen;
        }
    }
}