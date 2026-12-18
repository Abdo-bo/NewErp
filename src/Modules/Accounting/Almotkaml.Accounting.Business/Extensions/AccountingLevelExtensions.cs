using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class AccountingLevelExtensions
    {
        public static IEnumerable<AccountingLevelGridRow> ToGrid(this IEnumerable<AccountingLevel> accountingLevels)
            => accountingLevels.Select(l => new AccountingLevelGridRow()
            {
                Name = l.Name,
                AccountingLevelId = l.AccountingLevelId,
                Digits = l.Digits
            });

        public static IList<AccountingLevelCheckListItem> ToCheckList(this IEnumerable<AccountingLevel> accountingLevels)
            => accountingLevels.Select(l => new AccountingLevelCheckListItem()
            {
                AccountingLevelId = l.AccountingLevelId,
                Name = l.Name,
                IsSelected = false
            }).ToList();
    }
}