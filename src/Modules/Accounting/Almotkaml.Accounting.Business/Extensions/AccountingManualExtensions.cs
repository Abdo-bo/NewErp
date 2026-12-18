using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class AccountingManualExtensions
    {
        public static IEnumerable<AccountingManualListItem> ToList(this IEnumerable<AccountingManual> accountingManuals)
            => accountingManuals.Select(a => new AccountingManualListItem()
            {
                AccountingManualId = a.AccountingManualId,
                Name = a.Name,
                Number = a.Number
            });
        public static IList<AccountingManualGridRow> ToGrid(this IEnumerable<AccountingManual> accountingManuals)
            => accountingManuals.Select(a => new AccountingManualGridRow()
            {
                AccountingManualId = a.AccountingManualId,
                ParentManualId= a.ParentId,
                ManualName = a.Name,
                Number = a.Number,
                LevelName = a.Level?.Name
            }).ToList();

        public static IList<AuthorizedForAccount> ToAuthorizedAccounts(this IEnumerable<AccountingManual> accountingManuals)
            => accountingManuals.Select(a => new AuthorizedForAccount()
            {
                AccountingManualId = a.AccountingManualId,
                AccountingManualName = a.Name,
                AccountingManualNumber = a.Number,
            }).ToList();
        public static IList<AuthorizedForAccount> ToAuthorizedAccounts(this IEnumerable<AccountingManual> accountingManuals, BaseAuthorization baseAuthorization)
            => accountingManuals.Select(a => new AuthorizedForAccount()
            {
                AccountingManualId = a.AccountingManualId,
                AccountingManualName = a.Name,
                AccountingManualNumber = a.Number,
                Value = baseAuthorization.BaseAuthorizationDetails
                    .FirstOrDefault(d => d.AccountId == a.AccountingManualId)?.Value ?? 0
            }).ToList();

        public static IList<AuthorizedForAccount> ToAuthorizedAccounts(this IEnumerable<AccountingManual> accountingManuals, IList<AuthorizationDetail> authorizationDetails)
            => accountingManuals.Select(a => new AuthorizedForAccount()
            {
                AccountingManualId = a.AccountingManualId,
                AccountingManualName = a.Name,
                AccountingManualNumber = a.Number,
                Value = authorizationDetails.FirstOrDefault(d => d.BaseAuthorizationDetail.AccountId == a.AccountingManualId)?.Value ?? 0
            }).ToList();
    }


}
