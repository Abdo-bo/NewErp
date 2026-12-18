using System.Collections.Generic;

namespace Almotkaml.HR.Domain
{
    public class Unit
    {
        public static Unit New(string name, int? divisionId, int? departmenttId, int? employeeId)
        {
            Check.NotEmpty(name, nameof(name));
            //Check.MoreThanZero(divisionId, nameof(divisionId));

            var unit = new Unit()
            {
                Name = name,
                DivisionId = divisionId,
                DepartmentId = departmenttId,
                EmployeeId = employeeId,
            };


            return unit;
        }
        public static Unit New(string name, Division division, Department department, int? employeeId)
        {
            Check.NotEmpty(name, nameof(name));
            Check.NotNull(division, nameof(division));

            var unit = new Unit()
            {
                Name = name,
                Division = division,
                Department = department,
                EmployeeId = employeeId
            };


            return unit;
        }
        private Unit()
        {

        }
        public int UnitId { get; private set; }
        public string Name { get; private set; }
        public int? DivisionId { get; private set; }
        public Division Division { get; private set; }
        public int? DepartmentId { get; private set; }
        public Department Department { get; private set; }
        public ICollection<Employee> Employees { get; } = new HashSet<Employee>();
        public Employee Employee { get; set; }
        public int? EmployeeId { get; set; }

        public void Modify(string name, int? divisionId, int? departmenttId, int? employeeId)
        {
            Check.NotEmpty(name, nameof(name));
            //Check.MoreThanZero(divisionId, nameof(divisionId));

            Name = name;
            DivisionId = divisionId;
            if (DivisionId != divisionId)
                Division = null;
            DepartmentId = departmenttId;
            EmployeeId = employeeId;
        }
        public void Modify(string name, Division division, Department department, int? employeeId)
        {
            Check.NotEmpty(name, nameof(name));
            //Check.NotNull(division, nameof(division));

            Name = name;
            Division = division;
            Department = department;
            EmployeeId = employeeId;
        }

    }
}