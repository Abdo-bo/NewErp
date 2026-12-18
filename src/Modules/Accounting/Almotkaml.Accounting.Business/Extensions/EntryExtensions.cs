using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class EntryExtensions
    {
        public static IEnumerable<EntryReportGridRow> ToReportGrid(this IEnumerable<Entry> entries)
            => entries.Select(e => new EntryReportGridRow()
            {
                Statement = e.Statement,
                Number = e.Number,
                Date = e.Date.FormatToString(),
                EntryId = e.EntryId,
                Type = typeof(EntryType).DisplayFieldName(e.Type.ToString()),
                Credit = e.EntryDetails.Sum(d => d.Credit),
                Debt = e.EntryDetails.Sum(d => d.Debt),
                DetailGrid = e.EntryDetails.Select(d => new EntryDetailGridRow()
                {
                    DocumentNumber = d.DocumentNumber,
                    Notes = d.Notes,
                    EntryDetailId = d.EntryDetailId,
                    CostCenterName = d.GetCostCenterName(),
                    AccountingManualName = d.AccountingManual?.GetNumberWithName(),
                    Credit = d.Credit,
                    Debt = d.Debt,
                    IsDeported = e.IsDeported,

                    InfoReport = new InfoReport()
                    {
                        AccountingManualId = d.AccountingManualId,
                        FatherAccountingLevelId = d.AccountingManual?.Parent?.AccountingLevelId ?? 0,
                        FatherName = d.AccountingManual?.Parent?.Name,
                        FatherNumber = d.AccountingManual?.Parent?.Number,
                        FatherType = d.AccountingManual?.Parent?.DebtOrCredit ?? 0,
                        GrandFatherAccountingLevelId = d.AccountingManual?.Parent?.Parent?.AccountingLevelId ?? 0,
                        GrandFatherName = d.AccountingManual?.Parent?.Parent?.Name,
                        GrandFatherNumber = d.AccountingManual?.Parent?.Parent?.Number,
                        GrandFatherType = d.AccountingManual?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = d.AccountingManual?.AccountingLevelId ?? 0,
                        SonName = d.AccountingManual?.Name,
                        SonNumber = d.AccountingManual?.Number,
                        Type = d.Entry?.Type ?? 0,
                    }

                }),
            }).ToList();
        public static IList<EntryGridRow> ToGrid(this IEnumerable<Entry> entries)
            => entries.Select(e => new EntryGridRow()
            {
                Date = e.Date.FormatToString(),
                Number = e.Number,
                EntryId = e.EntryId,
                BondNumber= e.EntryDetails?.FirstOrDefault(d => d.BondNumber>0)?.BondNumber,
                Credit = e.EntryDetails.Sum(d => d.Credit),
                Debt = e.EntryDetails.Sum(d => d.Debt),
                Statement = e.Statement
            }).ToList();

        public static IEnumerable<EntryDetailGridRow> ToGrid(this IEnumerable<EntryDetail> details)
            => details.Select(d => new EntryDetailGridRow()
            {
                DocumentNumber = d.DocumentNumber,
                Notes = d.Notes,
                EntryDetailId = d.EntryDetailId,
                CostCenterName = d.GetCostCenterName(),
                AccountingManualName = d.AccountingManual?.GetNumberWithName(),
                Credit = d.Credit,
                Debt = d.Debt,
                InfoReport = new InfoReport()
                {
                    AccountingManualId = d.AccountingManualId,
                    FatherAccountingLevelId = d.AccountingManual?.Parent?.AccountingLevelId ?? 0,
                    FatherName = d.AccountingManual?.Parent?.Name,
                    FatherNumber = d.AccountingManual?.Parent?.Number,
                    FatherType = d.AccountingManual?.Parent?.DebtOrCredit ?? 0,
                    GrandFatherAccountingLevelId = d.AccountingManual?.Parent?.Parent?.AccountingLevelId ?? 0,
                    GrandFatherName = d.AccountingManual?.Parent?.Parent?.Name,
                    GrandFatherNumber = d.AccountingManual?.Parent?.Parent?.Number,
                    GrandFatherType = d.AccountingManual?.Parent?.Parent?.DebtOrCredit ?? 0,
                    SonAccountingLevelId = d.AccountingManual?.AccountingLevelId ?? 0,
                    SonName = d.AccountingManual?.Name,
                    SonNumber = d.AccountingManual?.Number,
                    Type = d.Entry?.Type ?? 0,
                },
                IsDeported = d.Entry?.IsDeported ?? false
            });

        public static IList<ManualEntryDetailGridRow> ToGrid(this IEnumerable<EntryDetail> details, IList<AccountingManualGridRow> accountingManualGrid, bool singlaAnalyticalLevel)
            => details.Select(d => new ManualEntryDetailGridRow()
            {
                DocumentNumber = d.DocumentNumber,
                Notes = d.Notes,
                EntryDetailId = d.EntryDetailId,
                Credit = d.Credit,
                Debt = d.Debt,
                BondNumber=d.BondNumber,
                AccountingManualParent = d.AccountingManual?.ParentId ?? 0,
                BondBeginSequence = d.AccountingManual.AsBank().BondBeginSequence,
                BondEndSequence = d.AccountingManual.AsBank().BondEndSequence,
                InfoReport = new InfoReport()
                {
                    AccountingManualId = d.AccountingManualId,
                    FatherAccountingLevelId = d.AccountingManual?.Parent?.AccountingLevelId ?? 0,
                    FatherId= d.AccountingManual?.Parent?.AccountingManualId ?? 0,
                    FatherName = d.AccountingManual?.Parent?.Name,
                    FatherNumber = d.AccountingManual?.Parent?.Number,
                    FatherType = d.AccountingManual?.Parent?.DebtOrCredit ?? 0,
                    GrandFatherAccountingLevelId = d.AccountingManual?.Parent?.Parent?.AccountingLevelId ?? 0,
                    GrandFatherName = d.AccountingManual?.Parent?.Parent?.Name,
                    GrandFatherNumber = d.AccountingManual?.Parent?.Parent?.Number,
                    GrandFatherType = d.AccountingManual?.Parent?.Parent?.DebtOrCredit ?? 0,
                    SonAccountingLevelId = d.AccountingManual?.AccountingLevelId ?? 0,
                    SonName = d.AccountingManual?.Name,
                    SonNumber = d.AccountingManual?.Number,
                    Type = d.Entry?.Type ?? 0,

                },
                CostCenterId = d.CostCenterId ?? 0,
                ManualForm =
                {
                    Grid = accountingManualGrid,
                    AccountingManualId = d.AccountingManualId,
                    SingleAnalyticalLevel = singlaAnalyticalLevel,
                }
            }).ToList();

        public static IEnumerable<ArchiveGridRow> ToArchiveGrid(this IEnumerable<Entry> entrys)
            => entrys.Select(b => new ArchiveGridRow()
            {
                DocID = b.EntryId,
                Date = b.Date.FormatToString(),
               // CreditAccountingManualName = b.Credit>0 ? b.AccountingManual?.GetNumberWithName() : null,
               // DebtAccountingManualName = b.Debt > 0 ? b.AccountingManual?.GetNumberWithName(): null,
                EntryNumber = b.Number.ToString().Ellipsis(),
                Note = b.Statement,
                DocType =DocumentsType.Entries,
            });
    }
}