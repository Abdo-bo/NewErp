using System;

namespace Almotkaml.Accounting.Domain.PastSuspendedBondFactory
{
    public class PastSuspendedBondModifier
    {
        internal PastSuspendedBondModifier(PastSuspendedBond pastSuspendedBond)
        {
            PastSuspendedBond = pastSuspendedBond;
        }

        private PastSuspendedBond PastSuspendedBond { get; }

        public PastSuspendedBondModifier BondNumber(string bondNumber)
        {
            Check.NotEmpty(bondNumber, nameof(bondNumber));
            PastSuspendedBond.BondNumber = bondNumber;
            return this;
        }

        public PastSuspendedBondModifier Value(decimal value)
        {
            if(value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot be zero");

            PastSuspendedBond.Value = value;
            return this;
        }

        public PastSuspendedBondModifier Date(DateTime date)
        {
            Check.IsValidDate(date, nameof(date));
            PastSuspendedBond.Date = date;
            return this;
        }

        public PastSuspendedBondModifier Note(string note)
        {
            PastSuspendedBond.Note = note;
            return this;
        }

        public PastSuspendedBond Confirm() => PastSuspendedBond;
    }
}