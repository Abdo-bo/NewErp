using System.Collections.Generic;

namespace Almotkaml.HR.Domain
{
    public class Center
    {
        public static Center New(string name, int? costCenterId, int? employeeId)
        {
            Check.NotEmpty(name, nameof(name));
            if (costCenterId == 0)
                costCenterId = null;
            var center = new Center()
            {
                Name = name,
                CostCenterId = costCenterId,
                EmployeeId = employeeId
            };

            return center;
        }

        private Center()
        {

        }
        public int CenterId { get; private set; }
        public int CenterNumber { get; set; }
        public string Name { get; private set; }
        public int? CostCenterId { get; private set; }
        public ICollection<Department> Departments { get; set; } = new HashSet<Department>();
        public Employee Employee { get; set; }
        public int? EmployeeId { get; set; }
        public void Modify(string name, int? costCenterId, int? employeeId)
        {
            Check.NotEmpty(name, nameof(name));
            if (costCenterId == 0)
                costCenterId = null;

            Name = name;
            CostCenterId = costCenterId;
            EmployeeId = employeeId;
        }

    }
}