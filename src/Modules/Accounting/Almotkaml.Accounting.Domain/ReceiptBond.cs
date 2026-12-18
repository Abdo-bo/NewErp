using Almotkaml.Accounting.Domain.ReceiptBondFactory;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Almotkaml.Accounting.Domain
{
    public class ReceiptBond : IAccountable, ICloseable, IReconcilable
    {
        internal ReceiptBond()
        {

        }
        public static IBondNumberHolder New() => new ReceiptBondBuilder();

        public ReceiptBondModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new ReceiptBondModifier(this);
        }
        public long ReceiptBondId { get; internal set; }
        public string Receiver { get; internal set; }
        public long Number { get; internal set; }
        public string Statement { get; internal set; }
        public DateTime Date { get; internal set; }
        public AccountingManual FromAccountingManual { get; internal set; }
        public int FromAccountingManualId { get; internal set; }
        public string BondNumber { get; internal set; }
        public ICollection<ReceiptBondDetail> ReceiptBondDetails { get; } = new HashSet<ReceiptBondDetail>();
        public bool IsClosed { get; internal set; }
        decimal IReconcilable.VirtualValue => ((IReconcilable) this).Value * -1;
        public bool IsReconciled { get; internal set; }
        //add by ali alherbade
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        public long? EntryId { get; internal set; }
        public Entry Entry { get; internal set; }
        internal string EntryStatement => Statement + " - " + Receiver;
        decimal IReconcilable.Value => ReceiptBondDetails.Sum(d => d.Net());
        long IReconcilable.Id => ReceiptBondId;
        BondType IReconcilable.Type => BondType.ReceiptBond;

        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;
        public void UpdateBondNumber(string bondNumber)
        {
            throw new Exception($"updating bondNumber of type {nameof(ReceiptBond)} is not allowed");
        }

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

            if (!ReceiptBondDetails.Any())
                throw new Exception("ReceiptBondDetails not loaded");

            if (EntryId != null)
                throw new Exception("there is already an entry for this Receiptbond");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Type = EntryType.ReceiptBond,
                Statement = EntryStatement,
                EntryDetails = ReceiptBondDetails.Select(d => new EntryDetail()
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
            var costCeter = ReceiptBondDetails.FirstOrDefault()?.CostCenter;
            var totalDebt = ReceiptBondDetails.Sum(d => d.Net());
            var totalValue = ReceiptBondDetails.Sum(d => d.Value);

            return new AccountStatement()
            {
                Number = Number,
                Date = Date,
                AccountingManualName = FromAccountingManual?.Name,
                AccountingManualNumber = FromAccountingManual?.Number,
                BondNumber = BondNumber,
                Description = EntryStatement,
                TotalDebt = totalDebt,
                Value = totalValue,
                DocumentNumber = Number.ToString(),
                Notes = "",
                AuthorizationNumber = string.Join(", ", ReceiptBondDetails.Select(d => d.AuthorizationNumber)),
                CostCenterName = ReceiptBondDetails.Any(d => d.CostCenter != costCeter) ? null : costCeter?.Name,
                ExchangeRate = totalDebt / totalValue,
            };
        }
    }
}
