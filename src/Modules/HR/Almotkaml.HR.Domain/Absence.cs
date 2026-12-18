using Almotkaml.HR.Domain.AbsenceFactory;
using System;

namespace Almotkaml.HR.Domain
{
    public class Absence
    {
        public static IAbsenceTypeHolder New()
        {
            return new AbsenceBuilder();
        }
        public int AbsenceId { get; internal set; }
        public int AbsenceDay { get;  set; }

        public AbsenceType AbsenceType { get; set; }
        public DateTime Date { get; set; }
        public int DeductionMonth { get; set; }
        public int DeductionYear { get; set; }
        public string Note { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; internal set; }
        public AbsenceModifier Modify()
        {
            return new AbsenceModifier(this);
        }

    }


}

