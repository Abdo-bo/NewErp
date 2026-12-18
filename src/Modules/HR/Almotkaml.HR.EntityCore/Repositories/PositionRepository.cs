using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class PositionRepository : Repository<Position>, IPositionRepository
    {
        private HrDbContext Context { get; }

        internal PositionRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }
        public bool NameIsExisted(string name) => Context.Positions
            .Any(e => e.Name == name);

        public bool NameIsExisted(string name, int idToExcept) => Context.Positions
            .Any(e => e.Name == name && e.PositionId != idToExcept);

        public IEnumerable<Position> lastAdd()
        {
            return Context.Positions.OrderBy(a => a.Name).ToList().AsQueryable();
        }

    }
}