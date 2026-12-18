
using System;

namespace Almotkaml.Accounting.Domain
{
    public class BankReconciliationDetail
    {
        public static BankReconciliationDetail New(BankReconciliation bankReconciliation, long? bondNumber,
            decimal value)
        {
            Check.NotNull(bankReconciliation, nameof(bankReconciliation));
            
            return new BankReconciliationDetail()
            {
                BankReconciliation = bankReconciliation,
                BankReconciliationId = bankReconciliation.BankReconciliationId,
                BondNumber = bondNumber,
                Value = value
            };
        }
        private BankReconciliationDetail() { }
        public int BankReconciliationDetailId { get; private set; }
        public int BankReconciliationId { get; private set; }
        public BankReconciliation BankReconciliation { get; private set; }
        public long? BondNumber { get; private set; }
        public decimal Value { get; private set; }
        public bool IsCanceled { get; private set; }

        public void Cancel(BankReconciliationDetail otherDetail)
        {
            Check.NotNull(otherDetail, nameof(otherDetail));

            if(IsCanceled || otherDetail.IsCanceled)
                throw new Exception("one of the 2 details already canceled");

            if (Value + otherDetail.Value != 0)
                throw new ArgumentOutOfRangeException(nameof(otherDetail), "these details cannot cancel each other" +
                                                                           $"first = {Value}," +
                                                                           $"second = {otherDetail.Value}");
            IsCanceled = true;
            otherDetail.IsCanceled = true;
        }

        public void UnCancel(BankReconciliationDetail otherDetail)
        {
            Check.NotNull(otherDetail, nameof(otherDetail));

            if(!IsCanceled || !otherDetail.IsCanceled)
                throw new Exception("one of the 2 details already uncanceled");

            if (Value + otherDetail.Value != 0)
                throw new ArgumentOutOfRangeException(nameof(otherDetail), "these details cannot uncancel each other" +
                                                                           $"first = {Value}," +
                                                                           $"second = {otherDetail.Value}");
            IsCanceled = false;
            otherDetail.IsCanceled = false;
        }

        public void Modify(long? bondNumber, decimal value)
        {
            if(IsCanceled)
                throw new Exception("cannot modify a canceled detail");

            BondNumber = bondNumber;
            Value = value;
        }
    }
}