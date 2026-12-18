using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class BillBondExtensions
    {
        public static IEnumerable<ClosedBillGridRow> ToClosedBillGrid(this IEnumerable<BillBond> billBonds)
            => billBonds.Select(b => new ClosedBillGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.BillBondId,
                ToAccountingManualName = b.ToAccountingManual?.GetNumberWithName(),
                Type = PaymentMethod.Bond,
                IsDeported = b.Entry.IsDeported,
                Statement = b.Statement,
                TotalValue = b.BillBondDetails.Sum(d => d.Net()),
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver
            });
        public static IEnumerable<BillBondGridRow> ToGrid(this IEnumerable<BillBond> billBonds)
            => billBonds.Select(b => new BillBondGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.BillBondId,
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver,
                ToAccountingManualName = b.ToAccountingManual?.GetNumberWithName(),
                Statement = b.Statement,
                TotalValue = b.BillBondDetails.Sum(d => d.Net()),
            });
        public static IEnumerable<BillReportGridRow> ToReportGrid(this IEnumerable<BillBond> billBonds)
        {
            return billBonds.Select(b => new BillReportGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.BillBondId,
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver,
                ToAccountingManualName = b.ToAccountingManual?.Name,
                ToAccountingManualNumber = b.ToAccountingManual?.Number,
            });
        }

        public static IEnumerable<BillDetailsGridRow> ToGrid(this IEnumerable<BillBondDetail> details)
            => details.Select(d => new BillDetailsGridRow()
            {
                AuthorizationNumber = d.AuthorizationNumber,
                CostCenterName = d.CostCenter?.Name,
                DocumentNumber = d.DocumentNumber,
                ExchangeRate = d.ExchangeRate,
                FromAccountingManualName = d.FromAccountingManual?.Name,
                FromAccountingManualNumber = d.FromAccountingManual?.Number,
                Notes = d.Notes,
                Value = d.Value,
                BillDetailId = d.BillBondDetailId,
                Deduction = d.Deduction
            });
    }
}