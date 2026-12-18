using System;

namespace Almotkaml.Accounting.Domain
{
    internal class GovernmentBillDebtReconcilable : IReconcilable
    {
        private readonly GovernmentBill _governmentBill;

        public GovernmentBillDebtReconcilable(GovernmentBill governmentBill)
        {
            _governmentBill = governmentBill;
        }

        public string BondNumber => _governmentBill.DebtBondNumber;
        public decimal Value => _governmentBill.Value;
        public decimal VirtualValue => ((IReconcilable) _governmentBill).VirtualValue * -1;
        public bool IsReconciled => _governmentBill.DebtAccountIsReconciled;
        public DateTime Date => _governmentBill.Date;
        public string Receiver => _governmentBill.Receiver;
        public string Statement => _governmentBill.Statement;
        long IReconcilable.Id => _governmentBill.GovernmentBillId;
        BondType IReconcilable.Type => BondType.GovernmentBillDebt;
        //add by ali alherbade 27-07-2019
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        public void UpdateReconciled(bool reconciled)
        {
            _governmentBill.DebtAccountIsReconciled = reconciled;
        }

        public void UpdateBondNumber(string bondNumber) => _governmentBill.DebtBondNumber = bondNumber;
    }
}