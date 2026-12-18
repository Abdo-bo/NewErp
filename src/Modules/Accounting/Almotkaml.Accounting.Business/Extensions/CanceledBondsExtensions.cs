using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    public static class CanceledBondsExtensions
    {
        public static IEnumerable<CanceledBondsGridList> ToGrid(this IEnumerable<CanceledBondes> costCenters)
            => costCenters.Select(c => new CanceledBondsGridList()
            {
                BondNumber = c.BondNumber,
                BankAccountName = c.AccountingManual?.Name,
                BankAccountId = c.AccountingManualId,
                CanceledID = c.CanceledBondesId,
                Date = c.Date.FormatToString(),
                CancelDate = c.CancelDate.FormatToString(),
                Receiver = c.Receiver,
                Value = c.Value,
                Note=c.Note,
               // UserName = 
                
                
            });
    }
}
