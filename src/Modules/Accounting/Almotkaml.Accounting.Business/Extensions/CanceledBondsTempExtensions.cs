using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    public static class CanceledBondsTempExtensions
    {
        public static IEnumerable<CanceledBondsTempGrid> ToGrid(
            this IEnumerable<CanceledBondesTemp> canceledBondesTemp)
            => canceledBondesTemp.Select(p => new CanceledBondsTempGrid()
            {
                Value = p.Value,
                BondNumber = p.BondNumber,
                BankAccountName = p.BankAccount?.Name,
                Date = p.Date.FormatToString(),
                CancelDate=p.CancelDate.FormatToString(),
                Receiver = p.Receiver,
                Note = p.Note,
                Aprovel=p.Aprovel,
                CanceledID = p.CanceledBondesId,
                IsClosed=p.IsClosed,
                BankAccountId=p.BankAccountId,
            });
        public static IEnumerable<CanceledBondsTempReportGrid> ToReportGrid(this IEnumerable<CanceledBondesTemp> CanceledBondesTempRe)
        {
            return CanceledBondesTempRe.Select(b => new CanceledBondsTempReportGrid()
            {
           
                Date = b.Date.FormatToString(),
                Note = b.Note,
                CancelDate = b.CancelDate.FormatToString(),
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver,
                Value = b.Value,
            });
        }
    }
}
