using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.HR.Reports
{
    public class Vacation
    {
        public string EmployeeName { get; set; }
        public string JopTitle { get; set; }

        public int Degree { get; set; }
        public int DurationVacation { get; set; }
        public string VacationDays { get; set; }
        public int VacationId { get; set; }
        public int PreVacation { get; set; }//مجموع الاجازات السابقة
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string DateDay { get; set; }//تاريخ اليوم
        public string CenterName { get; set; } //الوحدة التنظيمية
        public string DepartmentName { get; set; }
        public string LeaveDueDate { get; set; }//تاريخ الرصيد الحالى 
        public int? LeaveDueDay { get; set; }//الرصيد الحالى
        public string LeaveRequired { get; set; }
        public string DaysRequired { get; set; }
        public int LeaveRemaining { get; set; }//الرصيد المتبقي
        public string DeysRemaining { get; set; }
        public string VacationEssential { get; set; }
    }

}