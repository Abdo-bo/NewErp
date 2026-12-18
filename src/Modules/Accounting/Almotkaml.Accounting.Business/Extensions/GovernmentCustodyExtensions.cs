using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class GovernmentCustodyExtensions
    {
        public static IEnumerable<ClosedCustodyGridRow> ToClosedCustodyGrid(this IEnumerable<GovernmentCustody> governmentCustodies)
            => governmentCustodies.Select(b => new ClosedCustodyGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                CustodyId = b.GovernmentCustodyId,
                ToAccountingManualName = b.CreditAccount?.GetNumberWithName(),
                IsDeported = b.Entry.IsDeported,
                Statement = b.Statement,
                Receiver = b.Receiver,
                TotalValue = b.GovernmentCustodyDetails.Sum(d => d.Value)
            });

        public static IEnumerable<GovernmentCustodyGridRow> ToGrid(this IEnumerable<GovernmentCustody> governmentCustodies)
            => governmentCustodies.Select(b => new GovernmentCustodyGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                CustodyId = b.GovernmentCustodyId,
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver,
                CustodyAccountingManualName = b.CustodyAccount?.Name,
                CustodyType = b.Type,
                PaymentMethod = b.PaymentMethod.GetValueOrDefault()
            }).OrderBy(c=>c.Date.ToDateTime());

        public static IEnumerable<GovernmentCustodyDetailGridRow> ToGrid(this IEnumerable<GovernmentCustodyDetail> details, IAuthorizationTransferRepository repository)
            => details.Select(d => new GovernmentCustodyDetailGridRow()
            {
                AuthorizationNumber = d.Authorization?.Number,
                Value = d.Value,
                DebtAccountName = d.DebtAccount?.Name,
                DebtAccountNumber = d.DebtAccount?.Number,
                GrandAccountName = d.DebtAccount?.Parent?.Name,
                GrandAccountNumber = d.DebtAccount?.Parent?.Number,
                
                Note = d.Note,
                GovernmentCustodyDetailId = d.GovernmentCustodyDetailId,
                
                TotalAuthorizationsToDate = d.AuthorizationId == null
                    ? 0
                    : repository.GetSpentBalanceForAccount(d.DebtAccountId, d.AuthorizationId.Value, d.GovernmentCustody.Date.Year),
                TotalAuthorizedAmount = d.AuthorizationId == null
                    ? 0
                    : repository.GetNowBalaceForAccount(d.DebtAccountId, d.AuthorizationId.Value, d.GovernmentCustody.Date.Year),
            });

        public static IEnumerable<CustodyReportGridRow> ToReportGrid(this IEnumerable<GovernmentCustody> governmentCustodies)
        {
            return governmentCustodies.Select(b => new CustodyReportGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                CustodyId = b.GovernmentCustodyId,
                ToAccountingManualName = b.CreditAccount?.Name,
                ToAccountingManualNumber = b.CreditAccount?.Number,
            });
        }

        public static IEnumerable<EntryDetailGridRow> ToEntryGrid(this GovernmentCustody governmentCustody, IAuthorizationTransferRepository repository)
        {
            var report = governmentCustody.GovernmentCustodyDetails
                .Select(d => new EntryDetailGridRow()
                {
                    DocumentNumber = d.GovernmentCustody?.Number.ToString(),
                    Notes = d.Note,
                    Debt = d.Value < 0 ? 0 : d.Value,
                    Credit = d.Value < 0 ? Math.Abs(d.Value) : 0,
                    AccountingManualName = d.DebtAccount?.Name,
                    EntryDetailId = d.GovernmentCustodyDetailId,
                    IsDeported = false,
                    CostCenterName = d.GovernmentCustody?.CostCenter?.Name,
                    InfoReport = new InfoReport()
                    {
                        AccountingManualId = d.DebtAccountId,
                        FatherAccountingLevelId = d.DebtAccount?.Parent?.AccountingLevelId ?? 0,
                        FatherName = d.DebtAccount?.Parent?.Name,
                        FatherNumber = d.DebtAccount?.Parent?.Number,
                        FatherType = d.DebtAccount?.Parent?.DebtOrCredit ?? 0,
                        GrandFatherAccountingLevelId =
                            d.DebtAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                        GrandFatherName = d.DebtAccount?.Parent?.Parent?.Name,
                        GrandFatherNumber = d.DebtAccount?.Parent?.Parent?.Number,
                        GrandFatherType = d.DebtAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = d.DebtAccount?.AccountingLevelId ?? 0,
                        SonName = d.DebtAccount?.Name,
                        SonNumber = d.DebtAccount?.Number,
                        Type = EntryType.Custody,
                    },
                    AuthorizationNumber = d.Authorization?.Number,
                    TotalAuthorizationsToDate = d.AuthorizationId == null
                    ? 0
                    : repository.GetSpentBalanceForAccount(d.DebtAccountId, d.AuthorizationId.Value, d.GovernmentCustody.Date.Year),
                    TotalAuthorizedAmount = d.AuthorizationId == null
                    ? 0
                    : repository.GetNowBalaceForAccount(d.DebtAccountId, d.AuthorizationId.Value, d.GovernmentCustody.Date.Year),
                }).ToList();

            var total = governmentCustody.GovernmentCustodyDetails.Sum(d => d.Value);

            report.Add(new EntryDetailGridRow()
            {
                Notes = governmentCustody.Statement,
                DocumentNumber = governmentCustody.Number.ToString(),
                AccountingManualName = governmentCustody.CustodyAccount?.Name,
                CostCenterName = governmentCustody.CostCenter?.Name,
                EntryDetailId = 0,
                IsDeported = false,
                Credit = total,
                Debt = 0,
                InfoReport = new InfoReport()
                {
                    AccountingManualId = governmentCustody.CustodyAccountId,
                    FatherAccountingLevelId = governmentCustody.CustodyAccount?.Parent?.AccountingLevelId ?? 0,
                    FatherName = governmentCustody.CustodyAccount?.Parent?.Name,
                    FatherNumber = governmentCustody.CustodyAccount?.Parent?.Number,
                    FatherType = governmentCustody.CustodyAccount?.Parent?.DebtOrCredit ?? 0,
                    GrandFatherAccountingLevelId =
                            governmentCustody.CustodyAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                    GrandFatherName = governmentCustody.CustodyAccount?.Parent?.Parent?.Name,
                    GrandFatherNumber = governmentCustody.CustodyAccount?.Parent?.Parent?.Number,
                    GrandFatherType = governmentCustody.CustodyAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                    SonAccountingLevelId = governmentCustody.CustodyAccount?.AccountingLevelId ?? 0,
                    SonName = governmentCustody.CustodyAccount?.Name,
                    SonNumber = governmentCustody.CustodyAccount?.Number,
                    Type = EntryType.Custody,
                }
            });

            if (governmentCustody.Type == CustodyType.Close)
                return report;

            report.Add(new EntryDetailGridRow()
            {
                Notes = governmentCustody.Statement,
                DocumentNumber = governmentCustody.Number.ToString(),
                AccountingManualName = governmentCustody.CustodyAccount?.Name,
                CostCenterName = governmentCustody.CostCenter?.Name,
                EntryDetailId = 0,
                IsDeported = false,
                Credit = 0,
                Debt = total,
                InfoReport = new InfoReport()
                {
                    AccountingManualId = governmentCustody.CustodyAccountId,
                    FatherAccountingLevelId = governmentCustody.CustodyAccount?.Parent?.AccountingLevelId ?? 0,
                    FatherName = governmentCustody.CustodyAccount?.Parent?.Name,
                    FatherNumber = governmentCustody.CustodyAccount?.Parent?.Number,
                    FatherType = governmentCustody.CustodyAccount?.Parent?.DebtOrCredit ?? 0,
                    GrandFatherAccountingLevelId =
                            governmentCustody.CustodyAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                    GrandFatherName = governmentCustody.CustodyAccount?.Parent?.Parent?.Name,
                    GrandFatherNumber = governmentCustody.CustodyAccount?.Parent?.Parent?.Number,
                    GrandFatherType = governmentCustody.CustodyAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                    SonAccountingLevelId = governmentCustody.CustodyAccount?.AccountingLevelId ?? 0,
                    SonName = governmentCustody.CustodyAccount?.Name,
                    SonNumber = governmentCustody.CustodyAccount?.Number,
                    Type = EntryType.Custody,
                }
            });

            report.Add(new EntryDetailGridRow()
            {
                Notes = governmentCustody.Statement,
                DocumentNumber = governmentCustody.Number.ToString(),
                AccountingManualName = governmentCustody.CreditAccount?.Name,
                CostCenterName = governmentCustody.CostCenter?.Name,
                EntryDetailId = 0,
                IsDeported = false,
                Credit = total,
                Debt = 0,
                InfoReport = new InfoReport()
                {
                    AccountingManualId = governmentCustody.CreditAccountId ?? 0,
                    FatherAccountingLevelId = governmentCustody.CreditAccount?.Parent?.AccountingLevelId ?? 0,
                    FatherName = governmentCustody.CreditAccount?.Parent?.Name,
                    FatherNumber = governmentCustody.CreditAccount?.Parent?.Number,
                    FatherType = governmentCustody.CreditAccount?.Parent?.DebtOrCredit ?? 0,
                    GrandFatherAccountingLevelId =
                            governmentCustody.CreditAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                    GrandFatherName = governmentCustody.CreditAccount?.Parent?.Parent?.Name,
                    GrandFatherNumber = governmentCustody.CreditAccount?.Parent?.Parent?.Number,
                    GrandFatherType = governmentCustody.CreditAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                    SonAccountingLevelId = governmentCustody.CreditAccount?.AccountingLevelId ?? 0,
                    SonName = governmentCustody.CreditAccount?.Name,
                    SonNumber = governmentCustody.CreditAccount?.Number,
                    Type = EntryType.Custody,
                }
            });

            return report;
        }
        public static IEnumerable<ArchiveGridRow> ToArchiveGrid(this IEnumerable<GovernmentCustody> custody)
           => custody.Select(b => new ArchiveGridRow()
           {
               DocID = b.GovernmentCustodyId,
               Date = b.Date.FormatToString(),
               CreditAccountingManualName = b.CreditAccount?.Name,
               // DebtAccountingManualName = b.DebtAccount?.Name,
                EntryNumber = b.Number.ToString().Ellipsis(),
               Note = b.Statement,
               DocType = DocumentsType.Custodies,
           });
    }
}