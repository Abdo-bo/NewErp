using Almotkaml.HR.Domain.VacationBalanceDetailsFactory;
using System;

namespace Almotkaml.HR.Domain
{
    public class VacationBalanceDetails
    {
        public static IEmployeeIdHolder New()
        {
            return new VacationBalanceDetailsBuilder();
        }

        internal VacationBalanceDetails()
        {

        }
        
        public int VacationBalanceDetailsId { get; internal set; }
        public int EmployeeId { get; internal set; }
        public Employee Employee { get; internal set; }
        public string BalanceDetails { get; internal set; }
        public int VacationYearBalance { get; internal set; }
        public int YearOfBalance { get; internal set; }
        public VacationBalanceDetailsModifier Modify()
        {
            return new VacationBalanceDetailsModifier(this);
        }

    }


}

