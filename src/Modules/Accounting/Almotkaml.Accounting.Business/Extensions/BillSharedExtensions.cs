using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class SharedExtensions
    {
        public static IList<BillHistoryGridRow> ToGrid(this IEnumerable<BillDto> billDtos)
            => billDtos.Select(b => new BillHistoryGridRow()
            {
                Number = b.Number,
                BillId = b.BillId,
                Date = b.Date.FormatToString(),
                BondNumber = b.BondNumber,
                Receiver = b.Receiver,
                BillType = b.Type.ToString()
            }).ToList();

        public static IList<ReceiptHistoryGridRow> ToGrid(this IEnumerable<ReceiptDto> receiptDtos)
            => receiptDtos.Select(b => new ReceiptHistoryGridRow()
            {
                Number = b.Number,
                ReceiptId = b.ReceiptId,
                Date = b.Date.FormatToString(),
                BondNumber = b.BondNumber,
                Receiver = b.Receiver,
                ReceiptType = b.Type.ToString()
            }).ToList();
    }
}