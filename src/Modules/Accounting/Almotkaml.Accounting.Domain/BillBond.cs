using Almotkaml.Accounting.Domain.BillBondFactory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class BillBond : IAccountable, ICloseable, IReconcilable
    {
        internal BillBond() { }
        public static IBondNumberHolder New() => new BillBondBuilder();
        public BillBondModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new BillBondModifier(this);
        }

        public long BillBondId { get; internal set; }
        public string Receiver { get; internal set; }
        public long Number { get; internal set; }
        public string BillNumberAsString { get; set; } //رقم اذن الصرف مثال 8-1 الشهر وترقيم تلقائي

        public string Statement { get; internal set; }
        public DateTime Date { get; internal set; }
        public AccountingManual ToAccountingManual { get; internal set; }
        public int ToAccountingManualId { get; internal set; }
        public long BondNumber { get; internal set; }

        public bool IsClosed { get; internal set; }
        public long? EntryId { get; internal set; }
        public Entry Entry { get; internal set; }
        /// <summary>
        /// add by ali alherbade 3-7-2019
        /// </summary>
        /// 
        public bool AdminApproval { get; set; }         // اعتماد الادارة
        public bool ReferencesApproval { get; set; }    // اعتماد المراجع
        public bool TreasuryApproval { get; set; }      // اعتماد الخزينة
        //add by ali alherbade
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        ///

        public ICollection<BillBondDetail> BillBondDetails { get; } = new HashSet<BillBondDetail>();
       // public decimal Value { get;}
        decimal IReconcilable.VirtualValue => ((IReconcilable) this).Value;
        public bool IsReconciled { get; internal set; }
        decimal IReconcilable.Value => BillBondDetails.Sum(d => d.Net());
        string IReconcilable.BondNumber => BondNumber.ToString();
        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;

        public void UpdateBondNumber(string bondNumber)
        {
            throw new Exception($"updating bondNumber of type {nameof(BillBond)} is not allowed");
        }

        internal string EntryStatement => Statement + " - " + Receiver;
        long IReconcilable.Id => BillBondId;
        BondType IReconcilable.Type => BondType.BillBond;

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

            if (!BillBondDetails.Any())
                throw new Exception("BillBondDetails not loaded");

            if (EntryId != null)
                throw new Exception("there is already an entry for this billbond");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Type = EntryType.BillBond,
                Statement = EntryStatement,
                EntryDetails = BillBondDetails.Select(d => new EntryDetail()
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
            var costCeter = BillBondDetails.FirstOrDefault()?.CostCenter;
            var totalCredit = BillBondDetails.Sum(d => d.Net());
            var totalValue = BillBondDetails.Sum(d => d.Value);

            return new AccountStatement()
            {
                Number = Number,
                Date = Date,
                AccountingManualName = ToAccountingManual?.Name,
                AccountingManualNumber = ToAccountingManual?.Number,
                BondNumber = BondNumber.ToString(),
                Description = EntryStatement,
                TotalCredit = totalCredit,
                Value = totalValue,
                DocumentNumber = Number.ToString(),
                Notes = "",
                AuthorizationNumber = string.Join(", ", BillBondDetails.Select(d => d.AuthorizationNumber)),
                CostCenterName = BillBondDetails.Any(d => d.CostCenter != costCeter) ? null : costCeter?.Name,
                ExchangeRate = totalCredit / totalValue,
            };
        }
    }
}
