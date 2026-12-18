using System.Collections.Generic;

namespace Almotkaml.HR.Domain
{
    public class Position
    {
        public static Position New(string name)
        {
            Check.NotEmpty(name, nameof(name));

            var Position = new Position()
            {
                Name = name,
            };

            return Position;
        }
        private Position()
        {

        }
        internal Position(Employee employee)
        {
            Employee = employee;
        }
        public int PositionId { get; private set; }
        public string Name { get; private set; }
        public Employee Employee { get; set; }
       // public ICollection<Employee> Employees { get; } = new HashSet<Employee>();
        public void Modify(string name)
        {
            Check.NotEmpty(name, nameof(name));

            Name = name;
        }
    }
}