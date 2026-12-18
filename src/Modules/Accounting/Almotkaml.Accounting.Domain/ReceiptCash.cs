using Almotkaml.Accounting.Domain.ReceiptCashFactory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class ReceiptCash : ICloseable
    {
        internal ReceiptCash()
        {

        }
        public static IReceiverHolder New() => new ReceiptCashBuilder();

        public ReceiptCashModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new ReceiptCashModifier(this);
        }
        public long ReceiptCashId { get; internal set; }
        public string Receiver { get; internal set; }
        public long Number { get; internal set; }
        public string Statement { get; internal set; }
        public DateTime Date { get; internal set; }
        public AccountingManual FromAccountingManual { get; internal set; }
        public int FromAccountingManualId { get; internal set; }
        public ICollection<ReceiptCashDetail> ReceiptCashDetails { get; } = new HashSet<ReceiptCashDetail>();
        public bool IsClosed { get; internal set; }
        public long? EntryId { get; internal set; }
        public Entry Entry { get; internal set; }
        internal string EntryStatement => Statement + " - " + Receiver;

        public void Reopen(out long? entryToRemove)
        {
            entryToRemove = null;

            if (!IsClosed)
                return;

            IsClosed = false;

            if (EntryId == null)
                throw new Exception("Entry is not existed !");

            entryToRemove = EntryId;
        }

        public void Close(int entryNumber)
        {
            Check.MoreThanZero(entryNumber, nameof(entryNumber));

            if (IsClosed)
                throw new Exception("Receipt is already in closed ...");

            if (!ReceiptCashDetails.Any())
                throw new Exception("ReceiptCashDetails not loaded");

            if (EntryId != null)
                throw new Exception("there is already an entry for this ReceiptCash");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Type = EntryType.ReceiptCash,
                Statement = EntryStatement,
                EntryDetails = ReceiptCashDetails.Select(d => new EntryDetail()
                {
                    AccountingManual = d.ToAccountingManual,
                    AccountingManualId = d.ToAccountingManualId,
                    CostCenter = d.CostCenter,
                    CostCenterId = d.CostCenterId,
                    Notes = d.Notes,
                    Credit = d.Net(),
                    DocumentNumber = d.DocumentNumber,
                }).ToList()
            };

            var costCeterId = Entry.EntryDetails.FirstOrDefault()?.CostCenterId;
            var costCeter = Entry.EntryDetails.FirstOrDefault()?.CostCenter;

            Entry.EntryDetails.Add(new EntryDetail()
            {
                AccountingManual = FromAccountingManual,
                AccountingManualId = FromAccountingManualId,
                Debt = Entry.EntryDetails.Sum(d => d.Credit),
                CostCenterId = Entry.EntryDetails.Any(d => d.CostCenterId != costCeterId) ? null : costCeterId,
                CostCenter = Entry.EntryDetails.Any(d => d.CostCenterId != costCeterId) ? null : costCeter,
                DocumentNumber = Number.ToString(),
                Notes = ""
            });

            IsClosed = true;
        }


        public AccountStatement GetStatement()
        {
            var costCeter = ReceiptCashDetails.FirstOrDefault()?.CostCenter;
            var totalDebt = ReceiptCashDetails.Sum(d => d.Net());
            var totalValue = ReceiptCashDetails.Sum(d => d.Value);

            return new AccountStatement()
            {
                Number = Number,
                Date = Date,
                AccountingManualName = FromAccountingManual?.Name,
                AccountingManualNumber = FromAccountingManual?.Number,
                Description = EntryStatement,
                TotalDebt = totalDebt,
                Value = totalValue,
                DocumentNumber = Number.ToString(),
                Notes = "",
                AuthorizationNumber = string.Join(", ", ReceiptCashDetails.Select(d => d.AuthorizationNumber)),
                CostCenterName = ReceiptCashDetails.Any(d => d.CostCenter != costCeter) ? null : costCeter?.Name,
                ExchangeRate = totalDebt / totalValue,
            };
        }
    }
}
