using System;
using System.Collections.Generic;
using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IBankReconciliationRepository : IRepository<BankReconciliation>
    {
        IEnumerable<BankReconciliation> GetWithAccounts();
        IEnumerable<BankReconciliation> GetByBankAccountId(int bankAccountId);
        BankReconciliation GetWithDetails(int bankReconciliationId);
        BankReconciliation GetLastDurationBalance(DateTime dateTo);
        BankReconciliation GetLastDurationBalance(DateTime dateTo, int bankReconciliationId);
        IEnumerable<IReconcilable> GetReconcilables(int bankAccountId, DateTime dateTo);
        IEnumerable<IReconcilable> GetReconcilables(int bankAccountId, DateTime dateFrom, DateTime dateTo);
        IEnumerable<IReconcilable> GetByBondNumber(int bankAccountId, long? bondNumber, DateTime dateTo);
        IEnumerable<IReconcilable> GetBondsByValue(int bankAccountId, decimal value, DateTime dateTo);
        int CountReconcilables(ISettings settings);
        int CountUnReconciliated(ISettings settings);
        int CountReconcilables(int bankAccountId);
        long GetNextBondNumber(int accountingManualId);
        bool BondNumberExisted(long bondNumber);
        string BondNumberExisted(long bondNumber, bool test);
        bool BondNumberExisted(string bondNumber);
    }
}