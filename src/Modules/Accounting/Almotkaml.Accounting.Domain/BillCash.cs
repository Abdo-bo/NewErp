using Almotkaml.Accounting.Domain.BillCashFactory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class BillCash : IAccountable, ICloseable
    {
        internal BillCash()
        {

        }

        public static IReceiverHolder New() => new BillCashBuilder();

        public BillCashModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new BillCashModifier(this);
        }

        public long BillCashId { get; internal set; }
        public string Receiver { get; internal set; }
        public long Number { get; internal set; }
        public string Statement { get; internal set; }
        public DateTime Date { get; internal set; }
        public AccountingManual ToAccountingManual { get; internal set; }
        public int ToAccountingManualId { get; internal set; }
        public ICollection<BillCashDetail> BillCashDetails { get; } = new HashSet<BillCashDetail>();
        public bool IsClosed { get; internal set; }
        public long? EntryId { get; internal set; }
        public Entry Entry { get; set; }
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
                throw new Exception("Bill is already in closed ...");

            if (!BillCashDetails.Any())
                throw new Exception("BillCashDetails not loaded");

            if (EntryId != null)
                throw new Exception("there is already an entry for this billCash");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Type = EntryType.BillCash,
                Statement = EntryStatement,
                EntryDetails = BillCashDetails.Select(d => new EntryDetail()
                {
                    AccountingManual = d.FromAccountingManual,
                    AccountingManualId = d.FromAccountingManualId,
                    CostCenter = d.CostCenter,
                    CostCenterId = d.CostCenterId,
                    Notes = d.Notes,
                    Debt = d.Net(),
                    DocumentNumber = d.DocumentNumber,
                }).ToList()
            };

            var costCeterId = Entry.EntryDetails.FirstOrDefault()?.CostCenterId;
            var costCeter = Entry.EntryDetails.FirstOrDefault()?.CostCenter;

            Entry.EntryDetails.Add(new EntryDetail()
            {
                AccountingManual = ToAccountingManual,
                AccountingManualId = ToAccountingManualId,
                Credit = Entry.EntryDetails.Sum(d => d.Debt),
                CostCenterId = Entry.EntryDetails.Any(d => d.CostCenterId != costCeterId) ? null : costCeterId,
                CostCenter = Entry.EntryDetails.Any(d => d.CostCenterId != costCeterId) ? null : costCeter,
                DocumentNumber = Number.ToString(),
                Notes = ""
            });

            IsClosed = true;
        }

        public AccountStatement GetStatement()
        {
            var costCeter = BillCashDetails.FirstOrDefault()?.CostCenter;
            var totalCredit = BillCashDetails.Sum(d => d.Net());
            var totalValue = BillCashDetails.Sum(d => d.Value);

            return new AccountStatement()
            {
                Number = Number,
                Date = Date,
                AccountingManualName = ToAccountingManual?.Name,
                AccountingManualNumber = ToAccountingManual?.Number,
                Description = EntryStatement,
                TotalCredit = totalCredit,
                Value = totalValue,
                DocumentNumber = Number.ToString(),
                Notes = "",
                AuthorizationNumber = string.Join(", ", BillCashDetails.Select(d => d.AuthorizationNumber)),
                CostCenterName = BillCashDetails.Any(d => d.CostCenter != costCeter) ? null : costCeter?.Name,
                ExchangeRate = totalCredit / totalValue,
            };
        }
    }
}