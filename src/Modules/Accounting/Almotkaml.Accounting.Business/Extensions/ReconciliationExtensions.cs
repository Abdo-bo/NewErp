using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class ReconciliationExtensions
    {
        public static IList<BankReconciliationReportGridRow> ToReportGrid(this IEnumerable<IReconcilable> reconcilables)
            => reconcilables.Select(d => new BankReconciliationReportGridRow()
            {
                Value = d.Value,
                BondNumber = d.BondNumber?.ToString(),
                Date = d.Date.FormatToString(),
                Receiver = d.Receiver,
                Statement = d.Statement,
            }).AsIList();

        public static IList<BankReconciliationReportGridRow> ToReportGrid(this IEnumerable<ReconciliationBankComparisonGridRow> comparisonGridRows)
            => comparisonGridRows.Select(d => new BankReconciliationReportGridRow()
            {
                Value = d.Value,
                BondNumber = d.BondNumber?.ToString(),
            }).AsIList();

        public static void AddRange<T>(this IList<T> items, IEnumerable<T> itemsToAdd)
        {
            foreach (var item in itemsToAdd)
                items.Add(item);
        }

        public static ReconciliationBankComparisonGridRow ToBankComparisonRow(this BankReconciliationDetailGridRow detail)
            => new ReconciliationBankComparisonGridRow()
            {
                Value = detail.Value,
                BondNumber = detail.BondNumber?.ToString(),
                BankReconciliationDetailId = detail.BankReconciliationDetailId,
                IsSelected = false,
            };

        public static IList<ReconciliationSystemComparisonGridRow> ToGrid(this IEnumerable<IReconcilable> reconcilables)
            => reconcilables.Select(r => new ReconciliationSystemComparisonGridRow()
            {
                Value = r.VirtualValue,
                BondNumber = r.BondNumber,
                IsSelected = false,
                Id = r.Id,
                Type = r.Type
            })
            .AsIList();

        public static IEnumerable<BankReconciliationGridRow> ToGrid(
            this IEnumerable<BankReconciliation> bankReconciliations)
            => bankReconciliations.Select(b => new BankReconciliationGridRow()
            {
                BankAccountName = b.BankAccount?.Name,
                BankReconciliationId = b.BankReconciliationId,
                DateFrom = b.DateFrom.FormatToString(),
                DateTo = b.DateTo.FormatToString()
            });

        public static IList<BankReconciliationDetailGridRow> ToGrid(
            this IEnumerable<BankReconciliationDetail> details)
            => details.Select(b => new BankReconciliationDetailGridRow()
            {
                BondNumber = b.BondNumber,
                Value = b.Value,
                BankReconciliationDetailId = b.BankReconciliationDetailId,
                IsCanceled = b.IsCanceled
            }).AsIList();

        public static ReconciliationGridRow ToReconciliationGridRow(this BillBond billBonds)
            => new ReconciliationGridRow()
            {
                Date = billBonds.Date.FormatToString(),
                BondNumber = billBonds.BondNumber.ToString(),
                BillBondId = billBonds.BillBondId,
                Type = Phrases.BillBond,
                Credit = billBonds.BillBondDetails.Sum(d => d.Net()),
                IsReconciled = billBonds.IsReconciled,
                Receiver = billBonds.Receiver,
                Statement = billBonds.Statement,
            };
        public static ReconciliationGridRow ToReconciliationGridRow(this ReceiptBond receiptBond)
            => new ReconciliationGridRow()
            {
                Date = receiptBond.Date.FormatToString(),
                BondNumber = receiptBond.BondNumber,
                ReceiptBondId = receiptBond.ReceiptBondId,
                Type = Phrases.ReceiptBond,
                Debt = receiptBond.ReceiptBondDetails.Sum(d => d.Net()),
                IsReconciled = receiptBond.IsReconciled,
                Receiver = receiptBond.Receiver,
                Statement = receiptBond.Statement,
            };
        public static ReconciliationGridRow ToReconciliationGridRow(this GovernmentBill governmentBill)
            => new ReconciliationGridRow()
            {
                Date = governmentBill.Date.FormatToString(),
                BondNumber = governmentBill.BondNumber.ToString(),
                GovernmentBillCreditId = governmentBill.GovernmentBillId,
                Type = Phrases.GovernmentBill,
                Credit = governmentBill.Value,
                IsReconciled = governmentBill.IsReconciled,
                Receiver = governmentBill.Receiver,
                Statement = governmentBill.Statement,
            };
        public static ReconciliationGridRow ToReconciliationGridRow(this GovernmentCustody governmentCustody)
            => new ReconciliationGridRow()
            {
                Date = governmentCustody.Date.FormatToString(),
                BondNumber = governmentCustody.BondNumber.ToString(),
                GovernmentCustodyId = governmentCustody.GovernmentCustodyId,
                Type = Phrases.GovernmentBill,
                Credit = governmentCustody.GovernmentCustodyDetails.Sum(d => d.Value),
                IsReconciled = governmentCustody.IsReconciled,
                Receiver = governmentCustody.Receiver,
                Statement = governmentCustody.Statement,
            };
        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<BillBond> billBonds)
            => billBonds.Select(b => new ReconciliationGridRow()
            {
                Date = b.Date.FormatToString(),
                BondNumber = b.BondNumber.ToString(),
                BillBondId = b.BillBondId,
                Type = Phrases.BillBond,
                Credit = b.BillBondDetails.Sum(d => d.Net()),
                IsReconciled = b.IsReconciled,
                Receiver = b.Receiver,
                Statement = b.Statement,
            }).ToList();
        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<ReceiptBond> receiptBonds)
            => receiptBonds.Select(b => new ReconciliationGridRow()
            {
                Date = b.Date.FormatToString(),
                BondNumber = b.BondNumber,
                ReceiptBondId = b.ReceiptBondId,
                Type = Phrases.ReceiptBond,
                Debt = b.ReceiptBondDetails.Sum(d => d.Net()),
                IsReconciled = b.IsReconciled,
                Receiver = b.Receiver,
                Statement = b.Statement,
            }).ToList();

        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<BillCashDetail> billCashDetails)
            => billCashDetails.Select(d => new ReconciliationGridRow()
            {
                Date = d.BillCash?.Date.FormatToString(),
                IsReconciled = d.IsReconciled,
                Debt = d.Net(),
                Type = Phrases.BillCashDetail,
                BillCashDetailId = d.BillCashDetailId,
                Receiver = d.BillCash?.Receiver,
                Statement = d.BillCash?.Statement,
                BondNumber = d.BondNumber
            }).ToList();
        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<ReceiptCashDetail> receiptCashDetails)
            => receiptCashDetails.Select(d => new ReconciliationGridRow()
            {
                Date = d.ReceiptCash?.Date.FormatToString(),
                IsReconciled = d.IsReconciled,
                Credit = d.Net(),
                Type = Phrases.ReceiptCashDetail,
                ReceiptCashDetailId = d.ReceiptCashDetailId,
                Receiver = d.ReceiptCash?.Receiver,
                Statement = d.ReceiptCash?.Statement,
                BondNumber = d.BondNumber
            }).ToList();


        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<BillBondDetail> billBondDetails)
          => billBondDetails.Select(d => new ReconciliationGridRow()
          {
              Date = d.BillBond?.Date.FormatToString(),
              IsReconciled = d.IsReconciled,
              Debt = d.Net(),
              Type = Phrases.BillBondDetail,
              BillBondDetailId = d.BillBondDetailId,
              Receiver = d.BillBond?.Receiver,
              Statement = d.BillBond?.Statement,
              BondNumber = d.BondNumber
          }).ToList();

        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<ReceiptBondDetail> receiptBondDetails)
            => receiptBondDetails.Select(d => new ReconciliationGridRow()
            {
                Date = d.ReceiptBond?.Date.FormatToString(),
                IsReconciled = d.IsReconciled,
                Credit = d.Net(),
                Type = Phrases.ReceiptBondDetail,
                ReceiptBondDetailId = d.ReceiptBondDetailId,
                Receiver = d.ReceiptBond?.Receiver,
                Statement = d.ReceiptBond?.Statement,
                BondNumber = d.BondNumber
            }).ToList();
        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(b => new ReconciliationGridRow()
            {
                Date = b.Date.FormatToString(),
                BondNumber = b.BondNumber.ToString(),
                GovernmentBillCreditId = b.GovernmentBillId,
                Type = Phrases.GovernmentBill,
                Credit = b.TotalValue,
                IsReconciled = b.IsReconciled,
                Receiver = b.Receiver,
                Statement = b.Statement,
            }).ToList();
        public static IList<ReconciliationGridRow> ToDebtReconciliationGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(b => new ReconciliationGridRow()
            {
                Date = b.Date.FormatToString(),
                BondNumber = b.DebtBondNumber,
                GovernmentBillDebtId = b.GovernmentBillId,
                Type = Phrases.GovernmentBill,
                Debt = b.TotalValue,
                IsReconciled = b.DebtAccountIsReconciled,
                Receiver = b.Receiver,
                Statement = b.Statement,
            }).ToList();
        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<GovernmentCustody> governmentCustodies)
            => governmentCustodies.Select(b => new ReconciliationGridRow()
            {
                Date = b.Date.FormatToString(),
                BondNumber = b.BondNumber?.ToString(),
                GovernmentCustodyId = b.GovernmentCustodyId,
                Type = Phrases.GovernmentBill,
                Credit = b.GovernmentCustodyDetails.Sum(d => d.Value),
                IsReconciled = b.IsReconciled,
                Receiver = b.Receiver,
                Statement = b.Statement,
            }).ToList();
        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<GovernmentCustodyDetail> governmentCustodyDetails)
            => governmentCustodyDetails.Select(d => new ReconciliationGridRow()
            {
                Date = d.GovernmentCustody?.Date.FormatToString(),
                BondNumber = d.BondNumber,
                GovernmentCustodyDetailId = d.GovernmentCustodyDetailId,
                Type = Phrases.GovernmentBill,
                Debt = d.Value,
                IsReconciled = d.IsReconciled,
                Receiver = d.GovernmentCustody?.Receiver,
                Statement = d.GovernmentCustody?.Statement,
            }).ToList();
        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<PastSuspendedBond> pastSuspendedBonds)
            => pastSuspendedBonds.Select(p => new ReconciliationGridRow()
            {
                Date = p.Date.FormatToString(),
                BondNumber = p.BondNumber,
                PastSuspendedBondId = p.PastSuspendedBondId,
                Type = Phrases.PastSuspendedBond,
                Credit = p.Value > 0 ? p.Value : 0,
                Debt = p.Value > 0 ? 0 : p.Value,
                IsReconciled = p.IsReconciled,
                Receiver=p.Note,
                Statement = p.Note,
            }).ToList();

        public static IList<ReconciliationGridRow> ToReconciliationGrid(this IEnumerable<EntryDetail> governmentCustodyDetails)
            => governmentCustodyDetails.Select(d => new ReconciliationGridRow()
            {
                Date = d.Entry?.Date.FormatToString(),
                BondNumber = d.BondNumber.ToString(),
                GovernmentCustodyDetailId = d.EntryDetailId,
                Type = Phrases.GovernmentBill,
                Debt = d.Debt,
                Credit= d.Credit,
                //IsReconciled = d.IsReconciled,
                Receiver = d.Entry?.Statement,
                Statement = d.Entry?.Statement,
            }).ToList();
        public static IList<DepositsAndExpensesWithoutNotice> ToGrid(this IEnumerable<ExpensesWithoutNotice> expensesWithoutNotice)
           => expensesWithoutNotice.Select(p => new DepositsAndExpensesWithoutNotice()
           {
              Deposits=p.Deposits,
              Expenses=p.Expenses,
              ExpensesWithoutNoticeId=p.ExpensesWithoutNoticeId,
              AccountingManualName=p.BankAccount?.GetNumberWithName(),
              Month=p.MonthDate.FormatToString(),
           }).ToList();
    }
}