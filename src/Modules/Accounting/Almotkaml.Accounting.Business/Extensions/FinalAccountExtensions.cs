using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class FinalAccountExtensions
    {
        public static IList<FinalAccountGridRow> ToFinalGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(b => new FinalAccountGridRow()
            {
              AccountName= b.DebtAccount?.Parent?.ParentId != null ? b.DebtAccount?.Parent?.Name : b.DebtAccount?.Name,
              Number = b.DebtAccount?.Parent?.ParentId != null ? b.DebtAccount?.Parent?.Number : b.DebtAccount?.Number,
                DebtBalance = b.Value,
              AccountId = b.DebtAccount?.Parent?.ParentId != null ? (b.DebtAccount?.ParentId??0) : b.DebtAccountId ,
            }).ToList();
        public static IList<FinalAccountGridRow> ToDebtFinalGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(b => new FinalAccountGridRow()
            {
                AccountName = b.CreditAccount?.Name,
                Number = b.DebtAccount?.Number,
                CridtBalance = b.Value,
                AccountId = b.DebtAccountId,
            }).ToList();
        public static IList<FinalAccountGridRow> ToStampGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(b => new FinalAccountGridRow()
            {
                AccountName = b.StampTaxAccount?.Name,
                Number = b.StampTaxAccount?.Number,
                CridtBalance = b.StampTax??0,
                AccountId = b.StampTaxAccountId??0,
            }).ToList();
        public static IList<FinalAccountGridRow> ToTaxGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(b => new FinalAccountGridRow()
            {
                AccountName = b.ExtraDebtAccount?.Name,
                Number = b.ExtraDebtAccount?.Number,
                CridtBalance = b.ExtraValue??0,
                AccountId = b.ExtraDebtAccountId ?? 0,
            }).ToList();

        public static IList<FinalAccountGridRow> ToFinalGrid(this IEnumerable<GovernmentCustody> governmentCustodies)
            => governmentCustodies.Select(d => new FinalAccountGridRow()
            {
                AccountName = d.CustodyAccount?.Parent?.Name,
                Number = d.CustodyAccount?.Parent?.Number,
                DebtBalance = d.GovernmentCustodyDetails.Sum(e => e.Value),
                AccountId = d.CustodyAccount?.ParentId ?? 0,
            }).ToList();

        public static IList<FinalAccountGridRow> ToFinalGrid(this IEnumerable<GovernmentCustodyDetail> governmentCustodyDetails)
            => governmentCustodyDetails.Select(d => new FinalAccountGridRow()
            {
                AccountName = d.DebtAccount?.Name,
                Number = d.DebtAccount?.Number,
                DebtBalance = d.Value,
                AccountId = d.DebtAccountId,
            }).ToList();

        public static IList<FinalAccountGridRow> ToFinalGrid(this IEnumerable<Revenue> revenues)
            => revenues.Select(d => new FinalAccountGridRow()
            {
                AccountName = d.CreditAccount?.Name,
                Number = d.CreditAccount?.Number,
                CridtBalance = d.Value,
                AccountId = d.CreditAccountId ?? 0,
            }).ToList();
    }

}