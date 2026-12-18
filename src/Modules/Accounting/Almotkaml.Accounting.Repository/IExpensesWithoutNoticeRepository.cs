using System;
using System.Collections.Generic;
using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IExpensesWithoutNoticeRepository : IRepository<ExpensesWithoutNotice>
    {
        IEnumerable<ExpensesWithoutNotice> GetByBankAccountId(int bankAccountId,DateTime datefrom);
        IEnumerable<ExpensesWithoutNotice> GetByBankAccountId(int bankAccountId);

    }
}