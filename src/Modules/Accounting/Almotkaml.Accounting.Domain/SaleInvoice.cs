using Almotkaml.Accounting.Domain.SaleInvoiceFactory;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
     public  class SaleInvoice : ICloseable
    {       
        internal SaleInvoice() { }
        public static INoteHolder New() => new SaleInvoiceBuilder();
        public SaleInvoiceModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new SaleInvoiceModifier(this);
        }

        public long saleinvoiceId { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; }
        public decimal Value { get; set; }
        public int Number { get; set; }
        public bool IsClosed { get; private set; }

        public int CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }

        public int CreditAccountId { get; internal set; }
        public AccountingManual CreditAccount { get; internal set; }

        public int DebtAccountId { get; internal set; }
        public AccountingManual DebtAccount { get; internal set; }

        public long? EntryId { get; private set; }
        public Entry Entry { get; internal set; }
        public decimal? Exchangee_Rate { get; set; }

        public void Close(int entryNumber)
        {
            Check.MoreThanZero(entryNumber, nameof(entryNumber));

            if (IsClosed)
                throw new Exception("Bill is already in closed ...");

            if (EntryId != null)
                throw new Exception("there is already an entry for this GovernmentBill");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Statement = Note,
                Type = EntryType.Saleinvoce,
                EntryDetails =
                {
                    new EntryDetail()
                    {
                        AccountingManual = CreditAccount,
                        AccountingManualId = CreditAccountId,
                        CostCenter = CostCenter,
                        CostCenterId = CostCenterId,
                        Credit = Value
                    },
                    new EntryDetail()
                    {
                        AccountingManual = DebtAccount,
                        AccountingManualId = DebtAccountId,
                        CostCenter = CostCenter,
                        CostCenterId = CostCenterId,
                        Debt = Value
                    },
                }
            };

  
            IsClosed = true;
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



    }
}
