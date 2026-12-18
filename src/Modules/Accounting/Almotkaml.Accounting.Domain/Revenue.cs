using System;
using Almotkaml.Accounting.Domain.PastSuspendedBondFactory;

namespace Almotkaml.Accounting.Domain
{
    public class Revenue :  ICloseable
    {
        internal Revenue() { }
        public int RevenueId { get; private set; }
        public RevenuesType RevenuesType { get; set; }
        public int? RecordNumber { get; internal set; }
        public DateTime Date { get; internal set; }
        public string Statement { get; internal set; }
        public int BankAccountId { get; internal set; }
        public AccountingManual BankAccount { get; internal set; }
        public int? CreditAccountId { get; internal set; }
        public AccountingManual CreditAccount { get; internal set; }
        public decimal Value { get; internal set; }
        public string Note { get; internal set; }
        public bool IsClosed { get; private set; }
        public long? EntryId { get; private set; }
        public Entry Entry { get; internal set; }
        public int? CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }
        internal string EntryStatement => Statement;

        public static Revenue New(RevenuesType revenuesType,int? recordNumber, DateTime date, decimal value,
            string note, string statement,int bankAccountId,int? creditAccountId,int? costCenterId)
        {
            Check.IsValidDate(date, nameof(date));

            return new Revenue()
            {
                Date = date,
                Value = value,
                Note = note,
                Statement=statement,
                BankAccountId=bankAccountId,
                RevenuesType=revenuesType,
                RecordNumber= recordNumber,
                CreditAccountId=creditAccountId,
                CostCenterId=costCenterId,
            };
        }
        public void Modify(RevenuesType revenuesType, int? recordNumber, DateTime date, decimal value,
            string note, string statement, int bankAccountId, int? creditAccountId, int? costCenterId)
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            Date = date;
            Value = value;
            Note = note;
            Statement = statement;
            BankAccountId = bankAccountId;
            RevenuesType = revenuesType;
            RecordNumber = recordNumber;
            CreditAccountId = creditAccountId;
            CostCenterId = costCenterId;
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
                throw new Exception("Entry is already in closed ...");

            if (EntryId != null)
                throw new Exception("there is already an entry for this GovernmentCustody");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Statement = EntryStatement,
                Type = EntryType.Revenue,
                EntryDetails =
                {
                    new EntryDetail()
                    {
                        AccountingManual = CreditAccount,
                        AccountingManualId = CreditAccountId.Value,
                        CostCenter = CostCenter,
                        CostCenterId = CostCenterId,
                        DocumentNumber = RecordNumber?.ToString(),
                        Credit = Value,
                        Notes = Note,
                    },
                    new EntryDetail()
                    {
                        AccountingManual = BankAccount,
                        AccountingManualId = BankAccountId,
                        CostCenter = CostCenter,
                        CostCenterId = CostCenterId,
                        DocumentNumber = RecordNumber?.ToString(),
                        Debt = Value,
                         Notes = "",
                    },
                }
            };
            

            IsClosed = true;
            
        }

        public AccountStatement GetCreditStatement()
        {
            return new AccountStatement()
            {
                Number = RecordNumber.Value,
                Date = Date,
                AccountingManualName = CreditAccount?.Name,
                AccountingManualNumber = CreditAccount?.Number,
                Description = EntryStatement,
                DocumentNumber = RecordNumber.ToString(),
                Notes = Note,
                CostCenterName = CostCenter?.Name,
                ExchangeRate = 1,
                Value = Value,
                TotalCredit = Value
            };
        }
        
        public AccountStatement GetDebtStatement()
        {
            return new AccountStatement()
            {
                Number = RecordNumber.Value,
                Date = Date,
                AccountingManualName = BankAccount?.Name,
                AccountingManualNumber = BankAccount?.Number,
                Description = EntryStatement,
                DocumentNumber = RecordNumber.ToString(),
                Notes =Note,
                CostCenterName = CostCenter?.Name,
                ExchangeRate = 1,
                Value = Value,
                TotalDebt = Value,
            };
        }


    }
}