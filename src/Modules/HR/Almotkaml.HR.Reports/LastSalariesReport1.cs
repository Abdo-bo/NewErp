using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Almotkaml.HR.Reports
{


    public class LastSalariesReport1
    {

        public int EmployeeId { get; set; } // رصيد الاجازات
        public string EmployeeName { get; set; }
        public int LeaveRemaining { get; set; } // المتبقي من رصيد الاجازة
        public decimal BasicSalary { get; set; }
        public decimal ExtraWork { get; set; }
        public decimal Reward { get; set; }
        public decimal TotalSalary { get; set; }
        public string MonthDate { get; set; }
        public string CenterName { get; set; }
        public string SecurityNumber { get; set; }
        public int Year { get; set; }
    }
}