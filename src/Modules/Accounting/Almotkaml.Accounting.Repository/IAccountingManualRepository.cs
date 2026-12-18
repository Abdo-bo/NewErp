using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IAccountingManualRepository : IRepository<AccountingManual>, ILimitedInDemoRepository
    {
        IEnumerable<AccountingManual> GetManualsWithLevels(short accountingLevelId);
        IEnumerable<AccountingManual> GetManualsWithLevels(AccountingLevel accountingLevel);
        IEnumerable<AccountingManual> GetChildrenFromManual(int accountingManualId);
        IEnumerable<AccountingManual> GetChildrenFromManual(int accountingManualId, bool oneLevelOnly);
        IEnumerable<AccountingManual> GetManualsWithLevels();
        IEnumerable<AccountingManual> GetManualsWithParents();
        AccountingManual GetManualWithLevel(int accountingManualId);
        string GetNumber(int accountingManualId);
        AccountingManual GetManualStatements(int manualId);
        AccountingManual GetManualEntries(int manualId);
        IEnumerable<AccountingManual> GetManualAuthorization();
        bool ManualIsUsed(AccountingManual accountingManual);
        IEnumerable<AccountingManual> GetManualWithChilds(int accountingManualId);
        IEnumerable<AccountingManual> GetWithChildsAndEntries(int accountingManualId);
        IEnumerable<AccountingManual> GetWithChildsAndEntries(int accountingManualId, bool analyticalAccountsOnly);
        IEnumerable<AccountingManual> GetAllWithEntries();
        bool NameIsExisted(string name);
        bool NameIsExisted(string name, int idToExcept);
        bool NumberIsExisted(string number);
        bool NumberIsExisted(string number, int idToExcept);
        bool IsAnalyticalAccount(int accountingManualId, bool singleAnalyticalLevel);
        bool IsAnalyticalAccount(AccountingManual accountingManual, bool singleAnalyticalLevel);
        decimal GetTotalBalance(int accountingManualId, bool singleAnalyticalLevel);
        decimal GetTotalBalance(AccountingManual accountingManual, bool singleAnalyticalLevel);
        AccountingManual GetParentByNumber(string number);
        decimal GetTotalEarnsAndLosses(int accountingManualId, int year, DateTime dateTo);
        decimal Calculate(string rule, int? costCenterId, bool singleAnalyticalLevel);
        AccountingManual GetGrandManualByChildId(int accountingManualId);
        TreasuryAndBankBalanceDto GetTreasuryAndBankBalance(int accountingManualId);
        TreasuryAndBankBalanceDto GetTreasuryBalance(int accountingManualId, DateTime dateTo);
        bool AnyAccountWithLongerDigits(short digits);
        bool Any();
        bool Any(AccountingLevel accountingLevel);
        bool Any(short accountingLevelId);
        int UnReconciliatedCount(int banksAkccountId);
        IEnumerable<AccountingManual> GetWithChildsAndEntries(int accountingManualId, DateTime dateFrom, DateTime dateTo);
        IEnumerable<AccountingManual> GetWithChildsAndEntries(int accountingManualId, DateTime dateFrom, DateTime dateTo, bool analyticalAccountsOnly);
    }
}