using System.Collections.Generic;

namespace Almotkaml.HR.Domain
{
    public class Department
    {
        public static Department New(string name, int centerId, int? employeeId, DepartmentStatus departmentStatus)
        {
            Check.NotEmpty(name, nameof(name));
            Check.MoreThanZero(centerId, nameof(centerId));

            var department = new Department()
            {
                Name = name,
                CenterId = centerId,
                EmployeeId = employeeId,
                DepartmentStatus = departmentStatus,
            };


            return department;
        }
        public static Department New(string name, Center center)
        {
            Check.NotEmpty(name, nameof(name));
            Check.NotNull(center, nameof(center));

            var department = new Department()
            {
                Name = name,
                Center = center
            };


            return department;
        }

        private Department()
        {

        }
        public int DepartmentId { get; private set; }
        public string Name { get; private set; }
        public int CenterId { get; private set; }
        public Center Center { get; private set; }
        public Employee Employee { get; set; }
        public int? EmployeeId { get; set; }
        public DepartmentStatus DepartmentStatus { get; set; }

        public void Modify(string name, int centerId, int? employeeId, DepartmentStatus departmentStatus)
        {
            Check.NotEmpty(name, nameof(name));
            Check.MoreThanZero(centerId, nameof(centerId));

            Name = name;
            CenterId = centerId;
            EmployeeId = employeeId;
            DepartmentStatus = departmentStatus;
        }
        public void Modify(string name, Center center, int? employeeId, DepartmentStatus departmentStatus)
        {
            Check.NotEmpty(name, nameof(name));
            Check.NotNull(center, nameof(center));

            Name = name;
            Center = center;

            EmployeeId = employeeId;
            DepartmentStatus = departmentStatus;

        }
        public ICollection<Division> Divisions { get; set; } = new HashSet<Division>();
    }
}