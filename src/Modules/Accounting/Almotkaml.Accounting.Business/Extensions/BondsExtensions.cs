using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    public static class BondsExtensions
    {
        //public static IEnumerable<CanceledBondsTempGrid> ToGrid(
        //    this IEnumerable<CanceledBondesTemp> canceledBondesTemp)
        //    => canceledBondesTemp.Select(p => new CanceledBondsTempGrid()
        //    {
        //        Value = p.Value,
        //        BondNumber = p.BondNumber,
        //        BankAccountName = p.AccountingManual?.Name,
        //        Date = p.Date.FormatToString(),
        //        Receiver = p.Receiver,
        //        Note = p.Note,
        //        CanceledID = p.CanceledBondesId,
        //    });
        //public static IEnumerable<CanceledBondsTempReportGrid> ToReportGrid(this IEnumerable<CanceledBondesTemp> CanceledBondesTempRe)
        //{
        //    return CanceledBondesTempRe.Select(b => new CanceledBondsTempReportGrid()
        //    {
           
        //        Date = b.Date.FormatToString(),
        //        Note = b.Note,
        //        BondNumber = b.BondNumber.ToString(),
        //        Receiver = b.Receiver,
        //        Value = b.Value,
        //    });
        //}
    }
}
