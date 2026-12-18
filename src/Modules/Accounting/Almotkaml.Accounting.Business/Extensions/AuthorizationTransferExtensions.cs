using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class AuthorizationTransferExtensions
    {
        public static IEnumerable<AuthorizationTransferGridRow> ToGrid(this IEnumerable<AuthorizationTransfer> transfers)
            => transfers.Select(a => new AuthorizationTransferGridRow()
            {
                Date = a.Date.FormatToString(),
                Number = a.Number,
                Value = a.AuthorizationTransferDetails.Sum(d => d.Value),// a.Value??0,
                AccountFromName = a.AuthorizationDetailFrom?.BaseAuthorizationDetail?.Account?.Name,
                AccountToName = a.AuthorizationDetailTo?.BaseAuthorizationDetail?.Account?.Name,
                AuthorizationNumberFrom = a.AuthorizationDetailFrom?.Authorization?.Number,
                AuthorizationNumberTo = a.AuthorizationDetailTo?.Authorization?.Number,
                AuthorizationTransferId = a.AuthorizationTransferId,
                Statement = a.Statement,
                BaseAccountName=a.BaseAuthorization?.BaseAccount?.Name,
                DetailsGrid=a.AuthorizationTransferDetails.ToGrid(),
            });

        public static IEnumerable<AuthorizationTransferDetailGridRow> ToGrid(this IEnumerable<AuthorizationTransferDetail> transfers)
           => transfers.Select(a => new AuthorizationTransferDetailGridRow()
           {
               AccountFromName = a.AuthorizationDetailFrom?.BaseAuthorizationDetail?.Account?.Name,
               AccountFromId= a.AuthorizationDetailFrom?.BaseAuthorizationDetail?.AccountId ??0,
               AccountFromNumber= a.AuthorizationDetailFrom?.BaseAuthorizationDetail?.Account?.Number,

               AccountToName = a.AuthorizationDetailTo?.BaseAuthorizationDetail?.Account?.Name,
               AccountToId = a.AuthorizationDetailTo ?.BaseAuthorizationDetail?.AccountId??0,
               AccountToNumnber= a.AuthorizationDetailTo?.BaseAuthorizationDetail?.Account?.Number,

               AuthorizationNumberFrom = a.AuthorizationDetailFrom?.Authorization?.Number,
               AuthorizationNumberTo = a.AuthorizationDetailTo?.Authorization?.Number,
               AuthorizationTransferId = a.AuthorizationTransferId,
               AuthorizationTransferDetailId=a.AuthorizationTransferDetailId,

               Value= a.Value,
               Date = a.AuthorizationTransfer?.Date.FormatToString(),
               Number = a.AuthorizationTransfer?.Number ?? 0,
               Statement=a.AuthorizationTransfer?.Statement,
               BaseAccount=a.AuthorizationTransfer?.BaseAuthorization?.BaseAccount?.Name,
               BaseAccountId = a.AuthorizationTransfer?.BaseAuthorization?.BaseAccountId ?? 0,

           });
        public static IEnumerable<AuthorizationTransferReport> ToReportGrid(this IEnumerable<AuthorizationTransferDetail> transfers)
            => transfers.Select(a => new AuthorizationTransferReport()
            {
                Date = a.AuthorizationTransfer?.Date.FormatToString(),
                Number = a.AuthorizationTransfer?.Number??0,
                Value = a.Value,
                AccountFromName = a.AuthorizationDetailFrom?.BaseAuthorizationDetail?.Account?.Name,
                AccountToName = a.AuthorizationDetailTo?.BaseAuthorizationDetail?.Account?.Name,
                AuthorizationNumberFrom = a.AuthorizationDetailFrom?.Authorization?.Number,
                AuthorizationNumberTo = a.AuthorizationDetailTo?.Authorization?.Number,
                AuthorizationTransferId = a.AuthorizationTransferId,
                Statement = a.AuthorizationTransfer?.Statement,
                BaseAccount=a.BaseAuthorization?.BaseAccount?.Name,
                
            });
    
}
}