using System.Collections.Generic;

namespace Almotkaml.HR.Domain
{
    public class SanctionType
    {
        public static SanctionType New(string name, SanctionClassification sanctionClassification)
        {
            Check.NotEmpty(name, nameof(name));

            var sanctionType = new SanctionType()
            {
                Name = name,
                SanctionClassification = sanctionClassification,
            };


            return sanctionType;
        }
        private SanctionType()
        {

        }
        public int SanctionTypeId { get; private set; }
        public string Name { get; private set; }
        public SanctionClassification SanctionClassification { get; set; }
        public ICollection<Sanction> Sanctions { get; } = new HashSet<Sanction>();
        //public ICollection<Employee> Employees { get; } = new HashSet<Employee>();
        public void Modify(string name, SanctionClassification sanctionClassification)
        {
            Check.NotEmpty(name, nameof(name));

            Name = name;
            SanctionClassification = sanctionClassification;
        }

    }
}