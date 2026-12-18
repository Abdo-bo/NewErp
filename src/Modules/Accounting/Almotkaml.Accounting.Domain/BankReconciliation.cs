using System;
using System.Collections.Generic;
using Almotkaml.Accounting.Domain.BankReconciliationFactory;

namespace Almotkaml.Accounting.Domain
{
    public class BankReconciliation
    {
        public static IBankAccountHolder New() => new BankReconciliationBuilder();
        internal BankReconciliation() { }
        public int BankReconciliationId { get; private set; }
        public DateTime DateFrom { get; internal set; }
        public DateTime DateTo { get; internal set; }
        public decimal FirstDurationBalance { get; internal set; }
        public decimal LastDurationBalance { get; internal set; }
        public int BankAccountId { get; internal set; }
        public AccountingManual BankAccount { get; internal set; }
        
        public ICollection<BankReconciliationDetail> BankReconciliationDetails { get; } = new HashSet<BankReconciliationDetail>();

        public BankReconciliationModifier Modify() => new BankReconciliationModifier(this);
    }
}