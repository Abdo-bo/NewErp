using System;
using Almotkaml.Accounting.Domain.PastSuspendedBondFactory;

namespace Almotkaml.Accounting.Domain
{
    public class PastSuspendedBond : IReconcilable
    {
        public static IBankAccountHolder New() => new PastSuspendedBondBuilder();
        internal PastSuspendedBond() { }
        public int PastSuspendedBondId { get; private set; }
        public int BankAccountId { get; internal set; }
        public AccountingManual BankAccount { get; internal set; }
        public string BondNumber { get; internal set; }
        public decimal Value { get; internal set; }
        public DateTime Date { get; internal set; }
        string IReconcilable.Receiver => string.Empty;
        public string Statement => Note;
        public string Note { get; internal set; }
        decimal IReconcilable.VirtualValue => Value;
        public bool IsReconciled { get; private set; }
        //add by ali alherbade
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        public void UpdateReconciled(bool reconciled)
        {
            IsReconciled = reconciled;
        }
        

        public void UpdateBondNumber(string bondNumber)
        {
            throw new Exception($"updating bondNumber of type {nameof(PastSuspendedBond)} is not allowed");
        }

        long IReconcilable.Id => PastSuspendedBondId;
        BondType IReconcilable.Type => BondType.Past;

        public PastSuspendedBondModifier Modify() => new PastSuspendedBondModifier(this);
    }
}