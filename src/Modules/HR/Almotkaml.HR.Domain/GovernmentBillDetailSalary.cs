using System;
using Almotkaml.HR.Domain.AccountingDomain.GovernmentBillDetailSalaryFactory;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class GovernmentBillDetailSalary
    {
        public int GovernmentBillDetailSalaryId { get;  set; }
        public GovernmentBillSalary GovernmentBillSalary { get; set; }
        public long GovernmentBillSalaryId { get;  set; }
        public string Statement { get;  set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Value { get;  set; }
        public int? ExtraDebtAccountId { get;  set; }
        public int DebtAccountId { get;  set; }
        public DateTime MonthDate { get; set; }
        public static GovernmentBillDetailSalary New(long governmentBillSalaryId, decimal value, DateTime monthDate
        , int debtAccountId, string statement, int? extraDebtAccountId)
        {
            var governmentBillDetailSalary = new GovernmentBillDetailSalary()
            {
                GovernmentBillSalaryId = governmentBillSalaryId,
                Value = value,
                MonthDate = monthDate,
               DebtAccountId=debtAccountId,
               Statement=statement,
               ExtraDebtAccountId=extraDebtAccountId,
            };

            return governmentBillDetailSalary;
        }
        public GovernmentBillDetailSalaryModifier Modify()
        {
            if (GovernmentBillSalary?.Deport ?? false)
                throw new Exception("cannot modify closed document");

            return new GovernmentBillDetailSalaryModifier(this);
        }
    }
}
