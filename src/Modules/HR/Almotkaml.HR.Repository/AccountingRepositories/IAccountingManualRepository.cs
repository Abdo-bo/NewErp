
using Almotkaml.HR.Domain;
using Almotkaml.HR.Domain.AccountingDomain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository.AccountingRepositories
{
    public interface IAccountingManualRepository : IRepository<AccountingManual>
    {
        IEnumerable<AccountingManual> GetAccountingManual();
        IEnumerable<AccountingManual> GetManualWithChilds(int accountingManualId);
    }
}