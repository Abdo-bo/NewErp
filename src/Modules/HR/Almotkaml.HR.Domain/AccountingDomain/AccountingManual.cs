using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.HR.Domain.AccountingDomain
{
    public class AccountingManual
    {
        public int AccountingManualId { get; set; }
        public short AccountingLevelId { get; set; }      
        public string Name { get; set; }
        public string Number { get; set; }
    }
}
