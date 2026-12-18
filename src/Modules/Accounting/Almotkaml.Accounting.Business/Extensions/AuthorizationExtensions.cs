using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class AuthorizationExtensions
    {
        public static IEnumerable<AuthorizationListItem> ToList(this IEnumerable<Authorization> authorizations)
            => authorizations.Select(a => new AuthorizationListItem()
            {
                AuthorizationNumber = a.Number,
                AuthorizationId = a.AuthorizationId
            });
        public static IEnumerable<AuthorizationListItem> ToAllList(this IEnumerable<Authorization> authorizations)
          => authorizations.Select(a => new AuthorizationListItem()
          {
              AuthorizationNumber = string.Join("- ", a.Number),
              AuthorizationId = a.AuthorizationId
          });
        public static IList<AuthorizedForAccount> ToSimilarList(this IEnumerable<AuthorizedForAccount> accounts)
            => accounts.Select(r => new AuthorizedForAccount()
            {
                AccountingManualId = r.AccountingManualId,
                AccountingManualName = r.AccountingManualName,
                AccountingManualNumber = r.AccountingManualNumber
            }).ToList();

        public static IEnumerable<AccountingManualListItem> ToAccountingManualList(
            this IEnumerable<BaseAuthorizationDetail> details)
            => details.Select(d => new AccountingManualListItem()
            {
                Number = d.Account?.Number,
                Name = d.Account?.Name,
                AccountingManualId = d.AccountId
            });

        public static IList<AuthorizationReportGridRow> ToAuthorizationGrid(this IEnumerable<BillBondDetail> billBondDetails)
            => billBondDetails.Select(b => new AuthorizationReportGridRow()
            {
                Date = b.BillBond?.Date.FormatToString(),
                BondNumber = b.BillBond?.BondNumber.ToString(),
                //Balance = ,
                //BalanceTransfer = ,
                Number = b.BillBond?.Number ?? 0,
                AccountingManualName = b.FromAccountingManual?.Name,
                AccountingManualNumber = b.FromAccountingManual?.Number,
                CostCenterName = b.CostCenter?.Name,
                Statement = b.BillBond?.Receiver,
                DocumentNumber = b.DocumentNumber,
                ExchangeRate = b.ExchangeRate,
                Notes = b.Notes,
                TotalCredit = b.Net(),
                //TotalDebt = ,
                Value = b.Value,
            }).ToList();
        public static IList<AuthorizationReportGridRow> ToAuthorizationGrid(this IEnumerable<ReceiptBondDetail> receiptBondDetails)
            => receiptBondDetails.Select(b => new AuthorizationReportGridRow()
            {
                Date = b.ReceiptBond?.Date.FormatToString(),
                BondNumber = b.ReceiptBond?.BondNumber.ToString(),
                //Balance = ,
                //BalanceTransfer = ,
                Number = b.ReceiptBond?.Number ?? 0,
                AccountingManualName = b.ToAccountingManual?.Name,
                AccountingManualNumber = b.ToAccountingManual?.Number,
                CostCenterName = b.CostCenter?.Name,
                Statement = b.ReceiptBond?.Receiver,
                DocumentNumber = b.DocumentNumber,
                ExchangeRate = b.ExchangeRate,
                Notes = b.Notes,
                TotalCredit = b.Net(),
                //TotalDebt = ,
                Value = b.Value,
            }).ToList();

        public static IList<AuthorizationReportGridRow> ToAuthorizationGrid(this IEnumerable<BillCashDetail> billCashDetails)
            => billCashDetails.Select(b => new AuthorizationReportGridRow()
            {
                Date = b.BillCash?.Date.FormatToString(),
                //Balance = ,
                //BalanceTransfer = ,
                Number = b.BillCash?.Number ?? 0,
                AccountingManualName = b.FromAccountingManual?.Name,
                AccountingManualNumber = b.FromAccountingManual?.Number,
                CostCenterName = b.CostCenter?.Name,
                Statement = b.BillCash?.Receiver,
                DocumentNumber = b.DocumentNumber,
                ExchangeRate = b.ExchangeRate,
                Notes = b.Notes,
                //TotalCredit = ,
                TotalDebt = b.Net(),
                Value = b.Value,
            }).ToList();
        public static IList<AuthorizationReportGridRow> ToAuthorizationGrid(this IEnumerable<ReceiptCashDetail> receiptCashDetails)
            => receiptCashDetails.Select(b => new AuthorizationReportGridRow()
            {
                Date = b.ReceiptCash?.Date.FormatToString(),
                //Balance = ,
                //BalanceTransfer = ,
                Number = b.ReceiptCash?.Number ?? 0,
                AccountingManualName = b.ToAccountingManual?.Name,
                AccountingManualNumber = b.ToAccountingManual?.Number,
                CostCenterName = b.CostCenter?.Name,
                Statement = b.ReceiptCash?.Receiver,
                DocumentNumber = b.DocumentNumber,
                ExchangeRate = b.ExchangeRate,
                Notes = b.Notes,
                //TotalCredit = ,
                TotalDebt = b.Net(),
                Value = b.Value,
            }).ToList();
    }
}