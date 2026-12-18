
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Almotkaml.HR.Domain.SalaryFactory;
using System;
using Almotkaml.HR.Domain.HistorySubsendedFactory;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain

{
    public class HistorySubsended
    {
        public static ICalculationcaseHolder New()
        {
            return new HistorySubsendedBuilder();
        }

        internal HistorySubsended()
        {
        }
        public int HistorySubsendedId { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal EmployeSharea { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal jihad { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal TotalSalray { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal FinalSalary { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal subject { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal IncomTax { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal StampTax { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal SolidarityFundBond { get; set; }
        public string BondNumber { get; set; }
        public string HistorySubsendedNote { get; set; }
        public string iSCloseMessage { get; set; }
        public bool ISSubsended { get; set; }
        public bool IsClose { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal NetSalray { get; set; }
        public string MonthDate { get; set; }
        public bool IsClipord { get; set; }
        public string DateSubsended { get; set; }
        public Calculationcase Calculationcase { get; internal set; }  //**حالة صرف المرتب
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public string JoubNumber { get; set; }
        public long SalaryId { get; set; }
        public Salary Salary { get; set; }
        public ICollection<Employee> employee { get; } = new HashSet<Employee>();
        public HistorySubsendedModifier Modify()
        {
            return new HistorySubsendedModifier(this);
        }
        public SalaryModifier ModifySalary()
        {
            return new SalaryModifier(this);
        }
    }
}
