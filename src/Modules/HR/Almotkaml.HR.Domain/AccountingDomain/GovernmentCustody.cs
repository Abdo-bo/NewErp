using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Domain.AccountingDomain
{
    public class GovernmentCustody
    {
        public long GovernmentCustodyId { get; private set; }
        public DateTime Date { get; internal set; }
        public CustodyType Type { get; internal set; }
        public int? FundBook { get; internal set; }
        public int? CreditAccountId { get; internal set; }
    }
}
