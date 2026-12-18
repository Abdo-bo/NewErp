using Almotkaml.Erp.Accounting.Domain;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class CostCenter : ICostCenter
    {
        public static CostCenter New(string name, string code)
        {
            Check.NotEmpty(name, nameof(name));

            var costCenters = new CostCenter()
            {
                Name = name,
                Code = code
            };

            return costCenters;
        }
        private CostCenter() { }

        // ReSharper disable once UnusedAutoPropertyAccessor.Local
        public int CostCenterId { get; private set; }
        public string Name { get; private set; }
        public string Code { get; private set; }
        public ICollection<EntryDetail> EntryDetails { get; } = new HashSet<EntryDetail>();
        public void Modify(string name, string code)
        {
            Check.NotEmpty(name, nameof(name));

            Name = name;
            Code = code;
        }
    }
}