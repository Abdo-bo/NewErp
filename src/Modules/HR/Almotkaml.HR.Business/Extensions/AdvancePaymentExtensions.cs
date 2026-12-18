using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class AdvancePaymentExtensions
    {
        public static IEnumerable<AdvancePaymentGridRow> ToGrid(this IEnumerable<AdvancePayment> advancePayments)
            => advancePayments.Select(d => new AdvancePaymentGridRow()
            {
                EmployeeID=d.EmployeeId,
                PremiumId=d.PremiumId,
                AdvancePaymentId = d.AdvancePaymentId,
                DeductionDate = d.DeductionDate.FormatToString(),
                EmployeeName = d.Employee?.GetFullName(),
                InstallmentValue = d.InstallmentValue,
                Value = d.RestValue,
                PremiumName=d?.Premium?.Name,
                AllValue=d.AllValue,
                jobnumber=d.Employee?.JobInfo?.JobNumber.ToString(),               
                IsInside = d.IsInside ? "داخلية" : "خارجية"
            });
        public static IEnumerable<AdvanseNameListItem> ToListPremiumums(this IEnumerable<Premium> premium)
            => premium.Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance &&s.DiscountOrBoun==DiscountOrBoun.Discount).Select(d => new AdvanseNameListItem()
            {
                Name = d.Name,
                AdvanseNameID = d.PremiumId
            });
        public static IEnumerable<AdvancePaymentDetailsGridRow>ToGrid(this IEnumerable<AdvancePaymentDetails> advancePayments)
           => advancePayments.Select(d => new AdvancePaymentDetailsGridRow()
           {
               EmployeeID = d.AdvancePayment.EmployeeId,
               PremiumId = d.AdvancePayment.PremiumId,
               AdvancePaymentId = d.AdvancePaymentId,
               DeductionDate = d.AdvancePayment.DeductionDate.FormatToString(),
               EmployeeName = d.AdvancePayment.Employee?.GetFullName(),
               InstallmentValue = d.AdvancePayment.InstallmentValue,
               Value = d.Value,
               PremiumName = d.AdvancePayment?.Premium?.Name,
               AllValue = d.AdvancePayment.AllValue,
               jobnumber = d.AdvancePayment.Employee?.JobInfo?.JobNumber.ToString(),
               IsFrozen=d.IsFrozen,
               MonthDate=d.MonthDate.FormatToString(),
               PaymentDate=d.PaymentDate.FormatToString(),
               PaymentType=d.PaymentType,
               PaymentValue=d.PaymentValue,
               Repayment=d.Repayment,
               WithADiscount=d.WithADiscount,
           });
    }
}