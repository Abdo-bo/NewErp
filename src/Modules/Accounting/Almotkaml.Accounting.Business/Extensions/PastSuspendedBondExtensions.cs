using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class PastSuspendedBondExtensions
    {
        public static IEnumerable<PastSuspendedBondGridRow> ToGrid(
            this IEnumerable<PastSuspendedBond> pastSuspendedBonds)
            => pastSuspendedBonds.Select(p => new PastSuspendedBondGridRow()
            {
                Value = p.Value,
                BankAccount =p.BankAccount?.Name,
                BondNumber = p.BondNumber,
                Date = p.Date.FormatToString(),
                Note = p.Note,
                PastSuspendedBondId = p.PastSuspendedBondId,
            });
    }
}