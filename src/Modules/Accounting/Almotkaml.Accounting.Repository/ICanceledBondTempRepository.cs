using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface ICanceledBondTempRepository : IRepository<CanceledBondesTemp>
    {
        IEnumerable<CanceledBondesTemp> GetByBankAccountId(int bankAccountId);
        IEnumerable<CanceledBondesTemp> GetByID(int Id);
        IEnumerable<CanceledBondesTemp> GetApproval(bool approval=true);
        IEnumerable<CanceledBondesTemp> GetApprovalToDate(DateTime cancelDateTo, bool approval = true);
        IEnumerable<CanceledBondesTemp> GetApprovalToDate(DateTime cancelDateTo, int bankAccountId, bool approval = true);
        CanceledBondesTemp GetWithDetailsById(long bondId);
        //  object GetByBankAccountId();
    }
}