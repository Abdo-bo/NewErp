using Almotkaml.Accounting.Domain.CustodyFactory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class Custody : IAccountable, ICloseable
    {
        internal Custody() { }
        public static IStatementHolder New() => new CustodyBuilder();
        public CustodyModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new CustodyModifier(this);
        }

        public long CustodyId { get; private set; }
        public long Number { get; internal set; }
        public string Statement { get; internal set; }
        public DateTime Date { get; internal set; }
        public AccountingManual ToAccountingManual { get; internal set; }
        public int ToAccountingManualId { get; internal set; }
        public AccountingManual RelatedToAccount { get; internal set; }
        public int? RelatedToAccountId { get; internal set; }
        public bool IsClosed { get; internal set; }
        public long? EntryId { get; internal set; }
        public Entry Entry { get; internal set; }
        public ICollection<CustodyDetail> CustodyDetails { get; } = new HashSet<CustodyDetail>();
        internal string EntryStatement => Statement;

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
                throw new Exception("Custody is already in closed ...");

            if (!CustodyDetails.Any())
                throw new Exception("CustodyDetails not loaded");

            if (EntryId != null)
                throw new Exception("there is already an entry for this Custody");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Type = EntryType.Custody,
                Statement = EntryStatement,
                EntryDetails = CustodyDetails.Select(d => new EntryDetail()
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
            var costCeter = CustodyDetails.FirstOrDefault()?.CostCenter;
            var totalCredit = CustodyDetails.Sum(d => d.Net());
            var totalValue = CustodyDetails.Sum(d => d.Value);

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
                CostCenterName = CustodyDetails.Any(d => d.CostCenter != costCeter) ? null : costCeter?.Name,
                ExchangeRate = totalCredit / totalValue,
                RelatedAccountName = RelatedToAccount?.Name,
                RelatedAccountNumber = RelatedToAccount?.Number
            };
        }
    }
}
