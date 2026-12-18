using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Domain.AccountingDomain
{
    public class GovernmentBillDetail
    {
        public int GovernmentBillDetailId { get;  set; }
        public long GovernmentBillId { get;  set; }
        public string Statement { get;  set; }
        public decimal Value { get;  set; }
        public int? ExtraDebtAccountId { get;  set; }
        public int DebtAccountId { get;  set; }
    }
}
