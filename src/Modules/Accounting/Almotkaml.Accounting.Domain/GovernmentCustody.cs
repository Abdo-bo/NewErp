using Almotkaml.Accounting.Domain.GovernmentCustodyFactory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class GovernmentCustody : ICloseable, IReconcilable
    {
        public static ICustodyTypeHolder New() => new GovernmentCustodyBuilder();
        internal GovernmentCustody() { }
        public long GovernmentCustodyId { get; private set; }
        public string Receiver { get; internal set; }
        public long Number { get; internal set; }
        public string Statement { get; internal set; }
        public DateTime Date { get; internal set; }
        public long? BondNumber { get; internal set; }
        decimal IReconcilable.Value => GovernmentCustodyDetails.Sum(d => d.Value);
        decimal IReconcilable.VirtualValue => ((IReconcilable) this).Value;

        public PaymentMethod? PaymentMethod { get; internal set; }
        public CustodyType Type { get; internal set; }
        public bool IsClosed { get; private set; }
        public long? EntryId { get; private set; }
        public Entry Entry { get; internal set; }
        public int RecordNumber { get; internal set; }
        public int? FundBook { get; internal set; }
        public int CostCenterId { get; internal set; }
        public CostCenter CostCenter { get; internal set; }
        long IReconcilable.Id => GovernmentCustodyId;
        //add by ali alherbade 27-07-2019
        public string Note { get; set; }
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        BondType IReconcilable.Type => BondType.GovernmentCustody;

        public Authorization Authorization
        {
            get
            {
                var first = GovernmentCustodyDetails.FirstOrDefault()?.Authorization;
                if (first == null || GovernmentCustodyDetails.Any(d => d.Authorization != first))
                    return null;

                return first;
            }
        }

        public int? FakeAccountId { get; internal set; }
        public AccountingManual FakeAccount { get; internal set; }
        public int CustodyAccountId { get; internal set; }
        public AccountingManual CustodyAccount { get; internal set; }
        public int? CreditAccountId { get; internal set; }
        public AccountingManual CreditAccount { get; internal set; }
        public ICollection<GovernmentCustodyImage> GovernmentCustodyImages { get; } = new HashSet<GovernmentCustodyImage>();
        public ICollection<GovernmentCustodyDetail> GovernmentCustodyDetails { get; } = new HashSet<GovernmentCustodyDetail>();

        string IReconcilable.BondNumber => BondNumber?.ToString();
        public bool IsReconciled { get; internal set; }
        public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;
        public void UpdateBondNumber(string bondNumber)
        {
            throw new Exception($"updating bondNumber of type {nameof(GovernmentCustody)} is not allowed");
        }

        internal string EntryStatement => Statement + " - " + Receiver;

        public GovernmentCustodyModifier Modify()
        {
            if (IsClosed)
                throw new Exception("cannot modify closed document");

            return new GovernmentCustodyModifier(this);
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
                throw new Exception("Bill is already in closed ...");

            if (EntryId != null)
                throw new Exception("there is already an entry for this GovernmentCustody");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Type = EntryType.Custody,
                Statement = EntryStatement,
                EntryDetails = GovernmentCustodyDetails.Select(d => new EntryDetail()
                {
                    DocumentNumber = Number.ToString(),
                    Notes = d.Note,
                    AccountingManual = d.DebtAccount,
                    AccountingManualId = d.DebtAccountId,
                    CostCenter = CostCenter,
                    CostCenterId = CostCenterId,
                    Credit = d.Value > 0 ? 0 : Math.Abs(d.Value),
                    Debt = d.Value > 0 ? d.Value : 0
                }).ToList()
            };

            var totalValue = GovernmentCustodyDetails.Sum(d => d.Value);

            Entry.EntryDetails.Add(new EntryDetail()
            {
                CostCenterId = CostCenterId,
                CostCenter = CostCenter,
                Notes = EntryStatement,
                Entry = Entry,
                AccountingManual = CustodyAccount,
                AccountingManualId = CustodyAccountId,
                DocumentNumber = Number.ToString(),
                Credit = totalValue > 0 ? totalValue : 0,
                Debt = totalValue > 0 ? 0 : Math.Abs(totalValue)
            });

            IsClosed = true;

            if (Type == CustodyType.Close)
                return;

            if (CreditAccountId == null)
                throw new NullReferenceException("creditAccountId should not be null in type recover");

            Entry.EntryDetails.Add(new EntryDetail()
            {
                CostCenterId = CostCenterId,
                CostCenter = CostCenter,
                Notes = EntryStatement,
                Entry = Entry,
                AccountingManual = CreditAccount,
                AccountingManualId = CreditAccountId.Value,
                DocumentNumber = Number.ToString(),
                Credit = totalValue > 0 ? totalValue : 0,
                Debt = totalValue > 0 ? 0 : Math.Abs(totalValue)
            });

            Entry.EntryDetails.Add(new EntryDetail()
            {
                CostCenterId = CostCenterId,
                CostCenter = CostCenter,
                Notes = EntryStatement,
                Entry = Entry,
                AccountingManual = CustodyAccount,
                AccountingManualId = CustodyAccountId,
                DocumentNumber = Number.ToString(),
                Credit = totalValue > 0 ? 0 : Math.Abs(totalValue),
                Debt = totalValue > 0 ? totalValue : 0
            });
        }

        public AccountStatement GetCreditStatement()
        {
            if (CreditAccountId == null)
                return null;

            var totalValue = GovernmentCustodyDetails.Sum(d => d.Value);
            var authorization = GovernmentCustodyDetails.FirstOrDefault()?.Authorization;

            return new AccountStatement()
            {
                Value = totalValue,
                Number = Number,
                BondNumber = BondNumber?.ToString(),
                TotalDebt = totalValue > 0 ? 0 : Math.Abs(totalValue),
                TotalCredit = totalValue > 0 ? totalValue : 0,
                AccountingManualName = CreditAccount?.Name,
                AccountingManualNumber = CreditAccount?.Number,
                Date = Date,
                DocumentNumber = Number.ToString(),
                Description = Statement,
                AuthorizationNumber = GovernmentCustodyDetails.All(d => d.AuthorizationId == authorization?.AuthorizationId)
                    ? authorization?.Number : string.Empty,
                CostCenterName = CostCenter?.Name,
                Notes = Statement,
                ExchangeRate = 1,
                RelatedAccountName = CustodyAccount?.Name,
                RelatedAccountNumber = CustodyAccount?.Number
            };
        }
        public AccountStatement GetCustodyStatement()
        {
            var totalValue = GovernmentCustodyDetails.Sum(d => d.Value);
            var authorization = GovernmentCustodyDetails.FirstOrDefault()?.Authorization;
            decimal other = 0;

            if (Type == CustodyType.Recover)
                other = totalValue;

            return new AccountStatement()
            {
                Value = totalValue,
                Number = Number,
                BondNumber = BondNumber?.ToString(),
                TotalDebt = totalValue > 0 ? other : Math.Abs(totalValue),
                TotalCredit = totalValue > 0 ? totalValue : other,
                AccountingManualName = CustodyAccount?.Name,
                AccountingManualNumber = CustodyAccount?.Number,
                Date = Date,
                DocumentNumber = Number.ToString(),
                Description = Statement,
                AuthorizationNumber = GovernmentCustodyDetails.All(d => d.AuthorizationId == authorization?.AuthorizationId)
                    ? authorization?.Number : string.Empty,
                CostCenterName = CostCenter?.Name,
                Notes = Statement,
                ExchangeRate = 1,
                RelatedAccountName = CreditAccount?.Name,
                RelatedAccountNumber = CreditAccount?.Number
            };
        }
    }
}
