using System;

namespace Almotkaml.Accounting.Domain
{
    public interface IReconcilable
    {
        long Id { get; }
        BondType Type { get; }
        string BondNumber { get; }
        decimal Value { get; }
        decimal VirtualValue { get; }
        bool IsReconciled { get; }
        DateTime Date { get; }
        string Receiver { get; }
        string Statement { get; }
        void UpdateReconciled(bool reconciled);
        void UpdateBondNumber(string bondNumber);
        //add by ali alherbade 27-07-2019

        //void UpdateCanseledType(CanseledType reconciled);
       
        //
        ///
    }
}