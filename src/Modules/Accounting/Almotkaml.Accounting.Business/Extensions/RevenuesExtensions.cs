using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class RevenuesExtensions
    {
        public static IEnumerable<RevenueGridRow> ToGrid(
            this IEnumerable<Revenue> revenue)
            => revenue.Select(p => new RevenueGridRow()
            {
                Value = p.Value,
                BankAccount =p.BankAccount?.Name,
                Date = p.Date.FormatToString(),
                Note = p.Note,
                RevenueId=p.RevenueId,
                RevenuesType=p.RevenuesType,
                Statement = p.Statement,
                BankAccountId=p.BankAccountId,
                CostCenterId=p.CostCenterId??0,
                CostCenter=p.CostCenter?.Name,
                CreditAccount=p.CreditAccount?.Name,
                CreditAccountId=p.CreditAccountId?? 0,
                IsClosed= p.IsClosed ,
                RecordNumber=p.RecordNumber,
            });
    }
}